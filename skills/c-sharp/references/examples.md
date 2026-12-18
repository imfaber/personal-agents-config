# C# Examples: Avoid → Prefer

Paired snippets for rules in `SKILL.md` that are judgment calls rather than mechanical conventions. Snippets are illustrative, target `net10.0` / C# 14, and omit types defined in the surrounding domain. "Avoid" snippets are intentionally short so the bad pattern is not copied wholesale; project conventions still win.

## Clean Code

### Guard clauses over nested `if`s

```csharp
// Avoid — nesting hides the early exits and the failure reason
public void CancelOrder(Order order)
{
    if (order is not null)
    {
        if (order.Status != OrderStatus.Shipped)
        {
            order.Cancel();
        }
    }
}
```

```csharp
// Prefer — guard at the boundary, then the happy path at one level
public void CancelOrder(Order order)
{
    ArgumentNullException.ThrowIfNull(order);

    if (order.Status is OrderStatus.Shipped)
        throw new DomainException("Shipped orders cannot be cancelled.");

    order.Cancel();
}
```

### No flag parameters or opaque `bool` returns

```csharp
// Avoid — the bool flag changes behavior and the result hides what went wrong
public bool ApplyPayment(Order order, decimal amount, bool allowOverpayment)
{
    if (order.IsPaid) return false;
    if (!allowOverpayment && amount > order.Total.Amount) return false;
    return _gateway.Charge(order.Id, amount);
}
```

```csharp
// Prefer — behavior in the type, explicit outcome instead of bool
public PaymentResult ApplyPayment(Order order, Money amount)
{
    if (order.IsPaid)
        return PaymentResult.Failure(PaymentFailure.AlreadyPaid);

    if (!_gateway.Charge(order.Id, amount))
        return PaymentResult.Failure(PaymentFailure.Declined);

    order.MarkPaid();
    return PaymentResult.Success();
}
```

## SOLID in Practice

### OCP — extend by adding an implementation

```csharp
// Avoid — every new customer tier edits this switch
private static Money DiscountFor(Order order) => order.CustomerTier switch
{
    CustomerTier.Regular => Money.Zero,
    CustomerTier.Vip => order.Total * 0.10m,
    CustomerTier.Employee => order.Total * 0.20m,
    _ => throw new ArgumentOutOfRangeException(nameof(order))
};
```

```csharp
// Prefer — a new tier adds a policy; existing policies and checkout stay untouched
public interface IDiscountPolicy
{
    Money Calculate(Order order);
}

public sealed class VipDiscountPolicy : IDiscountPolicy
{
    private const decimal Rate = 0.10m;

    public Money Calculate(Order order) => order.Total * Rate;
}

// Composition: register per tier with keyed DI or a small policy resolver.
```

## Domain-Driven Design

### Rich aggregate instead of anemic entity

```csharp
// Avoid — public setters and a mutable list let callers break every invariant
public class Order
{
    public Guid Id { get; set; }
    public List<OrderLine> Lines { get; set; } = [];
    public string Status { get; set; } = "Pending";
    public decimal Total { get; set; }
}

// Caller:
order.Lines.Add(new OrderLine(productId, quantity: -2, unitPrice: 0m));
order.Status = "Shipped";
order.Total = 0m;
```

```csharp
// Prefer — behavior and invariants live in the aggregate; children mutate through the root
public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    private Order(OrderId id) => Id = id;

    public OrderId Id { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public IReadOnlyList<OrderLine> Lines => _lines;
    public Money Total => _lines.Aggregate(Money.Zero, (sum, line) => sum + line.Subtotal);

    public static Order Place(OrderId id, IEnumerable<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var order = new Order(id);
        foreach (var line in lines)
            order.AddLine(line);

        if (order._lines.Count == 0)
            throw new DomainException("An order must contain at least one line.");

        return order;
    }

    public void AddLine(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status is not OrderStatus.Pending)
            throw new DomainException("Lines can only be added while the order is pending.");

        _lines.Add(line);
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped)
            throw new DomainException("Shipped orders cannot be cancelled.");

        Status = OrderStatus.Cancelled;
    }
}
```

## Error Handling

### Expected outcomes at the API edge

```csharp
// Avoid — ad-hoc error shape and the EF entity goes on the wire
app.MapGet("/orders/{id:guid}", async (Guid id, AppDbContext db) =>
{
    var order = await db.Orders.FindAsync(id);
    return order is null
        ? Results.NotFound(new { error = "not found", code = 42 })
        : Results.Ok(order);
});
```

