# C# .NET Framework Examples: Avoid → Prefer

Paired snippets for rules in `SKILL.md` that are judgment calls. Snippets target `net48` / C# 7.3 and omit types defined in the surrounding domain. "Avoid" snippets are intentionally short so the bad pattern is not copied wholesale; project conventions still win.

## C# 7.3 Syntax

### Guard clauses without modern throw helpers

```csharp
// Avoid — C# 8+ helper does not exist on C# 7.3 / net48 without extra packages
public void CancelOrder(Order order)
{
    ArgumentNullException.ThrowIfNull(order);
    order.Cancel();
}
```

```csharp
// Prefer — C# 7.3 compatible guard and early exit
public void CancelOrder(Order order)
{
    if (order == null)
        throw new ArgumentNullException(nameof(order));

    if (order.Status == OrderStatus.Shipped)
        throw new DomainException("Shipped orders cannot be cancelled.");

    order.Cancel();
}
```

### No switch expressions or collection expressions

```csharp
// Avoid — C# 8+/12 syntax does not compile at LangVersion 7.3
private static Money DiscountFor(CustomerTier tier) => tier switch
{
    CustomerTier.Vip => new Money(10m),
    CustomerTier.Employee => new Money(20m),
    _ => Money.Zero
};

var lines = [];
```

```csharp
// Prefer — switch statement and explicit initialization
private static Money DiscountFor(CustomerTier tier)
{
    switch (tier)
    {
        case CustomerTier.Vip:
            return new Money(10m);
        case CustomerTier.Employee:
            return new Money(20m);
        default:
            return Money.Zero;
    }
}

var lines = new List<OrderLine>();
```

## Async and Threading

### No sync-over-async

```csharp
// Avoid — blocks the request/UI thread and can deadlock on SynchronizationContext
public ActionResult Export(int id)
{
    var report = _reportService.BuildAsync(id).Result;
    return View(report);
}
```

```csharp
// Prefer — async all the way
public async Task<ActionResult> Export(int id)
{
    var report = await _reportService.BuildAsync(id);
    return View(report);
}
```

### WinForms cross-thread updates

```csharp
// Avoid — background thread touches the control directly
Task.Run(() =>
{
    var items = _service.Load();
    ordersGrid.DataSource = items; // InvalidOperationException across threads
});
```

```csharp
// Prefer — await resumes on the UI thread; use Invoke when a worker must marshal
private async void Refresh_Click(object sender, EventArgs e)
{
    ordersGrid.DataSource = await _service.LoadAsync();
}

private void OnProgress(int percent)
{
    if (InvokeRequired)
    {
        BeginInvoke(new Action<int>(OnProgress), percent);
        return;
    }

    progressBar.Value = percent;
}
```

## ASP.NET MVC 5

### Thin controller, view model on the wire, anti-forgery

```csharp
// Avoid — EF entity bound/posted directly, no anti-forgery, business logic in action
[HttpPost]
public ActionResult Create(Order order)
{
    if (order.Total > 1000m) order.Discount = 0.1m;
    db.Orders.Add(order);
    db.SaveChanges();
    return RedirectToAction("Index");
}
```

```csharp
// Prefer — view model, validation, service call, anti-forgery
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<ActionResult> Create(CreateOrderViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    await _orders.PlaceAsync(model.ToCommand());
    return RedirectToAction("Index");
}
```

## Web API 2

### DTOs and explicit status codes

```csharp
// Avoid — EF entity serialized to the wire and inconsistent error body
public async Task<HttpResponseMessage> Get(int id)
{
    var order = await _db.Orders.FindAsync(id);
    if (order == null)
        return Request.CreateResponse(HttpStatusCode.NotFound, new { error = "nope" });
    return Request.CreateResponse(HttpStatusCode.OK, order);
}
```

```csharp
// Prefer — DTO projection and explicit mapping
public async Task<IHttpActionResult> Get(int id)
{
    var order = await _orders.GetAsync(id);
    if (order == null)
        return NotFound();

    return Ok(OrderResponse.From(order));
}
```

## EF6 and ADO.NET

### No N+1; dispose resources

```csharp
// Avoid — tracked entities plus extra queries per order; reader/connection leak risk
var orders = _db.Orders.Where(o => o.CustomerId == customerId).ToList();
foreach (var order in orders)
{
    order.Lines.Count(); // extra query each time
}
```

```csharp
// Prefer — no tracking, single projection; parameterized ADO.NET inside using blocks
var summaries = await _db.Orders
    .AsNoTracking()
    .Where(o => o.CustomerId == customerId)
    .Select(o => new OrderSummary
    {
        Id = o.Id,
        CustomerName = o.Customer.Name,
        LineCount = o.Lines.Count
    })
    .ToListAsync();
```

```csharp
// Prefer — parameterized ADO.NET with disposal
using (var connection = new SqlConnection(connectionString))
using (var command = connection.CreateCommand())
{
    command.CommandText = "SELECT Id, Total FROM Orders WHERE CustomerId = @CustomerId";
    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

    await connection.OpenAsync();
    using (var reader = await command.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
        }
    }
}
```

## Configuration

### Validate at startup instead of null surprises

```csharp
// Avoid — string setting read ad hoc and used without validation
var host = ConfigurationManager.AppSettings["SmtpHost"];
new SmtpClient(host).Send(message);
```

```csharp
// Prefer — typed settings read and validated at startup
public sealed class SmtpSettings
{
    public string Host { get; set; }
    public int Port { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Host))
            throw new ConfigurationErrorsException("SmtpHost must be configured.");
        if (Port < 1 || Port > 65535)
            throw new ConfigurationErrorsException("SmtpPort must be between 1 and 65535.");
    }
}

// Startup: bind from AppSettings/connectionStrings, call Validate() before serving traffic.
```

## WCF

### Close/abort clients correctly

```csharp
// Avoid — leaves channel faulted/open on exceptions
using (var client = new OrderServiceClient())
{
    client.Place(order);
}
```

```csharp
// Prefer — close on success, abort on fault
var client = new OrderServiceClient();
try
{
    client.Place(order);
    client.Close();
}
catch
{
    client.Abort();
    throw;
}
```

## Testing

### Parameterize instead of looping inside a test

```csharp
// Avoid — logic in the test and the first failure hides the other cases
[Fact]
public void Discounts_AreCorrect()
{
    var cases = new[] { (50m, 5m), (100m, 10m), (200m, 20m) };

    foreach (var pair in cases)
    {
        var discount = new VipDiscountPolicy().Calculate(OrderTestData.WithTotal(pair.Item1));
        Assert.Equal(pair.Item2, discount.Amount);
    }
}
```

```csharp
// Prefer — one case per test run, behavior in the name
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
