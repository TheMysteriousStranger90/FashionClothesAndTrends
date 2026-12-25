using FashionClothesAndTrends.Domain.Common;
using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Entities.OrderAggregate;

public class OrderHistory : BaseEntity
{
    /// <summary>The order this entry records; null when the order is unknown (old data).</summary>
    public Guid? OrderId { get; set; }
    public Order? Order { get; set; }

    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    /// <summary>The status when the entry was written. The current one is on <see cref="Order"/>.</summary>
    public OrderStatus Status { get; set; }
    public required string ShippingAddress { get; set; }
    public ICollection<OrderItemHistory> OrderItems { get; set; } = [];
    public required string UserId { get; set; }
    public User User { get; set; } = null!;
}
