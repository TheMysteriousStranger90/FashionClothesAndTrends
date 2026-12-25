namespace FashionClothesAndTrends.Application.DTOs;

/// <summary>What an administrator may change. The payment status comes from Stripe and the lines are what was bought.</summary>
public class OrderUpdateDto
{
    public Guid? DeliveryMethodId { get; set; }
    public AddressDto ShipToAddress { get; set; } = null!;
}
