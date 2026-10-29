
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

        // Sipariş bilgileri
        public string Product { get; set; } = string.Empty;



        public DateTimeOffset? DeliveryDate { get; set; }

        // Siparişin ait olduğu dükkan
        public long ShopId { get; set; }
        public Shop Shop { get; set; } = null!;

        // Sipariş durumu
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
    }
}
