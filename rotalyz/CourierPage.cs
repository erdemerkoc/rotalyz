using Microsoft.EntityFrameworkCore;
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
using System.Globalization;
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

        public CourierPage(AppDbContext context, User user)
        {
            InitializeComponent();

            _context = context;
            _user = user;

            //this.Load += CourierCoordinate!;
            btnSaveCoordinate.Click += btnSaveCoordinate_Click!;
            btnAcceptOrder.Click += btnAcceptOrder_Click!;
            dgvOrders.CellClick += dgvOrders_CellClick!;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            
            dgvAssignedOrder.CellClick += dgvAssignedOrder_CellClick!;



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

                string courier =
                    $"{_user.Latitude.Value.ToString(CultureInfo.InvariantCulture)},{_user.Longitude.Value.ToString(CultureInfo.InvariantCulture)}";

                string restaurant =
                    $"{order.Shop.Latitude.ToString(CultureInfo.InvariantCulture)},{order.Shop.Longitude.ToString(CultureInfo.InvariantCulture)}";

                string customer =
                    $"{order.DeliveryLatitude.ToString(CultureInfo.InvariantCulture)},{order.DeliveryLongitude.ToString(CultureInfo.InvariantCulture)}";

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
        private async Task LoadCourierAssignedOrdersAsync()
        {
            var assignedOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == OrderStatus.Assigned
                            && o.CourierId == _user.Id)

                .Select(o => new
                {
                    o.Id,
                    o.CustomerId,
                    ShopName = o.Shop.Name,
                    o.TotalPrice,
                    o.DeliveryLatitude,
                    o.DeliveryLongitude,
                    o.CreatedDate
                })
                .ToListAsync();
            dgvAssignedOrder.DataSource = assignedOrders;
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

                var orders = await _context.Orders
                    .AsNoTracking()
                    .Where(o => o.Status == OrderStatus.Pending
                                && o.CourierId == null)
                    .Select(o => new
                    {
                        o.Id,
                        o.CustomerId,
                        ShopName = o.Shop.Name,
                        o.TotalPrice,
                        o.DeliveryLatitude,
                        o.DeliveryLongitude,
                        o.CreatedDate
                    })
                    .ToListAsync();

                orders = orders
                    .OrderBy(o => CalculateDistance(
                        userLatitude,
                        userLongitude,
                        o.DeliveryLatitude,
                        o.DeliveryLongitude))
                    .ToList();

                dgvOrders.DataSource = orders;
            }
            finally
            {
                _isLoadingOrders = false;

            }
        }
        private double CalculateDistance(double? userLatitude, double? userLongitude, double latitude, double longitude)
        {
            if (userLatitude == null || userLongitude == null)
                throw new ArgumentException("Kullanıcı koordinatları boş olamaz.");

            const double EarthRadius = 6371000; // Metre

            double lat1 = userLatitude.Value * Math.PI / 180;
            double lon1 = userLongitude.Value * Math.PI / 180;

            double lat2 = latitude * Math.PI / 180;
            double lon2 = longitude * Math.PI / 180;

            double deltaLat = lat2 - lat1;
            double deltaLon = lon2 - lon1;

            double a = Math.Pow(Math.Sin(deltaLat / 2), 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Pow(Math.Sin(deltaLon / 2), 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadius * c;
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _isLoadingOrders || _isAcceptingOrder)
                return;

            selectedOrderId = Convert.ToInt64(
                dgvOrders.Rows[e.RowIndex].Cells["Id"].Value);

            _isAcceptingOrder = true;

            try
            {
                await OpenGoogleMapsRouteAsync(selectedOrderId.Value);
            }
            finally
            {
                _isAcceptingOrder = false;
            }
        }

        private async void dgvAssignedOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _isLoadingOrders || _isAcceptingOrder)
                return;

            selectedOrderId = Convert.ToInt64(
                dgvAssignedOrder.Rows[e.RowIndex].Cells["Id"].Value);

            _isAcceptingOrder = true;

            try
            {
                await OpenGoogleMapsRouteAsync(selectedOrderId.Value);
            }
            finally
            {
                _isAcceptingOrder = false;
            }
        }

        private async void btnSaveCoordinate_Click(object sender, EventArgs e)
        {
            string coordinateText = txtCoordinate.Text.Trim();

            string[] coordinates = coordinateText.Split(',');

            if (coordinates.Length != 2 ||
                !double.TryParse(coordinates[0].Trim(), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double latitude) ||
                !double.TryParse(coordinates[1].Trim(), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double longitude))
            {
                MessageBox.Show("Koordinat formatı hatalı!");
                return;
            }

            if (latitude < -90 || latitude > 90 ||
                longitude < -180 || longitude > 180)
            {
                MessageBox.Show("Geçersiz koordinat!");
                return;
            }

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

        private async void btnAcceptOrder_Click(object sender, EventArgs e)
        {
            
            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            _isAcceptingOrder = true;
            btnAcceptOrder.Enabled = false;

            try
            {
                if (selectedOrderId == null)
                {
                    MessageBox.Show("Lütfen bir sipariş seçin.");
                    return;
                }

                var order = await _context.Orders
                    .FirstOrDefaultAsync(o => o.Id == selectedOrderId);

                if (order == null || order.CourierId != null)
                {
                    MessageBox.Show("Sipariş artık müsait değil.");
                    return;
                }

                order.CourierId = _user.Id;
                order.Status = OrderStatus.Assigned;

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla kabul edildi.");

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
                btnAcceptOrder.Enabled = true;
            }
        }

        private async void orderDelivered_Click(object sender, EventArgs e)
        {
            await LoadCourierPageAsync();

            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            _isAcceptingOrder = true;
            btnAcceptOrder.Enabled = false;

            try
            {
                if (selectedOrderId == null)
                {
                    MessageBox.Show("Lütfen bir sipariş seçin.");
                    return;
                }

                var order = await _context.Orders
                    .FirstOrDefaultAsync(o =>
                        o.Id == selectedOrderId &&
                        o.CourierId == _user.Id);

                if (order == null)
                {
                    MessageBox.Show("Sipariş bulunamadı veya size ait değil.");
                    return;
                }

                if (order.Status == OrderStatus.Delivered)
                {
                    MessageBox.Show("Bu sipariş zaten teslim edilmiş.");
                    return;
                }

                order.Status = OrderStatus.Delivered;
                order.DeliveryDate = DateTime.Now;

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla teslim edildi.");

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
                btnAcceptOrder.Enabled = true;
            }
        }

        private async void btnOrderCancelled_Click(object sender, EventArgs e)
        {
            if (_isLoadingOrders || _isAcceptingOrder)
                return;

            _isAcceptingOrder = true;
            btnOrderCancelled.Enabled = false;

            try
            {
                if (selectedOrderId == null)
                {
                    MessageBox.Show("Lütfen bir sipariş seçin.");
                    return;
                }

                var order = await _context.Orders
                    .FirstOrDefaultAsync(o =>
                        o.Id == selectedOrderId &&
                        o.CourierId == _user.Id);

                if (order == null)
                {
                    MessageBox.Show("Sipariş bulunamadı veya size ait değil.");
                    return;
                }

                if (order.Status == OrderStatus.Delivered)
                {
                    MessageBox.Show("Teslim edilmiş sipariş iptal edilemez.");
                    return;
                }

                if (order.Status == OrderStatus.Cancelled)
                {
                    MessageBox.Show("Bu sipariş zaten iptal edilmiş.");
                    return;
                }

                var result = MessageBox.Show(
                    "Bu siparişi iptal etmek istediğinize emin misiniz?",
                    "Sipariş İptali",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                order.Status = OrderStatus.Cancelled;
                order.CourierId = null;

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla iptal edildi.");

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
                btnOrderCancelled.Enabled = true;
            }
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
        }
    }
}
