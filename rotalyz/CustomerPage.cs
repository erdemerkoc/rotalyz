using Microsoft.EntityFrameworkCore;
using rotalyz.Model.Entity;
using rotalyz.Model.Enum;
using Rotalyz.Data;
using Rotalyz.Entities;
using System.Globalization;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace rotalyz
{
    public partial class CustomerPage : Form
    {
        private readonly AppDbContext _context;
        private readonly User _user;
        private Product? selectedProduct;
        //sepetteki ürünleri ve adetlerini tutmak için oluşturulmuş bir CartItem sınıfıdır.
        private class CartItem
        {
            public Product Product { get; set; } = null!;
            public int Quantity { get; set; }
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
            await LoadCustomerPageAsync();
            await LoadShopSelectAsync();
            await LoadProductsAsync(0);

        }
        private async Task LoadCustomerPageAsync()
        {
            double? userLatitude = _user.Latitude;
            double? userLongitude = _user.Longitude;


            List<Product> products = await _context.Products.Include(p => p.Shop).ToListAsync();
            //Sort products based on distance to the user
            products.Sort((product1, product2) =>
            {
                double distance1 = CalculateDistance(userLatitude, userLongitude, product1.Shop.Latitude, product1.Shop.Longitude);
                double distance2 = CalculateDistance(userLatitude, userLongitude, product2.Shop.Latitude, product2.Shop.Longitude);
                return distance1.CompareTo(distance2);
            });
            dgvShop.DataSource = products;
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CustomerId == _user.Id)
                .Select(o => new
                {
                    o.Id,
                    ShopName = o.Shop.Name,
                    o.TotalPrice,
                    o.Status,
                    o.CreatedDate,
                    o.DeliveryDate
                })
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            dgvOrder.DataSource = orders;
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

            await LoadProductsAsync(0);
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
                        CreatedDate = DateTimeOffset.Now,
                        UpdatedDate = DateTimeOffset.Now,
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

                // Güncel ürün ve stok listesini getir.
                await LoadCustomerPageAsync();

                MessageBox.Show(
                    $"{shopGroups.Count} adet sipariş başarıyla oluşturuldu.");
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

            selectedProduct = dgvShop.Rows[e.RowIndex].DataBoundItem as Product;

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

        private async Task LoadShopSelectAsync()
        {
            var shops = await _context.Shops
                .Select(s => new
                {
                    s.Id,
                    s.Name
                })
                .ToListAsync();

            var shopList = shops
                .Select(s => new
                {
                    s.Id,
                    s.Name
                })
                .ToList();

            shopList.Insert(0, new
            {
                Id = 0L,
                Name = "Tümü"
            });

            cmbShopSelect.DataSource = shopList;
            cmbShopSelect.DisplayMember = "Name";
            cmbShopSelect.ValueMember = "Id";
            cmbShopSelect.SelectedIndex = 0;
        }
        private async void cmbShopSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbShopSelect.SelectedValue == null)
                return;

            if (cmbShopSelect.SelectedValue is not long selectedShopId)
                return;

            await LoadProductsAsync(selectedShopId);
        }
        private async Task LoadProductsAsync(long shopId)
        {
            var query = _context.Products
                .Include(p => p.Shop)
                .AsQueryable();

            if (shopId != 0)
            {
                query = query.Where(p => p.ShopId == shopId);
            }

            var products = await query.ToListAsync();

            dgvShop.DataSource = products;
        }
        private long? selectedOrderId;
        private bool _isLoadingOrders = false;
        

        private void dgvOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedOrderId = Convert.ToInt64(
                dgvOrder.Rows[e.RowIndex].Cells["Id"].Value);
        }
        private async void btnCancelledOrder_Click(object sender, EventArgs e)
        {
            if (_isLoadingOrders)
                return;

            btnCancelledOrder.Enabled = false;
            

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
                        o.CustomerId == _user.Id);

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
                //iptal edildiğinde stoku geri getir.
                var orderItems = await _context.OrderItems
                    .Where(oi => oi.OrderId == order.Id)
                    .ToListAsync();

                foreach (var item in orderItems)
                {
                    var product = await _context.Products
                        .FirstOrDefaultAsync(p => p.Id == item.ProductId);

                    if (product != null)
                    {
                        product.Stock += item.Quantity;
                    }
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

                await _context.SaveChangesAsync();

                MessageBox.Show("Sipariş başarıyla iptal edildi.");

                selectedOrderId = null;

                
                await LoadProductsAsync(0);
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
