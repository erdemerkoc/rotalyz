using System;
using System.Collections.Generic;
using System.Text;

namespace rotalyz.Model.Enum
{
    public enum OrderStatus
    {
        Pending = 1,
        Assigned = 2,
        Delivered = 3,
        Cancelled = 4,

    }
    public static class OrderStatusExtensions
    {
        public static string ToFriendlyString(this OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Sipariş Bekliyor",
                OrderStatus.Assigned => "Atandı",
                OrderStatus.Delivered => "Teslim Edildi",
                OrderStatus.Cancelled => "İptal Edildi",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }
    }
}
