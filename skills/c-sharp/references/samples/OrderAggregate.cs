namespace Sales.Orders.Domain;

// Supporting types (OrderId, CustomerId, OrderLine, Money, OrderStatus, DomainException)
// live in their own files in Sales.Orders.Domain.

/// <summary>
/// Aggregate root for the ordering consistency boundary.
/// </summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    private Order(OrderId id, CustomerId customerId)
    {
        Id = id;
        CustomerId = customerId;
        Status = OrderStatus.Pending;
    }

    public OrderId Id { get; }
    public CustomerId CustomerId { get; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines;
    public Money Total => _lines.Aggregate(Money.Zero, (sum, line) => sum + line.Subtotal);

    public static Order Place(OrderId id, CustomerId customerId, IEnumerable<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var order = new Order(id, customerId);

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

        if (_lines.Any(existing => existing.ProductId == line.ProductId))
            throw new DomainException("A product can appear only once per order.");

        _lines.Add(line);
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new DomainException("Shipped or delivered orders cannot be cancelled.");

        Status = OrderStatus.Cancelled;
    }
}
