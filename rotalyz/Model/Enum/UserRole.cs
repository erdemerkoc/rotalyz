using System;
using System.Collections.Generic;
using System.Text;

namespace rotalyz.Model.Enum
{
    public enum UserRole
    {
        Customer = 1,
        Courier = 2,
        ShopOwner = 3
    }

    public static class UserRoleExtensions
    {
        public static string ToFriendlyString(this UserRole role)
        {
            return role switch
            {
                UserRole.Customer => "Müşteri",
                UserRole.Courier => "Kurye",
                UserRole.ShopOwner => "Dükkan Sahibi",
                _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
            };
        }
    }
}