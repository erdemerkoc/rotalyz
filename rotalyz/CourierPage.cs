using Microsoft.EntityFrameworkCore;
using rotalyz.Helpers;
using rotalyz.Model.Entity;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using Rotalyz.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;


namespace rotalyz
{
    public partial class CourierPage : Form
    {
        private AppDbContext _context;
        private readonly User _user;
        private long? selectedOrderId;
        private bool _isLoadingOrders = false;
        private bool _isAcceptingOrder = false;

        private sealed class OrderGridRow
        {
            public long Id { get; init; }
            public long CustomerId { get; init; }
            public string ShopName { get; init; } = string.Empty;
            public decimal TotalPrice { get; init; }
            public double DeliveryLatitude { get; init; }
            public double DeliveryLongitude { get; init; }
            public DateTimeOffset CreatedDate { get; init; }
        }

        public CourierPage(AppDbContext context, User user)
        {
            InitializeComponent();

            _context = context;
            _user = user;

            btnSaveCoordinate.Click += btnSaveCoordinate_Click!;
            dgvOrders.CellClick += dgvOrders_CellClick!;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
        }

        private async void CourierPage_Load(object sender, EventArgs e)
        {
            await LoadCourierPageAsync();
        }
        private async Task OpenGoogleMapsRouteAsync(long orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Shop)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                {
                    MessageBox.Show("Sipariş bulunamadı.");
                    return;
                }

                if (_user.Latitude == null || _user.Longitude == null)
                {
                    MessageBox.Show("Kurye konumu bulunamadı.");
                    return;
                }
                string courier = CoordinateHelper.FormatCoordinate(_user.Latitude.Value, _user.Longitude.Value);
                string restaurant = CoordinateHelper.FormatCoordinate(order.Shop.Latitude, order.Shop.Longitude);
                string customer = CoordinateHelper.FormatCoordinate(order.DeliveryLatitude, order.DeliveryLongitude);

