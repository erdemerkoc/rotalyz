
using Microsoft.EntityFrameworkCore;
using rotalyz.Helpers;
using Rotalyz.Data;
using Rotalyz.Entities;
using System;
using System.Collections.Generic;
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
                ShowErrorMessage($"Dükkanlar yüklenemedi:\n{ex.Message}");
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
            string shopName = txtBoxShopName.Text.Trim();
            string coordinateText = txtBoxCoordinate.Text.Trim();

            if (string.IsNullOrWhiteSpace(shopName))
            {
                MessageBox.Show("Lütfen dükkan adını girin.");
                return;
            }

            if (!CoordinateHelper.TryParseOrShowWarning(coordinateText, out double latitude, out double longitude))
                return;

            await ExecuteSaveOperationAsync(
                btnShopCreate,
                async () =>
                {
                    var shop = new Shop
                    {
                        Name = shopName,
                        OwnerId = _userId,
                        Latitude = latitude,
                        Longitude = longitude
                    };

                    await _context.Shops.AddAsync(shop);
                    await _context.SaveChangesAsync();

                    ShowSuccessMessage("Dükkan başarıyla oluşturuldu.");

                    txtBoxShopName.Clear();
                    txtBoxCoordinate.Clear();

                    await LoadShopsAsync();
                },
                "Dükkan kaydedilemedi.",
                "Dükkan oluşturulamadı");
        }

        // COMBOBOX'TA DÜKKAN SEÇİLİNCE
        private async void cmbShopSelect_SelectedIndexChanged(object sender, EventArgs e)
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
                DataGridViewHelper.SetColumnHeaders(
                    dgvProductList,
                    (nameof(Product.Id), "Ürün No"),
                    (nameof(Product.Name), "Ürün Adı"),
                    (nameof(Product.Price), "Fiyat"),
                    (nameof(Product.Stock), "Stok"),
                    (nameof(Product.ShopId), "Dükkan No"),
                    (nameof(Product.Shop), "Dükkan"),
                    (nameof(Product.CreatedDate), "Oluşturulma Tarihi"),
                    (nameof(Product.UpdatedDate), "Güncellenme Tarihi"));
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ürünler yüklenemedi:\n{ex.Message}");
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

            await ExecuteSaveOperationAsync(
                btnProductadd,
                async () =>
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

                    ShowSuccessMessage("Ürün başarıyla eklendi.");

                    txtBoxProductName.Clear();
                    txtBoxProductPrice.Clear();
                    txtBoxProductStock.Clear();

                    await LoadProductsAsync();
                },
                "Ürün kaydedilemedi:",
                "Ürün eklenemedi");
        }

        private async Task ExecuteSaveOperationAsync(
            Button actionButton,
            Func<Task> operationAsync,
            string dbErrorMessage,
            string generalErrorMessage)
        {
            actionButton.Enabled = false;

            try
            {
                await operationAsync();
            }
            catch (DbUpdateException ex)
            {
                ShowErrorMessage(
                    $"{dbErrorMessage}\n{ex.GetBaseException().Message}",
                    "Veritabanı Hatası");
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"{generalErrorMessage}:\n{ex.Message}");
            }
            finally
            {
                actionButton.Enabled = true;
            }
        }

        private static void ShowSuccessMessage(string message)
        {
            MessageBox.Show(
                message,
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void ShowErrorMessage(string message, string title = "Hata")
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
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
                ShowErrorMessage($"Ürün silinemedi:\n{ex.Message}");
            }
        }
    }
}
