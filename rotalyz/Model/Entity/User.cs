using System;
using System.Collections.Generic;
using System.Text;
using Rotalyz.Entities;
using rotalyz.Model.Enum;
namespace rotalyz.Model.Entity
{
    public class User
    {
        public long Id { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset UpdatedDate { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }
        
        //konum
        public double? Latitude { get; set; }

        public double? Longitude { get; set; }


        // Kullanıcının müşteri olarak verdiği siparişler
        public ICollection<Order> CustomerOrders { get; set; }
            = new List<Order>();

        // Kullanıcıya kurye olarak atanan siparişler
        public ICollection<Order> CourierOrders { get; set; }
            = new List<Order>();
        
    }
}
