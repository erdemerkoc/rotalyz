
using Microsoft.EntityFrameworkCore;
using Rotalyz.Data;
using Rotalyz.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rotalyz
{
    public partial class ShopOwnerPage : Form
    {
        private readonly AppDbContext _context;
        private readonly long _userId;

        private Shop? _selectedShop;
        private bool _loadingShops;

        public ShopOwnerPage(AppDbContext context, long userId)
        {
            InitializeComponent();

            _context = context;
            _userId = userId;

            this.Load += ShopOwnerPage_Load!;
        }

        // FORM AÇILDIĞINDA DÜKKANLARI YÜKLE
        private async void ShopOwnerPage_Load(object sender, EventArgs e)
        {
            await LoadShopsAsync();
        }

        // DÜKKANLARI LİSTELE
        private async Task LoadShopsAsync()
        {
            _loadingShops = true;

            try
            {
                var shops = await _context.Shops
                    .Where(s => s.OwnerId == _userId)
                    .ToListAsync();

                cmbShopSelect.DataSource = null;
                cmbShopSelect.DisplayMember = "Name";
                cmbShopSelect.ValueMember = "Id";
                cmbShopSelect.DataSource = shops;

                _selectedShop = cmbShopSelect.SelectedItem as Shop;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dükkanlar yüklenemedi:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _loadingShops = false;
            }

            // Liste yüklendikten sonra seçili dükkanın ürünlerini yükle.
            await LoadProductsAsync();
        }

        // DÜKKAN OLUŞTUR
        private async void btnShopCreate_Click(object sender, EventArgs e)
        {
            btnShopCreate.Enabled = false;

            try
            {
                string shopName = txtBoxShopName.Text.Trim();
                string coordinateText = txtBoxCoordinate.Text.Trim();

                if (string.IsNullOrWhiteSpace(shopName))
                {
                    MessageBox.Show("Lütfen dükkan adını girin.");
                    return;
                }

                string[] coordinates = coordinateText.Split(',');

                if (coordinates.Length != 2 ||
                    !double.TryParse(
                        coordinates[0].Trim(),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double latitude) ||
                    !double.TryParse(
                        coordinates[1].Trim(),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out double longitude))
                {
                    MessageBox.Show(
                        "Koordinat formatı hatalı!\n\n" +
                        "Doğru format: Enlem,Boylam\n" +
                        "Örnek: 40.8380,31.1620",
                        "Koordinat Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (latitude < -90 || latitude > 90 ||
                    longitude < -180 || longitude > 180)
                {
                    MessageBox.Show(
                        "Enlem -90 ile 90, boylam -180 ile 180 arasında olmalıdır.",
                        "Koordinat Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var shop = new Shop
                {
                    Name = shopName,
                    OwnerId = _userId,
                    Latitude = latitude,
                    Longitude = longitude
                };

                await _context.Shops.AddAsync(shop);
                await _context.SaveChangesAsync();

                MessageBox.Show(
                    "Dükkan başarıyla oluşturuldu.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtBoxShopName.Clear();
                txtBoxCoordinate.Clear();

                await LoadShopsAsync();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(
                    $"Dükkan kaydedilemedi.\n{ex.GetBaseException().Message}",
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dükkan oluşturulamadı:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnShopCreate.Enabled = true;
            }
        }

        // COMBOBOX'TA DÜKKAN SEÇİLİNCE
        private async void cmbShopSelect_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (_loadingShops)
                return;

            _selectedShop = cmbShopSelect.SelectedItem as Shop;

            await LoadProductsAsync();
        }

        // SEÇİLİ DÜKKANIN ÜRÜNLERİNİ YÜKLE
        private async Task LoadProductsAsync()
        {
            if (_selectedShop == null)
            {
                dgvProductList.DataSource = null;
                return;
            }

            try
            {
                long shopId = _selectedShop.Id;

                List<Product> products = await _context.Products
                    .Where(p => p.ShopId == shopId)
                    .ToListAsync();

                dgvProductList.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ürünler yüklenemedi:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ÜRÜN EKLE
        private async void btnProductadd_Click(object sender, EventArgs e)
        {
            if (_selectedShop == null)
            {
                MessageBox.Show("Lütfen bir dükkan seçin.");
                return;
            }

            string productName = txtBoxProductName.Text.Trim();

            if (string.IsNullOrWhiteSpace(productName))
            {
                MessageBox.Show("Lütfen ürün adını girin.");
                return;
            }

            if (!decimal.TryParse(
                    txtBoxProductPrice.Text,
                    out decimal productPrice) ||
                productPrice < 0)
            {
                MessageBox.Show("Lütfen geçerli bir ürün fiyatı girin.");
                return;
            }

            if (!int.TryParse(
                    txtBoxProductStock.Text,
                    out int productStock) ||
                productStock < 0)
            {
                MessageBox.Show("Lütfen geçerli bir ürün stoğu girin.");
                return;
            }

            btnProductadd.Enabled = false;

            try
            {
                var product = new Product
                {
                    Name = productName,
                    Price = productPrice,
                    Stock = productStock,
                    ShopId = _selectedShop.Id
                };

                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();

                MessageBox.Show(
                    "Ürün başarıyla eklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtBoxProductName.Clear();
                txtBoxProductPrice.Clear();
                txtBoxProductStock.Clear();

                await LoadProductsAsync();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(
                    $"Ürün kaydedilemedi:\n{ex.GetBaseException().Message}",
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ürün eklenemedi:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnProductadd.Enabled = true;
            }
        }

        private void txtBoxAdress_TextChanged(object sender, EventArgs e)
        {
            // Adres alanı için gerekirse buraya kod ekleyebilirsin.
        }

        private async void btnProductUpdate_Click(object sender, EventArgs e)
        {
            Product product = selectedProduct;
            await _context.SaveChangesAsync();
        }

        Product selectedProduct = null!;
        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProductList.Rows[e.RowIndex].DataBoundItem is Product product)
            {
                selectedProduct = product;
            }
        }

        private async void btnProductDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Lütfen silinecek ürünün ismine çift tıklayın.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"{selectedProduct.Name} ürününü silmek istediğinize emin misiniz?",
                "Ürün Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                _context.Products.Remove(selectedProduct);

                await _context.SaveChangesAsync();

                MessageBox.Show("Ürün başarıyla silindi.");

                selectedProduct = null!;

                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ürün silinemedi:\n{ex.Message}");
            }
        }
    }
}
