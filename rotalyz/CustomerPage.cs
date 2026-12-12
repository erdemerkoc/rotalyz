using Microsoft.EntityFrameworkCore;
using rotalyz.Helpers;
using rotalyz.Model.Entity;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using Rotalyz.Entities;
using System.ComponentModel;
using System.Linq;

namespace rotalyz
{
    public partial class CustomerPage : Form
    {
        private readonly AppDbContext _context;
        private readonly User _user;
        private Product? selectedProduct;
        //sepetteki ürünleri ve adetlerini tutmak için oluşturulmuş bir CartItem sınıfıdır.
        private sealed class CartItem
        {
            public Product Product { get; set; } = null!;
            public int Quantity { get; set; }
        }

        private sealed class ShopProductGridRow
        {
            [Browsable(false)]
            public Product Product { get; init; } = null!;

            public long Id => Product.Id;
            public string Name => Product.Name;
            public string ShopName => Product.Shop?.Name ?? string.Empty;
            public decimal Price => Product.Price;
            public int Stock => Product.Stock;
        }

        private sealed class CustomerOrderGridRow
        {
            public long Id { get; init; }
            public string ShopName { get; init; } = string.Empty;
            public decimal TotalPrice { get; init; }
            public OrderStatus Status { get; init; }
            public string EstimatedDuration { get; init; } = string.Empty;
            public DateTimeOffset CreatedDate { get; init; }
            public DateTimeOffset? DeliveryDate { get; init; }
        }

        private readonly List<CartItem> _cart = new();

        public CustomerPage(AppDbContext context, User user)
        {
            InitializeComponent();
            _context = context;
            _user = user;

            this.Load += CustomerCoordinate!;
            this.Load += CutomerPage_Load!;
            listViewOrder.View = View.Details;
            listViewOrder.FullRowSelect = true;
            listViewOrder.GridLines = true;

            listViewOrder.Columns.Add("Ürün", 150);
            listViewOrder.Columns.Add("Adet", 70);
            listViewOrder.Columns.Add("Birim Fiyat", 100);
            listViewOrder.Columns.Add("Toplam", 100);

        }

        private async void CustomerCoordinate(object sender, EventArgs e)
        {
            try
            {
                if (_user == null)
                {
                    label1.Text = "Kullanıcı bulunamadı.";
                    return;
                }

                if (_user.Latitude == null || _user.Longitude == null)
                {
                    label1.Text = "Koordinat bilgisi bulunamadı.";
                    return;
                }

                label1.Text =
                    $"Enlem: {_user.Latitude}\nBoylam: {_user.Longitude}";
            }
            catch (Exception ex)
            {
                label1.Text = $"Hata: {ex.Message}";
            }
        }

        private async void CutomerPage_Load(object sender, EventArgs e)
        {
            await LoadShopSelectAsync();
            await LoadCustomerPageAsync();
        }

        private async Task LoadCustomerPageAsync()
        {
            await LoadProductsAsync(GetSelectedShopId());
            await LoadCustomerOrdersAsync();
        }