```csharp
// Prefer — DTO, typed results, and a consistent ProblemDetails shape
static async Task<Results<Ok<OrderResponse>, ProblemHttpResult>> GetOrder(
    Guid id,
    IOrderRepository repository,
    CancellationToken ct)
{
    var order = await repository.FindAsync(new OrderId(id), ct);

    return order is null
        ? TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, title: "Order not found")
        : TypedResults.Ok(OrderResponse.From(order));
}

app.MapGet("/orders/{id:guid}", GetOrder);
```

### Map unhandled domain exceptions in one place

```csharp
// Avoid — catch, log, and rethrow adds no context and still leaves the API response undefined
try
{
    await handler.HandleAsync(command, ct);
}
catch (Exception ex)
{
    _logger.LogError(ex, "Place order failed");
    throw;
}
```

```csharp
// Prefer — one IExceptionHandler maps domain failures to ProblemDetails
// (register with AddProblemDetails(), AddExceptionHandler<DomainExceptionHandler>(), UseExceptionHandler())
public sealed class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        if (exception is not DomainException domain)
            return false;

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Title = "Business rule violated",
                Detail = domain.Message
            }
        });
    }
}
```

## EF Core

### Project read paths; do not trigger N+1

```csharp
// Avoid — tracked full entities, then extra queries for Customer and Lines per order
var orders = await db.Orders
    .Where(o => o.CustomerId == customerId)
    .ToListAsync(ct);

var summaries = orders
    .Select(o => new OrderSummary(
        o.Id.Value,
        o.Customer.Name,
        o.Lines.Sum(l => l.Quantity)))
    .ToList();
```

```csharp
// Prefer — one SQL query, no tracking, only the columns the DTO needs
var summaries = await db.Orders
    .AsNoTracking()
    .Where(o => o.CustomerId == customerId)
    .OrderByDescending(o => o.PlacedAt)
    .Select(o => new OrderSummary(
        o.Id.Value,
        o.Customer.Name,
        o.Lines.Sum(l => l.Quantity)))
    .ToListAsync(ct);
```

## Async

### No blocking, no fire-and-forget

```csharp
// Avoid — .Result blocks the request thread; Task.Run work vanishes on shutdown and hides failures
public IActionResult Export(int id)
{
    var report = _reportService.BuildAsync(id).Result;
    _ = Task.Run(() => _emailSender.SendAsync(report));
    return Ok(report);
}
```

```csharp
// Prefer — async all the way with a cancellation token; background work goes through a queue
public async Task<Ok<ReportResponse>> Export(
    int id,
    IReportService reports,
    IEmailSender email,
    CancellationToken ct)
{
    var report = await reports.BuildAsync(id, ct);
    await email.SendAsync(report, ct);
    return TypedResults.Ok(ReportResponse.From(report));
}
```

### Run independent I/O concurrently

```csharp
// Avoid — sequential awaits turn three independent calls into three round trips
var customer = await _customers.GetAsync(id, ct);
var orders = await _orders.GetForCustomerAsync(id, ct);
var invoices = await _invoices.GetForCustomerAsync(id, ct);
```

```csharp
// Prefer — start together, await together, then read each result
var customerTask = _customers.GetAsync(id, ct);
var ordersTask = _orders.GetForCustomerAsync(id, ct);
var invoicesTask = _invoices.GetForCustomerAsync(id, ct);

await Task.WhenAll(customerTask, ordersTask, invoicesTask);

var customer = await customerTask;
var orders = await ordersTask;
var invoices = await invoicesTask;
```

## Nullability and Validation

### Fail fast on invalid options

```csharp
// Avoid — Host is null!; bad configuration surfaces as NullReferenceException on first send
services.Configure<SmtpOptions>(configuration.GetSection("Smtp"));
```

```csharp
// Prefer — validated at startup, before the app serves traffic
public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required(AllowEmptyStrings = false)]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; }
}

services.AddOptions<SmtpOptions>()
    .BindConfiguration(SmtpOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

## Testing

### Parameterize instead of looping inside a test

```csharp
// Avoid — logic in the test, vague name, and the first failure hides the other cases
[Fact]
public void Discounts_AreCorrect()
{
    var cases = new[] { (50m, 5m), (100m, 10m), (200m, 20m) };

    foreach (var (total, expected) in cases)
    {
        var policy = new VipDiscountPolicy();
        var order = OrderTestData.WithTotal(total);

        var discount = policy.Calculate(order);

        Assert.Equal(expected, discount.Amount);
    }
}
```

```csharp
// Prefer — one case per test run, behavior in the name, no control flow
[Theory]
[InlineData(50, 5)]
[InlineData(100, 10)]
[InlineData(200, 20)]
public void Calculate_VipCustomer_ReturnsTenPercentDiscount(decimal total, decimal expectedAmount)
{
    var policy = new VipDiscountPolicy();
    var order = OrderTestData.WithTotal(total);

    var discount = policy.Calculate(order);

    Assert.Equal(expectedAmount, discount.Amount);
}
```
