using Rotalyz.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace rotalyz.Model.Entity
{
    public class OrderItem
    {
        public long Id { get; set; }

        public long OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public long ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        // Sipariş anındaki ürün fiyatı
        public decimal UnitPrice { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset UpdatedDate { get; set; }

    }
}
