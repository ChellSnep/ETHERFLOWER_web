namespace EtherFlower.Core.Entities;

public class Order
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? ShippingAddress { get; set; }

    /// <summary>Właściciel zamówienia, gdy kupował zalogowany użytkownik (zakup bez konta zostawia null).</summary>
    public string? UserId { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;
    public decimal Total { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<OrderItem> Items { get; set; } = [];
}
