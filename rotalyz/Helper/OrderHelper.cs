using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using Rotalyz.Entities;

namespace rotalyz.Helpers
{
    public readonly record struct OrderDurationResult(
        double CourierToShopKm,
        double ShopToCustomerKm,
        double TotalDistanceKm,
        int EstimatedMinutes,
        string FormattedDuration);

    public static class OrderHelper
    {
        private const double AverageCourierSpeedKmh = 30.0;

        private readonly record struct OrderDurationCacheKey(
            double CourierLatitude,
            double CourierLongitude,
            double ShopLatitude,
            double ShopLongitude,
            double DeliveryLatitude,
            double DeliveryLongitude);

        private readonly record struct RouteLegCacheKey(
            double StartLatitude,
            double StartLongitude,
            double EndLatitude,
            double EndLongitude);

        private static readonly GoogleRoutesService _googleRoutesService = new();

        // Aynı koordinat parametreleriyle gelen hesaplama isteklerini saklayan HashMap önbellekleri
        private static readonly Dictionary<OrderDurationCacheKey, OrderDurationResult> _durationCache = new();
        private static readonly Dictionary<RouteLegCacheKey, (double MesafeKm, string Sure)> _legCache = new();
        private static readonly object _cacheLock = new();
        private static readonly SemaphoreSlim _calculationSemaphore = new(1, 1);

        public static async Task<OrderDurationResult> CalculateEstimatedDurationAsync(
            double courierLatitude,
            double courierLongitude,
            double shopLatitude,
            double shopLongitude,
            double deliveryLatitude,
            double deliveryLongitude)
        {
            var cacheKey = new OrderDurationCacheKey(
                NormalizeCoordinate(courierLatitude),
                NormalizeCoordinate(courierLongitude),
                NormalizeCoordinate(shopLatitude),
                NormalizeCoordinate(shopLongitude),
                NormalizeCoordinate(deliveryLatitude),
                NormalizeCoordinate(deliveryLongitude));

            lock (_cacheLock)
            {
                if (_durationCache.TryGetValue(cacheKey, out OrderDurationResult cachedResult))
                {
                    return cachedResult;
                }
            }

            await _calculationSemaphore.WaitAsync();
            try
            {
                lock (_cacheLock)
                {
                    if (_durationCache.TryGetValue(cacheKey, out OrderDurationResult cachedResult))
                    {
                        return cachedResult;
                    }
                }

                bool shouldCache = true;
                double courierToShopKm;
                double shopToCustomerKm;
                int estimatedMinutes;

                try
                {
                    Task<(double MesafeKm, string Sure)> courierToShopTask = GetLegRouteAsync(
                        cacheKey.CourierLatitude,
                        cacheKey.CourierLongitude,
                        cacheKey.ShopLatitude,
                        cacheKey.ShopLongitude);

                    Task<(double MesafeKm, string Sure)> shopToCustomerTask = GetLegRouteAsync(
                        cacheKey.ShopLatitude,
                        cacheKey.ShopLongitude,
                        cacheKey.DeliveryLatitude,
                        cacheKey.DeliveryLongitude);

                    await Task.WhenAll(courierToShopTask, shopToCustomerTask);

                    var courierToShop = await courierToShopTask;
                    var shopToCustomer = await shopToCustomerTask;

                    courierToShopKm = courierToShop.MesafeKm;
                    shopToCustomerKm = shopToCustomer.MesafeKm;

                    double totalDistanceKm = courierToShopKm + shopToCustomerKm;
                    double totalSeconds =
                        ParseGoogleDurationSeconds(courierToShop.Sure) +
                        ParseGoogleDurationSeconds(shopToCustomer.Sure);

                    estimatedMinutes = totalSeconds > 0
                        ? Math.Max(1, (int)Math.Ceiling(totalSeconds / 60.0))
                        : EstimateMinutesFromKilometers(totalDistanceKm);
                }
                catch (Exception ex)
                {
                    if (ex is HttpRequestException or TaskCanceledException)
                    {
                        shouldCache = false;
                    }

                    courierToShopKm = CoordinateHelper.CalculateDistance(
                        cacheKey.CourierLatitude,
                        cacheKey.CourierLongitude,
                        cacheKey.ShopLatitude,
                        cacheKey.ShopLongitude) / 1000.0;

                    shopToCustomerKm = CoordinateHelper.CalculateDistance(
                        cacheKey.ShopLatitude,
                        cacheKey.ShopLongitude,
                        cacheKey.DeliveryLatitude,
                        cacheKey.DeliveryLongitude) / 1000.0;

                    estimatedMinutes = EstimateMinutesFromKilometers(courierToShopKm + shopToCustomerKm);
                }

                double summedDistanceKm = courierToShopKm + shopToCustomerKm;
                string formattedDuration = FormatEstimatedDuration(estimatedMinutes, summedDistanceKm);

                var result = new OrderDurationResult(
                    courierToShopKm,
                    shopToCustomerKm,
                    summedDistanceKm,
                    estimatedMinutes,
                    formattedDuration);

                if (shouldCache)
                {
                    lock (_cacheLock)
                    {
                        _durationCache[cacheKey] = result;
                    }
                }

                return result;
            }
            finally
            {
                _calculationSemaphore.Release();
            }
        }