                string url = $"https://www.google.com/maps/dir/{courier}/{restaurant}/{customer}";

                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rota oluşturulamadı: " + ex.Message);
            }
        }
        private Task<List<OrderGridRow>> GetOrdersForGridAsync(Expression<Func<Order, bool>> filter)
        {
            return _context.Orders
                .AsNoTracking()
                .Where(filter)
                .Select(o => new OrderGridRow
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    ShopName = o.Shop.Name,
                    TotalPrice = o.TotalPrice,
                    DeliveryLatitude = o.DeliveryLatitude,
                    DeliveryLongitude = o.DeliveryLongitude,
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();
        }

        private static void ConfigureOrderGridHeaders(DataGridView grid)
        {
            DataGridViewHelper.SetColumnHeaders(
                grid,
                (nameof(OrderGridRow.Id), "Sipariş No"),
                (nameof(OrderGridRow.CustomerId), "Müşteri No"),
                (nameof(OrderGridRow.ShopName), "Restoran"),
                (nameof(OrderGridRow.TotalPrice), "Toplam Tutar"),
                (nameof(OrderGridRow.DeliveryLatitude), "Teslimat Enlemi"),
                (nameof(OrderGridRow.DeliveryLongitude), "Teslimat Boylamı"),
                (nameof(OrderGridRow.CreatedDate), "Oluşturulma Tarihi"));
        }

        private async Task LoadCourierAssignedOrdersAsync()
        {
            dgvAssignedOrder.DataSource = await GetOrdersForGridAsync(
                o => o.Status == OrderStatus.Assigned && o.CourierId == _user.Id);
            ConfigureOrderGridHeaders(dgvAssignedOrder);
        }

        private async Task LoadCourierPageAsync()
        {
            await LoadDeliveredOrdersAsync();
            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            _isLoadingOrders = true;

            try
            {
                await LoadCourierAssignedOrdersAsync();

                double? userLatitude = _user.Latitude;
                double? userLongitude = _user.Longitude;

                var orders = await GetOrdersForGridAsync(
                    o => o.Status == OrderStatus.Pending && o.CourierId == null);

                orders = orders
                    .OrderBy(o => CoordinateHelper.CalculateDistance(
                        userLatitude,
                        userLongitude,
                        o.DeliveryLatitude,
                        o.DeliveryLongitude))
                    .ToList();

                dgvOrders.DataSource = orders;
                ConfigureOrderGridHeaders(dgvOrders);
            }
            finally
            {
                _isLoadingOrders = false;
            }
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            await HandleOrderGridCellClickAsync(dgvOrders, e.RowIndex);
        }

        private async void dgvAssignedOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            await HandleOrderGridCellClickAsync(dgvAssignedOrder, e.RowIndex);
        }

        private async Task HandleOrderGridCellClickAsync(DataGridView grid, int rowIndex)
        {
            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            if (!OrderHelper.TryGetOrderIdFromGrid(grid, rowIndex, out long orderId))
                return;

            selectedOrderId = orderId;
            _isAcceptingOrder = true;

            try
            {
                DialogResult sonuc = MessageBox.Show(
                    "Google Maps üzerinden rotaya yönlendirilmek ister misiniz?",
                    "Rota Yönlendirme",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    await OpenGoogleMapsRouteAsync(orderId);
                }
            }
            finally
            {
                _isAcceptingOrder = false;
            }
        }

        private async void btnSaveCoordinate_Click(object sender, EventArgs e)
        {
            if (!CoordinateHelper.TryParseOrShowWarning(txtCoordinate.Text, out double latitude, out double longitude))
                return;

            try
            {
                var courier = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == _user.Id);

                if (courier == null)
                {
                    MessageBox.Show("Kurye bulunamadı!");
                    return;
                }

                courier.Latitude = latitude;
                courier.Longitude = longitude;

                await _context.SaveChangesAsync();

                _user.Latitude = latitude;
                _user.Longitude = longitude;

                MessageBox.Show("Konum başarıyla güncellendi!");

                await LoadCourierPageAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private async Task ExecuteOrderActionAsync(Button actionButton, Func<long, Task<bool>> orderActionAsync)
        {
            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            _isAcceptingOrder = true;
            actionButton.Enabled = false;

            try
            {
                if (selectedOrderId == null)
                {
                    MessageBox.Show("Lütfen bir sipariş seçin.");
                    return;
                }

                bool succeeded = await orderActionAsync(selectedOrderId.Value);
                if (!succeeded)
                    return;

                selectedOrderId = null;
                _isAcceptingOrder = false;

                await LoadCourierPageAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                _isAcceptingOrder = false;
                actionButton.Enabled = true;
            }
        }

        private async void btnAcceptOrder_Click(object sender, EventArgs e)
        {
            await ExecuteOrderActionAsync(btnAcceptOrder, async orderId =>
            {
                var order = await _context.Orders
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null || order.CourierId != null)
                {
                    MessageBox.Show("Sipariş artık müsait değil.");
                    return false;
                }

                order.CourierId = _user.Id;
                order.Status = OrderStatus.Assigned;

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla kabul edildi.");
                return true;
            });
        }

        private async void orderDelivered_Click(object sender, EventArgs e)
        {
            await ExecuteOrderActionAsync(orderDelivered, async orderId =>
            {
                var order = await _context.Orders
                    .FirstOrDefaultAsync(o =>
                        o.Id == orderId &&
                        o.CourierId == _user.Id);

                if (order == null)
                {
                    MessageBox.Show("Sipariş bulunamadı veya size ait değil.");
                    return false;
                }

                if (order.Status == OrderStatus.Delivered)
                {
                    MessageBox.Show("Bu sipariş zaten teslim edilmiş.");
                    return false;
                }

                order.Status = OrderStatus.Delivered;
                order.DeliveryDate = DateTimeOffset.UtcNow;

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla teslim edildi.");
                return true;
            });
        }

        private async void btnOrderCancelled_Click(object sender, EventArgs e)
        {
            await ExecuteOrderActionAsync(btnOrderCancelled, orderId =>
                OrderHelper.TryCancelOrderAsync(
                    _context,
                    orderId,
                    o => o.CourierId == _user.Id,
                    restoreStock: false,
                    clearCourier: true));
        }
        private async Task LoadDeliveredOrdersAsync()
        {
            var deliveredOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CourierId == _user.Id &&
                            o.Status == OrderStatus.Delivered)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerId,
                    ShopName = o.Shop.Name,
                    o.TotalPrice,
                    o.DeliveryDate,
                    o.DeliveryLatitude,
                    o.DeliveryLongitude
                })
                .ToListAsync();

            dgvDeliveredOrder.DataSource = deliveredOrders;
            DataGridViewHelper.SetColumnHeaders(
                dgvDeliveredOrder,
                (nameof(Order.Id), "Sipariş No"),
                (nameof(Order.CustomerId), "Müşteri No"),
                ("ShopName", "Restoran"),
                (nameof(Order.TotalPrice), "Toplam Tutar"),
                (nameof(Order.DeliveryDate), "Teslim Tarihi"),
                (nameof(Order.DeliveryLatitude), "Teslimat Enlemi"),
                (nameof(Order.DeliveryLongitude), "Teslimat Boylamı"));
        }
    }
}
