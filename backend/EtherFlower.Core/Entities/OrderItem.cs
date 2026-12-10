namespace EtherFlower.Core.Entities;

/// <summary>Pozycja zamówienia. Klucz złożony (OrderId, ProductId).</summary>
public class OrderItem
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    /// <summary>Cena kopiowana w chwili zakupu – późniejsza zmiana ceny produktu nie zmienia zamówienia.</summary>
    public decimal UnitPrice { get; set; }
}
