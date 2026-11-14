
using rotalyz.Model.Entity;
using System;
using rotalyz.Model.Enum;
namespace Rotalyz.Entities
{
    public class Order
    {
        public long Id { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset UpdatedDate { get; set; }

        // Siparişi veren müşteri
        public long CustomerId { get; set; }
        public User Customer { get; set; } = null!;

        // Siparişe atanan kurye
        public long? CourierId { get; set; }
        public User? Courier { get; set; }

        public DateTimeOffset? DeliveryDate { get; set; }

        // Siparişin ait olduğu dükkan
        public long ShopId { get; set; }
        public Shop Shop { get; set; } = null!;

        // Sipariş durumu
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public double DeliveryLatitude { get; set; }
        public double DeliveryLongitude { get; set; }

        public decimal TotalPrice { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();



    }
}
