using FashionClothesAndTrends.Domain.Common;
using FashionClothesAndTrends.Domain.Entities.Enums;

namespace FashionClothesAndTrends.Domain.Entities.OrderAggregate;

public class Order : BaseEntity
{
    public Order()
    {
    }

    public Order(List<OrderItem> orderItems, string buyerEmail, AddressAggregate shipToAddress,
        DeliveryMethod deliveryMethod, decimal subtotal, string paymentIntentId, Coupon? coupon = null)
    {
        BuyerEmail = buyerEmail;
        ShipToAddress = shipToAddress;
        DeliveryMethod = deliveryMethod;
        OrderItems = orderItems;
        Subtotal = subtotal;
        PaymentIntentId = paymentIntentId;
        Coupon = coupon;
    }

    public string BuyerEmail { get; set; } = null!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public AddressAggregate ShipToAddress { get; set; } = null!;
    public DeliveryMethod DeliveryMethod { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public Guid? CouponId { get; set; }
    public Coupon? Coupon { get; set; }
    public decimal Subtotal { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string PaymentIntentId { get; set; } = null!;

    public decimal GetTotal()
    {
        decimal discount = 0;

        if (Coupon != null && Coupon.IsActive && Coupon.ExpiryDate > DateTime.UtcNow)
        {
            discount = Subtotal * Coupon.DiscountPercentage / 100;
        }

        decimal deliveryPrice = DeliveryMethod?.Price ?? 0;

        return Subtotal + deliveryPrice - discount;
    }
}
