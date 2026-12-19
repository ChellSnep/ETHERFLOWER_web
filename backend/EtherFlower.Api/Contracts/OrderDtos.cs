using System.ComponentModel.DataAnnotations;
using EtherFlower.Core.Entities;

namespace EtherFlower.Api.Contracts;

/// <summary>Dane zamówienia wysyłane przez klienta. Ceny celowo nie są tu przyjmowane – ustala je serwer.</summary>
public class CreateOrderRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShippingAddress { get; set; }

    [Required, MinLength(1), MaxLength(50)]
    public List<OrderItemRequest> Items { get; set; } = [];
}

public class OrderItemRequest
{
    [Required, StringLength(120)]
    public string ProductSlug { get; set; } = string.Empty;

    [Range(1, OrderLimits.MaxQuantityPerProduct)]
    public int Quantity { get; set; }
}

public static class OrderLimits
{
    public const int MaxQuantityPerProduct = 20;
}

public record OrderLineDto(string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderConfirmationDto(
    int Id, OrderStatus Status, decimal Total, DateTimeOffset CreatedAt,
    string Email, string CustomerName, string? ShippingAddress, List<OrderLineDto> Items);

/// <summary>Skrócona informacja o zamówieniu na liście "moje zamówienia".</summary>
public record OrderSummaryDto(int Id, OrderStatus Status, decimal Total, DateTimeOffset CreatedAt, int ItemCount);
