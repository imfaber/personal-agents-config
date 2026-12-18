using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Sales.Orders.Application;

namespace Sales.Orders.Api;

// Startup:
//   builder.Services.AddValidation();
//   builder.Services.AddProblemDetails();
//   builder.Services.AddExceptionHandler<DomainExceptionHandler>();
//   app.UseExceptionHandler();
//   app.MapOrderEndpoints();
public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var orders = endpoints.MapGroup("/orders").RequireAuthorization("OrdersWrite");

        orders.MapPost("/", PlaceOrderAsync)
            .WithName("PlaceOrder")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        return endpoints;
    }

    private static async Task<Created<OrderResponse>> PlaceOrderAsync(
        PlaceOrderRequest request,
        PlaceOrderHandler handler,
        CancellationToken ct)
    {
        var order = await handler.HandleAsync(request.ToCommand(), ct);
        return TypedResults.Created($"/orders/{order.Id}", OrderResponse.From(order));
    }
}

public sealed record PlaceOrderRequest
{
    public required Guid CustomerId { get; init; }

    [Required]
    [MinLength(1)]
    public IReadOnlyList<PlaceOrderLineRequest> Lines { get; init; } = [];
}

public sealed record PlaceOrderLineRequest
{
    public required Guid ProductId { get; init; }

    [Range(1, 1000)]
    public int Quantity { get; init; }
}
