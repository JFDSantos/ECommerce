using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Total { get; set; }
    public Guid ShippingAddressId { get; set; }

    public Address ShippingAddress { get; set; } = null!;
    public Payment? Payment { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
