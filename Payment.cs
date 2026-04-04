// Controllers/PaymentController.cs
[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _context;

    public PaymentController(AppDbContext context)
    {
        _context = context;
    }

    // GET api/payment
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var payments = await _context.Payments
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return Ok(payments);
    }

    // GET api/payment/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            return NotFound(new { message = $"Payment {id} not found." });

        return Ok(payment);
    }

    // POST api/payment
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var payment = new Payment
        {
            OrderId    = dto.OrderId,
            Amount     = dto.Amount,
            Currency   = dto.Currency,
            PayerName  = dto.PayerName,
            PayerEmail = dto.PayerEmail,
            Status     = "PENDING",
            CreatedAt  = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    // PUT api/payment/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePaymentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            return NotFound(new { message = $"Payment {id} not found." });

        payment.Status        = dto.Status;
        payment.TransactionId = dto.TransactionId;
        payment.UpdatedAt     = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(payment);
    }

    // DELETE api/payment/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            return NotFound(new { message = $"Payment {id} not found." });

        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}