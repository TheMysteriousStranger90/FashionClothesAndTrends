using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Domain.Specifications;

/// <summary>An order to be edited (tracked), with the delivery method it was placed with.</summary>
public class OrderWithDeliveryMethodSpecification : BaseSpecification<Order>
{
    public OrderWithDeliveryMethodSpecification(Guid id) : base(o => o.Id == id)
    {
        AddInclude(o => o.DeliveryMethod);
    }
}