        private async Task LoadCustomerOrdersAsync()
        {
            var rawOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CustomerId == _user.Id)
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.Id,
                    ShopName = o.Shop.Name,
                    o.TotalPrice,
                    o.Status,
                    CourierLatitude = o.Courier != null ? o.Courier.Latitude : (double?)null,
                    CourierLongitude = o.Courier != null ? o.Courier.Longitude : (double?)null,
                    ShopLatitude = o.Shop.Latitude,
                    ShopLongitude = o.Shop.Longitude,
                    o.DeliveryLatitude,
                    o.DeliveryLongitude,
                    o.CreatedDate,
                    o.DeliveryDate
                })
                .ToListAsync();

            var orders = new List<CustomerOrderGridRow>(rawOrders.Count);

            foreach (var o in rawOrders)
            {
                string estimatedDuration = await OrderHelper.GetOrderDurationDisplayAsync(
                    o.Status,
                    o.CourierLatitude,
                    o.CourierLongitude,
                    o.ShopLatitude,
                    o.ShopLongitude,
                    o.DeliveryLatitude,
                    o.DeliveryLongitude);

                orders.Add(new CustomerOrderGridRow
                {
                    Id = o.Id,
                    ShopName = o.ShopName,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status,
                    EstimatedDuration = estimatedDuration,
                    CreatedDate = o.CreatedDate,
                    DeliveryDate = o.DeliveryDate
                });
            }

            dgvOrder.DataSource = orders;
            DataGridViewHelper.SetColumnHeaders(
                dgvOrder,
                (nameof(CustomerOrderGridRow.Id), "Sipariş No"),
                (nameof(CustomerOrderGridRow.ShopName), "Restoran"),
                (nameof(CustomerOrderGridRow.TotalPrice), "Toplam Tutar"),
                (nameof(CustomerOrderGridRow.Status), "Durum"),
                (nameof(CustomerOrderGridRow.EstimatedDuration), "Sipariş Süresi"),
                (nameof(CustomerOrderGridRow.CreatedDate), "Oluşturulma Tarihi"),
                (nameof(CustomerOrderGridRow.DeliveryDate), "Teslim Tarihi"));

            UpdateOrderDurationLabel(orders);
        }

        private void UpdateOrderDurationLabel(List<CustomerOrderGridRow> orders)
        {
            CustomerOrderGridRow? targetOrder = selectedOrderId.HasValue
                ? orders.FirstOrDefault(o => o.Id == selectedOrderId.Value) ?? orders.FirstOrDefault()
                : orders.FirstOrDefault();

            if (targetOrder == null)
            {
                lblOrderDuration.Text = "Sipariş Süresi: -";
                return;
            }

            lblOrderDuration.Text = $"Sipariş Süresi (#{targetOrder.Id}): {targetOrder.EstimatedDuration}";
        }



        private async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Lütfen bir ürün seçin.");
                return;
            }

            if (cmbPiece.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ürün miktarını seçin.");
                return;
            }

            int quantity = Convert.ToInt32(cmbPiece.SelectedItem);

            var existingItem = _cart.FirstOrDefault(
                x => x.Product.Id == selectedProduct.Id);

            int currentQuantity = existingItem?.Quantity ?? 0;

            if (currentQuantity + quantity > selectedProduct.Stock)
            {
                MessageBox.Show("Yeterli stok bulunmuyor.");
                return;
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    Product = selectedProduct,
                    Quantity = quantity
                });
            }

            ListViewOrder();

            MessageBox.Show("Ürün sepete eklendi.");
        }
        private void ListViewOrder()
        {
            listViewOrder.Items.Clear();

            decimal total = 0;

            foreach (var cartItem in _cart)
            {
                decimal itemTotal = cartItem.Product.Price * cartItem.Quantity;
                total += itemTotal;

                ListViewItem item = new ListViewItem(cartItem.Product.Name);

                item.SubItems.Add(cartItem.Quantity.ToString());
                item.SubItems.Add(cartItem.Product.Price.ToString("C2"));
                item.SubItems.Add(itemTotal.ToString("C2"));

                item.Tag = cartItem.Product.Id;

                listViewOrder.Items.Add(item);
            }

            lblTotalPrice.Text = total.ToString("C2");
        }
        private async void btnCompleteTheOrder_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync(GetSelectedShopId());
            if (_cart.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş.");
                return;
            }

            if (_user.Latitude == null || _user.Longitude == null)
            {
                MessageBox.Show("Teslimat koordinatları bulunamadı.");
                return;
            }

            btnCreateOrder.Enabled = false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Ürünleri dükkânlarına göre gruplandır.
                var shopGroups = _cart.GroupBy(
                    x => x.Product.ShopId).ToList();

                foreach (var shopGroup in shopGroups)
                {
                    decimal totalPrice = 0;

                    Order order = new Order
                    {
                        CustomerId = _user.Id,
                        ShopId = shopGroup.Key,
                        CreatedDate = DateTimeOffset.UtcNow,
                        UpdatedDate = DateTimeOffset.UtcNow,
                        Status = OrderStatus.Pending,
                        DeliveryLatitude = _user.Latitude.Value,
                        DeliveryLongitude = _user.Longitude.Value
                    };

                    foreach (var cartItem in shopGroup)
                    {
                        // Ürünün güncel veritabanı kaydını getir.
                        var product = await _context.Products
                            .FirstOrDefaultAsync(
                                p => p.Id == cartItem.Product.Id);

                        if (product == null)
                        {
                            throw new Exception(
                                $"{cartItem.Product.Name} ürünü bulunamadı.");
                        }

                        // Güncel stok kontrolü.
                        if (product.Stock < cartItem.Quantity)
                        {
                            throw new Exception(
                                $"{product.Name} için yeterli stok bulunmuyor.");
                        }

                        // Stok azalt.
                        product.Stock -= cartItem.Quantity;

                        // Toplam fiyat hesapla.
                        totalPrice += product.Price * cartItem.Quantity;

                        // Sipariş detayını oluştur.
                        order.OrderItems.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            Quantity = cartItem.Quantity,
                            UnitPrice = product.Price
                        });
                    }

                    order.TotalPrice = totalPrice;

                    await _context.Orders.AddAsync(order);
                }

                // Siparişleri ve stokları kaydet.
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Sepeti temizle.
                _cart.Clear();

                ListViewOrder();

                selectedOrderId = null;

                // Güncel ürün, stok ve sipariş süresi bilgisini getir.
                await LoadCustomerPageAsync();

                string initialDuration = await OrderHelper.GetOrderDurationDisplayAsync(
                    OrderStatus.Pending,
                    courierLatitude: null,
                    courierLongitude: null,
                    shopLatitude: 0,
                    shopLongitude: 0,
                    deliveryLatitude: _user.Latitude.Value,
                    deliveryLongitude: _user.Longitude.Value);

                MessageBox.Show(
                    $"{shopGroups.Count} adet sipariş başarıyla oluşturuldu.\nSipariş Süresi: {initialDuration}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                MessageBox.Show(
                    "Sipariş oluşturulamadı:\n" + ex.Message);
            }
            finally
            {
                btnCreateOrder.Enabled = true;
            }
        }

        private void dgvShop_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgvShop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedProduct = (dgvShop.Rows[e.RowIndex].DataBoundItem as ShopProductGridRow)?.Product;

            cmbPiece.Items.Clear();

            if (selectedProduct == null)
                return;

            for (int i = 1; i <= selectedProduct.Stock; i++)
            {
                cmbPiece.Items.Add(i);
            }

            if (cmbPiece.Items.Count > 0)
                cmbPiece.SelectedIndex = 0;
            else
                MessageBox.Show("Bu ürün stokta bulunmuyor.");
        }

        private bool _isLoadingShops;

        private long GetSelectedShopId()
        {
            return cmbShopSelect.SelectedValue is long selectedShopId ? selectedShopId : 0;
        }

        private async Task LoadShopSelectAsync()
        {
            _isLoadingShops = true;

            try
            {
                var shopList = await _context.Shops
                    .Select(s => new
                    {
                        s.Id,
                        s.Name
                    })
                    .ToListAsync();

                shopList.Insert(0, new
                {
                    Id = 0L,
                    Name = "Tümü"
                });

                cmbShopSelect.DisplayMember = "Name";
                cmbShopSelect.ValueMember = "Id";
                cmbShopSelect.DataSource = shopList;
                cmbShopSelect.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingShops = false;
            }
        }

        private async void cmbShopSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingShops)
                return;

            if (cmbShopSelect.SelectedValue is not long selectedShopId)
                return;

            await LoadProductsAsync(selectedShopId);
        }

        private async Task LoadProductsAsync(long shopId = 0)
        {
            var query = _context.Products
                .Include(p => p.Shop)
                .AsQueryable();

            if (shopId != 0)
            {
                query = query.Where(p => p.ShopId == shopId);
            }

            var products = await query.ToListAsync();

            if (_user.Latitude != null && _user.Longitude != null)
            {
                products.Sort((product1, product2) =>
                {
                    double distance1 = CoordinateHelper.CalculateDistance(
                        _user.Latitude,
                        _user.Longitude,
                        product1.Shop.Latitude,
                        product1.Shop.Longitude);
                    double distance2 = CoordinateHelper.CalculateDistance(
                        _user.Latitude,
                        _user.Longitude,
                        product2.Shop.Latitude,
                        product2.Shop.Longitude);
                    return distance1.CompareTo(distance2);
                });
            }

            var productRows = products
                .Select(p => new ShopProductGridRow
                {
                    Product = p
                })
                .ToList();

            dgvShop.DataSource = productRows;
            DataGridViewHelper.SetColumnHeaders(
                dgvShop,
                (nameof(ShopProductGridRow.Id), "Ürün No"),
                (nameof(ShopProductGridRow.Name), "Ürün Adı"),
                (nameof(ShopProductGridRow.ShopName), "Restoran"),
                (nameof(ShopProductGridRow.Price), "Fiyat"),
                (nameof(ShopProductGridRow.Stock), "Stok"));
        }

        private long? selectedOrderId;
        private bool _isLoadingOrders = false;

        private void dgvOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!OrderHelper.TryGetOrderIdFromGrid(dgvOrder, e.RowIndex, out long orderId))
                return;

            selectedOrderId = orderId;

            if (dgvOrder.Rows[e.RowIndex].DataBoundItem is CustomerOrderGridRow row)
            {
                lblOrderDuration.Text = $"Sipariş Süresi (#{row.Id}): {row.EstimatedDuration}";
            }
        }

        private async void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            if (_isLoadingOrders)
                return;

            _isLoadingOrders = true;
            btnRefreshOrders.Enabled = false;

            try
            {
                await LoadCustomerPageAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                _isLoadingOrders = false;
                btnRefreshOrders.Enabled = true;
            }
        }

        private async void btnCancelledOrder_Click(object sender, EventArgs e)
        {
            if (_isLoadingOrders)
                return;

            btnCancelledOrder.Enabled = false;

            try
            {
                bool cancelled = await OrderHelper.TryCancelOrderAsync(
                    _context,
                    selectedOrderId,
                    o => o.CustomerId == _user.Id,
                    restoreStock: true);

                if (!cancelled)
                    return;

                selectedOrderId = null;

                await LoadCustomerPageAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                btnCancelledOrder.Enabled = true;
            }
        }
    }
}
