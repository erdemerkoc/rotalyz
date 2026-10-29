
using System;
using System.Collections.Generic;
using rotalyz.Model.Entity;
using Rotalyz.Entities;

namespace Rotalyz.Entities
{
    public class Shop
    {
        public long Id { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset UpdatedDate { get; set; }

        public string Name { get; set; } = string.Empty;

        // Dükkan sahibinin Foreign Key alanı
        public long OwnerId { get; set; }

        // Dükkan sahibine erişim
        public User Owner { get; set; } = null!;
        //mağazanın konumunu rota mesafesi hesaplamasında kullanabilirsin.
        public double Latitude { get; set; }

        public double Longitude { get; set; }
        
        // Dükkanın siparişleri
        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