        private static async Task<(double MesafeKm, string Sure)> GetLegRouteAsync(
            double startLatitude,
            double startLongitude,
            double endLatitude,
            double endLongitude)
        {
            var legKey = new RouteLegCacheKey(startLatitude, startLongitude, endLatitude, endLongitude);

            lock (_cacheLock)
            {
                if (_legCache.TryGetValue(legKey, out var cachedLeg))
                {
                    return cachedLeg;
                }
            }

            if (startLatitude == endLatitude && startLongitude == endLongitude)
            {
                var zeroLeg = (0.0, "0s");
                lock (_cacheLock)
                {
                    _legCache[legKey] = zeroLeg;
                }

                return zeroLeg;
            }

            var routeLeg = await _googleRoutesService.MesafeHesaplaAsync(
                startLatitude,
                startLongitude,
                endLatitude,
                endLongitude);

            lock (_cacheLock)
            {
                _legCache[legKey] = routeLeg;
            }

            return routeLeg;
        }

        public static Task<string> GetOrderDurationDisplayAsync(Order order)
        {
            ArgumentNullException.ThrowIfNull(order);

            return GetOrderDurationDisplayAsync(
                order.Status,
                order.Courier?.Latitude,
                order.Courier?.Longitude,
                order.Shop.Latitude,
                order.Shop.Longitude,
                order.DeliveryLatitude,
                order.DeliveryLongitude);
        }

        public static async Task<string> GetOrderDurationDisplayAsync(
            OrderStatus status,
            double? courierLatitude,
            double? courierLongitude,
            double shopLatitude,
            double shopLongitude,
            double deliveryLatitude,
            double deliveryLongitude)
        {
            switch (status)
            {
                case OrderStatus.Pending:
                    return "Bekleniyor";

                case OrderStatus.Assigned when courierLatitude.HasValue && courierLongitude.HasValue:
                    OrderDurationResult estimate = await CalculateEstimatedDurationAsync(
                        courierLatitude.Value,
                        courierLongitude.Value,
                        shopLatitude,
                        shopLongitude,
                        deliveryLatitude,
                        deliveryLongitude);
                    return estimate.FormattedDuration;

                case OrderStatus.Assigned:
                    return "Bekleniyor";

                case OrderStatus.Delivered:
                    return "Teslim Edildi";

                case OrderStatus.Cancelled:
                    return "İptal Edildi";

                default:
                    return "Bekleniyor";
            }
        }

        private static int EstimateMinutesFromKilometers(double totalDistanceKm)
        {
            return Math.Max(1, (int)Math.Ceiling((totalDistanceKm / AverageCourierSpeedKmh) * 60.0));
        }

        private static double ParseGoogleDurationSeconds(string? durationText)
        {
            if (string.IsNullOrWhiteSpace(durationText))
                return 0;

            ReadOnlySpan<char> span = durationText.AsSpan().Trim();
            if (span.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            {
                span = span[..^1];
            }

            return double.TryParse(span, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds) && seconds > 0
                ? seconds
                : 0;
        }

        private static double NormalizeCoordinate(double value)
        {
            double rounded = Math.Round(value, 6);
            return rounded == 0 ? 0.0 : rounded;
        }

        private static string FormatEstimatedDuration(int estimatedMinutes, double totalDistanceKm)
        {
            string distanceText = totalDistanceKm.ToString("0.00", CultureInfo.InvariantCulture);

            if (estimatedMinutes >= 60)
            {
                int hours = estimatedMinutes / 60;
                int remainingMinutes = estimatedMinutes % 60;
                string timePart = remainingMinutes > 0
                    ? $"~{hours} sa {remainingMinutes} dk"
                    : $"~{hours} sa";

                return $"{timePart} ({distanceText} km)";
            }

            return $"~{estimatedMinutes} dk ({distanceText} km)";
        }

        public static bool TryGetOrderIdFromGrid(DataGridView grid, int rowIndex, out long orderId)
        {
            orderId = 0;

            if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                return false;

            object? cellValue = grid.Rows[rowIndex].Cells["Id"].Value;
            if (cellValue == null)
                return false;

            orderId = Convert.ToInt64(cellValue);
            return true;
        }

        public static async Task<bool> TryCancelOrderAsync(
            AppDbContext context,
            long? selectedOrderId,
            Expression<Func<Order, bool>> ownershipFilter,
            bool restoreStock,
            bool clearCourier = false)
        {
            if (selectedOrderId == null)
            {
                MessageBox.Show("Lütfen bir sipariş seçin.");
                return false;
            }

            var order = await context.Orders
                .Where(o => o.Id == selectedOrderId.Value)
                .FirstOrDefaultAsync(ownershipFilter);

            if (order == null)
            {
                MessageBox.Show("Sipariş bulunamadı veya size ait değil.");
                return false;
            }

            if (order.Status == OrderStatus.Delivered)
            {
                MessageBox.Show("Teslim edilmiş sipariş iptal edilemez.");
                return false;
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                MessageBox.Show("Bu sipariş zaten iptal edilmiş.");
                return false;
            }

            DialogResult result = MessageBox.Show(
                "Bu siparişi iptal etmek istediğinize emin misiniz?",
                "Sipariş İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return false;

            if (restoreStock)
            {
                await RestoreOrderStockAsync(context, order.Id);
            }

            if (clearCourier)
            {
                order.CourierId = null;
            }

            order.Status = OrderStatus.Cancelled;

            await context.SaveChangesAsync();

            MessageBox.Show("Sipariş başarıyla iptal edildi.");
            return true;
        }

        private static async Task RestoreOrderStockAsync(AppDbContext context, long orderId)
        {
            var orderItems = await context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                if (item.Product != null)
                {
                    item.Product.Stock += item.Quantity;
                }
            }
        }
    }
}
