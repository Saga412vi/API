// Controllers/TradeController.cs
[ApiController]
[Route("api/[controller]")]
public class TradeController : ControllerBase
{
    private readonly AppDbContext _context;

    public TradeController(AppDbContext context)
    {
        _context = context;
    }

    // POST api/trade/buy
    [HttpPost("buy")]
    public async Task<IActionResult> Buy([FromBody] BuyRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var order = new TradeOrder
        {
            UserId    = dto.UserId,
            Symbol    = dto.Symbol,
            Quantity  = dto.Quantity,
            Price     = dto.Price,
            OrderType = "BUY",
            Status    = "PENDING",
            CreatedAt = DateTime.UtcNow
        };

        _context.TradeOrders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // POST api/trade/sell
    [HttpPost("sell")]
    public async Task<IActionResult> Sell([FromBody] SellRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if user has enough quantity to sell
        var totalBought = await _context.TradeOrders
            .Where(o => o.UserId == dto.UserId
                     && o.Symbol == dto.Symbol
                     && o.OrderType == "BUY"
                     && o.Status == "COMPLETED")
            .SumAsync(o => o.Quantity);

        var totalSold = await _context.TradeOrders
            .Where(o => o.UserId == dto.UserId
                     && o.Symbol == dto.Symbol
                     && o.OrderType == "SELL"
                     && o.Status == "COMPLETED")
            .SumAsync(o => o.Quantity);

        int availableQty = totalBought - totalSold;

        if (dto.Quantity > availableQty)
            return BadRequest(new { message = $"Insufficient quantity. Available: {availableQty}" });

        var order = new TradeOrder
        {
            UserId    = dto.UserId,
            Symbol    = dto.Symbol,
            Quantity  = dto.Quantity,
            Price     = dto.Price,
            OrderType = "SELL",
            Status    = "PENDING",
            CreatedAt = DateTime.UtcNow
        };

        _context.TradeOrders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // GET api/trade/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _context.TradeOrders.FindAsync(id);

        if (order == null)
            return NotFound(new { message = $"Order {id} not found." });

        return Ok(order);
    }

    // GET api/trade/history/{userId}
    [HttpGet("history/{userId}")]
    public async Task<IActionResult> GetHistory(int userId)
    {
        var orders = await _context.TradeOrders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders);
    }
}