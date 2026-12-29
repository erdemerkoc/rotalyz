<div align="center">

<img src="./RotalyzImage.jpeg" alt="Rotalyz Logo" width="140" />

# Rotalyz

**C# / .NET 10 Windows Forms Tabanlı Sipariş, Mağaza/Stok Yönetimi ve Kurye Rota Uygulaması**

[![.NET 10](https://img.shields.io/badge/.NET-10.0--windows-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Masaüstü-Windows%20Forms-0078D4?style=flat-square&logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![EF Core 10](https://img.shields.io/badge/EF%20Core-10.0.14-68217A?style=flat-square&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server & MySQL](https://img.shields.io/badge/Veritabanı-SQL%20Server%20%7C%20MySQL-FF6B00?style=flat-square)](#veritabanı-ve-yapılandırma-katmanı-data)
[![Google Routes API v2](https://img.shields.io/badge/Servis-Google%20Routes%20API%20v2-34A853?style=flat-square&logo=googlemaps&logoColor=white)](#servis-ve-yardımcı-sınıflar-service--helper)
[![Release](https://img.shields.io/github/v/release/erdemerkoc/rotalyz?style=flat-square&label=Release&color=0F2942)](https://github.com/erdemerkoc/rotalyz/releases)

</div>

---

## 📌 Proje Özeti

**Rotalyz**, `.NET 10` (`net10.0-windows`) ve **Windows Forms (WinForms)** kullanılarak geliştirilmiş çok rollü (**Müşteri**, **Dükkan Sahibi**, **Kurye**) bir masaüstü sipariş ve teslimat yönetim uygulamasıdır.

- Uygulama açılışında **`FrmConnectionSelect`** formu ile **Yerel SQL Server (`RotalyzDB`)** veya **Uzak MySQL (`rotalyz`)** veritabanı seçilebilir.
- Kullanıcılar **`FrmRegister`** ekranından `Enlem,Boylam` koordinatlarıyla kayıt olur ve giriş yaptıklarında rollerine (`UserRole`) göre ilgili WinForms ekranına yönlendirilir.
- Mesafe sıralamaları **`CoordinateHelper`** içindeki **Haversine** formülüyle, kuryeye atanmış siparişlerin tahmini teslimat süresi ise **`GoogleRoutesService`** (Google Routes API v2) ve **`OrderHelper`** önbellek/yedekleme katmanıyla hesaplanır.

---

## 🖥️ Windows Forms Uygulama Ekranları

Aşağıdaki ekran görüntüleri doğrudan projedeki WinForms formlarından (`FrmConnectionSelect`, `FrmRegister`, `CustomerPage`, `ShopOwnerPage`, `CourierPage`) alınmıştır.

### 1. Veritabanı Bağlantı Seçimi (`FrmConnectionSelect`) ve Kayıt / Giriş (`FrmRegister`)

<table>
  <tr>
    <td width="42%" align="center">
      <img src="./docs/assets/winforms-connection.png" alt="Rotalyz Bağlantı Seçimi Formu" />
      <br />
      <sub><b>FrmConnectionSelect:</b> Local SQL Server (<code>MigrateAsync</code>) veya Remote MySQL (<code>EnsureCreatedAsync</code>) seçimi</sub>
    </td>
    <td width="58%" align="center">
      <img src="./docs/assets/winforms-register.png" alt="Rotalyz Kayıt ve Giriş Formu" />
      <br />
      <sub><b>FrmRegister:</b> SHA-256 parola hashleme, koordinat doğrulama ve <code>UserRole</code> bazlı form yönlendirme</sub>
    </td>
  </tr>
</table>

---

### 2. Müşteri Sipariş Ekranı (`CustomerPage`)

<div align="center">
  <img src="./docs/assets/winforms-customer.png" alt="Rotalyz Müşteri Sipariş Ekranı" width="100%" />
</div>

- **Restoran Seç & Ürün Listeleme (`LoadShopSelectAsync`, `LoadProductsAsync`):** `cmbShopSelect` içerisine `"Tümü"` (`Id = 0`) ve kayıtlı dükkanlar yüklenir. Ürünler `Include(p => p.Shop)` ile çekilip müşterinin koordinatına göre `CoordinateHelper.CalculateDistance` ile **en yakın dükkandan en uzağa** sıralanır.
- **Sepet ve Transaction Sipariş (`btnCompleteTheOrder_Click`):** Bellek içi `List<CartItem>` sepetindeki ürünler `listViewOrder` üzerinde listelenir. Sipariş tamamlandığında `BeginTransactionAsync()` başlatılır, ürünler `_cart.GroupBy(x => x.Product.ShopId)` ile **dükkanlara göre gruplanır**, her dükkan için ayrı `Order` (`OrderStatus.Pending`) ve `OrderItem` oluşturulur, güncel stok kontrol edilip düşülür ve `CommitAsync()` çağrılır (hata durumunda `RollbackAsync()`).
- **Canlı Sipariş Süresi & İptal (`LoadCustomerOrdersAsync`, `btnCancelledOrder_Click`):** Atanmış (`Assigned`) siparişlerde `OrderHelper.GetOrderDurationDisplayAsync` ile hesaplanan tahmini süre (`~12 dk (5.40 km)`) hem tabloda hem alt etikette gösterilir. Müşteri siparişi iptal ettiğinde `restoreStock: true` ile ürün stokları veritabanına geri eklenir.

---

### 3. Dükkan Sahibi Ekranı (`ShopOwnerPage`)

<div align="center">
  <img src="./docs/assets/winforms-shopowner.png" alt="Rotalyz Dükkan Sahibi Ekranı" width="100%" />
</div>

- **Dükkan Seçimi ve Oluşturma (`LoadShopsAsync`, `btnShopCreate_Click`):** Yalnızca giriş yapan kullanıcıya ait (`s.OwnerId == _userId`) dükkanlar listelenir. `CoordinateHelper.TryParseOrShowWarning` ile doğrulanan `Enlem,Boylam` koordinatıyla yeni `Shop` kaydı oluşturulur.
- **Ürün ve Stok CRUD (`LoadProductsAsync`, `btnProductadd_Click`, `btnProductUpdate_Click`, `btnProductDelete_Click`):** Seçili dükkana negatif olmayan fiyat (`decimal`) ve stok (`int`) kontrolüyle ürün eklenir; `dgvProductList` doğrudan EF Core tarafından izlenen `Product` nesnelerine bağlı olduğu için tablo üzerindeki düzenlemeler **Güncelle** butonuyla kaydedilir veya **Sil** butonuyla onay alınarak silinir.

---

### 4. Kurye Operasyon Ekranı (`CourierPage`)

<div align="center">
  <img src="./docs/assets/winforms-courier.png" alt="Rotalyz Kurye Ekranı" width="100%" />
</div>

- **3 Ayrı Sipariş Tablosu:**
  - **Verilen Siparişler (`dgvOrders`):** `Status == Pending && CourierId == null` olan siparişleri kuryenin anlık koordinatına olan kuş uçuşu mesafeye göre yakından uzağa sıralar.
  - **Alınan Siparişler (`dgvAssignedOrder`):** Kuryenin üstlendiği (`Status == Assigned && CourierId == _user.Id`) aktif siparişleri listeler.
  - **Teslim Edilen Siparişler (`dgvDeliveredOrder`):** Kuryenin tamamladığı (`Status == Delivered`) geçmiş teslimatları ve `Teslim Tarihi` bilgisini gösterir.
- **Google Maps 3 Noktalı Rota (`OpenGoogleMapsRouteAsync`):** `dgvOrders` veya `dgvAssignedOrder` tablosunda bir sipariş satırına tıklandığında onay penceresi açılır ve varsayılan tarayıcıda `https://www.google.com/maps/dir/{kurye}/{restoran}/{musteri}` yol tarifi başlatılır.
- **Konum ve Durum Güncelleme:** **Kaydet** ile kurye koordinatı güncellenip liste yeniden sıralanır; `ExecuteOrderActionAsync` ortak kilidi (`_isLoadingOrders`, `_isAcceptingOrder`) ile **Siparişi Kabul Et** (`Assigned`), **Siparişi Teslim Edildi** (`Delivered`, `DeliveryDate = DateTimeOffset.UtcNow`) ve **Siparişi İptal Et** (`Cancelled`, `clearCourier: true`) işlemleri güvenli şekilde yürütülür.

---

## ⚙️ Kod Mimarisi: Katmanlar ve Sınıflar

### Servis ve Yardımcı Sınıflar (`Service` & `Helper`)

| Dosya | Sınıf & Metotlar | Kod İçindeki Görevi |
| :--- | :--- | :--- |
| **`Service/GoogleRoutesService.cs`** | `GoogleRoutesService`<br>`MesafeHesaplaAsync(...)`<br>`CreateWaypoint(...)` | Paylaşımlı `static readonly HttpClient` (`Timeout = 10s`) ile `https://routes.googleapis.com/directions/v2:computeRoutes` uç noktasına `DRIVE` modunda (`tr-TR`, `METRIC`) `POST` isteği atar. API anahtarını `DbConnection.GetGoogleRoutesApiKey()` ile yapılandırmadan okur, `X-Goog-Api-Key` ve `X-Goog-FieldMask: routes.distanceMeters,routes.duration` başlıklarını gönderir ve `(double MesafeKm, string Sure)` döndürür. |
| **`Helper/OrderHelper.cs`** | `OrderHelper`<br>`CalculateEstimatedDurationAsync`<br>`GetOrderDurationDisplayAsync`<br>`TryCancelOrderAsync` | `Kurye → Dükkan` ve `Dükkan → Müşteri` bacaklarını `GoogleRoutesService` üzerinden `Task.WhenAll` ile paralel sorgular. Tekrarlayan koordinat hesaplamalarını `_durationCache` ve `_legCache` (`Dictionary` + `SemaphoreSlim`) içinde önbelleğe alır. API anahtarı yoksa veya HTTP hatası oluşursa `CoordinateHelper.CalculateDistance` ve `AverageCourierSpeedKmh = 30.0` ile otomatik Haversine yedek süre hesabına geçer. Ayrıca müşteri ve kurye ekranları için ortak sipariş iptal ve stok iade (`RestoreOrderStockAsync`) akışını barındırır. |
| **`Helper/CoordinateHelper.cs`** | `CoordinateHelper`<br>`TryParseCoordinates`<br>`TryParseOrShowWarning`<br>`CalculateDistance`<br>`FormatCoordinate` | `Enlem,Boylam` metinlerini `CultureInfo.InvariantCulture` ile ayrıştırır (`-90..90`, `-180..180`), Dünya yarıçapı `6.371.000 m` üzerinden Haversine mesafesini (metre) hesaplar ve URL için koordinat formatlar. |
| **`Helper/DataGridViewHelper.cs`** | `DataGridViewHelper`<br>`SetColumnHeaders(...)` | Tüm formlardaki `DataGridView` sütun başlıklarını Türkçe etiketlerle eşleştirir. |
| **`Helper/PasswordHelper.cs`** | `PasswordHelper`<br>`HashPassword`<br>`VerifyPassword` | `SHA256.HashData` ve `Convert.ToHexString` ile kullanıcı parolalarını özetler ve girişte doğrular. |

---

### Veritabanı ve Yapılandırma Katmanı (`Data`)

- **`Data/DbConnection.cs`:**
  - `DatabaseConnectionMode.Local` seçildiğinde `UseSqlServer`, `DatabaseConnectionMode.Remote` seçildiğinde `UseMySQL` ile `DbContextOptionsBuilder` yapılandırır.
  - `BuildConfiguration()` sırasıyla derlemeye gömülü (`EmbeddedResource`) `appsettings.json` → gömülü `appsettings.Local.json` → çalışma/proje dizinindeki `appsettings.json` → `appsettings.Local.json` → `.NET UserSecrets` kaynaklarını yükler.
  - `GetGoogleRoutesApiKey()` metodu `GoogleRoutes:ApiKey` ayarını (veya `GOOGLE_ROUTES_API_KEY` ortam değişkenini) okur; şablon yer tutucu (`YOUR_GOOGLE_ROUTES_API_KEY`) kalmışsa boş döndürerek yedek hesaplamaya geçişi sağlar.
- **`Data/AppDbContext.cs`:**
  - 5 `DbSet` barındırır: `Users`, `Shops`, `Products`, `Orders`, `OrderItems`.
  - `OnModelCreating` içinde `User.Email` için `IsUnique()` tekil indeks, `Product.Price` için `HasPrecision(18, 2)`, `Order -> OrderItems` için `DeleteBehavior.Cascade` ve diğer tüm ilişkiler için `DeleteBehavior.Restrict` kurallarını tanımlar. SQL Server dışındaki sağlayıcılarda (`!Database.IsSqlServer()`, yani MySQL modunda) `User.Email` için `HasMaxLength(255)` ve `TotalPrice`/`UnitPrice` için `HasPrecision(18, 2)` uygular.
  - `SaveChanges` ve `SaveChangesAsync` ezilerek (`SetDates()`) yeni kayıtlara otomatik `CreatedDate` ve `UpdatedDate` (`DateTimeOffset.UtcNow`), güncellenen kayıtlara `UpdatedDate` atanır.
- **`Data/AppDbContextFactory.cs`:** `dotnet ef` / Package Manager Console tasarım zamanı migration işlemleri için `IDesignTimeDbContextFactory<AppDbContext>` uygular.

```mermaid
erDiagram
    Users ||--o{ Shops : "OwnerId (Restrict)"
    Users ||--o{ Orders : "CustomerId (Restrict)"
    Users ||--o{ Orders : "CourierId (Restrict)"
    Shops ||--o{ Products : "ShopId (Restrict)"
    Shops ||--o{ Orders : "ShopId (Restrict)"
    Orders ||--|{ OrderItems : "OrderId (Cascade)"
    Products ||--o{ OrderItems : "ProductId (Restrict)"

    Users {
        long Id PK
        string Name
        string Surname
        string Email UK
        string PasswordHash
        UserRole Role
        double Latitude
        double Longitude
        DateTimeOffset CreatedDate
        DateTimeOffset UpdatedDate
    }

    Shops {
        long Id PK
        string Name
        long OwnerId FK
        double Latitude
        double Longitude
        DateTimeOffset CreatedDate
        DateTimeOffset UpdatedDate
    }

    Products {
        long Id PK
        string Name
        decimal Price
        int Stock
        long ShopId FK
        DateTimeOffset CreatedDate
        DateTimeOffset UpdatedDate
    }

    Orders {
        long Id PK
        long CustomerId FK
        long CourierId FK
        long ShopId FK
        OrderStatus Status
        double DeliveryLatitude
        double DeliveryLongitude
        decimal TotalPrice
        DateTimeOffset DeliveryDate
        DateTimeOffset CreatedDate
        DateTimeOffset UpdatedDate
    }

    OrderItems {
        long Id PK
        long OrderId FK
        long ProductId FK
        int Quantity
        decimal UnitPrice
        DateTimeOffset CreatedDate
        DateTimeOffset UpdatedDate
    }
```

---

## 🚀 Kurulum ve Çalıştırma

### 1. Hazır Çalıştırılabilir Sürüm (Release `.exe`)
Projeyi derlemeden doğrudan çalıştırmak için [**GitHub Releases**](https://github.com/erdemerkoc/rotalyz/releases) sayfasından son sürüm `.exe` dosyasını indirebilirsiniz.

### 2. Kaynak Koddan Derleme

#### Gereksinimler
- Windows 10 / Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`net10.0-windows`) ve Visual Studio 2022 / 2026 (* masaüstü .NET geliştirme iş yükü*)
- **Local Mod için:** SQL Server / SQL Server Express (`localhost`, `RotalyzDB`)
- **Remote Mod için:** MySQL sunucusu (`rotalyz` şeması)

#### Adımlar
```powershell
git clone https://github.com/erdemerkoc/rotalyz.git
cd rotalyz
```

`rotalyz/appsettings.json` dosyası şablondur. Canlı uzak MySQL ve Google Routes API bilgilerinizi `.gitignore` ile korunan **`rotalyz/appsettings.Local.json`** dosyası oluşturarak tanımlayın:

```json
{
  "ConnectionStrings": {
    "LocalSqlServer": "Data Source=localhost;Initial Catalog=RotalyzDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0",
    "RemoteMySql": "Server=YOUR_MYSQL_HOST;Port=3306;Database=rotalyz;Uid=YOUR_MYSQL_USER;Pwd=YOUR_MYSQL_PASSWORD;SslMode=Preferred;CharSet=utf8mb4;"
  },
  "GoogleRoutes": {
    "ApiKey": "YOUR_GOOGLE_ROUTES_API_KEY"
  }
}
```

Ardından uygulamayı derleyip çalıştırın:

```powershell
dotnet restore
dotnet run --project rotalyz/rotalyz.csproj
```

---

## 📂 Proje Dizin Yapısı

```text
rotalyz/
├── docs/
│   ├── assets/                        # WinForms uygulama ekran görüntüleri (PNG)
│   └── index.html                     # Teknik kod inceleme ve mimari dokümantasyonu
├── rotalyz/
│   ├── Data/
│   │   ├── AppDbContext.cs            # EF Core DbContext, ilişkiler ve SetDates()
│   │   ├── AppDbContextFactory.cs     # Design-time DbContext fabrikası
│   │   └── DbConnection.cs            # Local SQL Server / Remote MySQL & ayar okuyucu
│   ├── Helper/
│   │   ├── CoordinateHelper.cs        # Koordinat doğrulama ve Haversine mesafe hesabı
│   │   ├── DataGridViewHelper.cs      # DataGridView Türkçe sütun başlığı yardımcısı
│   │   ├── OrderHelper.cs             # Tahmini süre (ETA), önbellek ve sipariş iptali
│   │   └── PasswordHelper.cs          # SHA-256 parola hashleme ve doğrulama
│   ├── Migrations/                    # EF Core SQL Server migration dosyaları (13 adım)
│   ├── Model/
│   │   ├── Entity/                    # User, Shop, Product, Order, OrderItem
│   │   └── Enum/                      # UserRole ve OrderStatus (+ ToFriendlyString)
│   ├── Service/
│   │   └── GoogleRoutesService.cs     # Google Routes API v2 istemcisi
│   ├── FrmConnectionSelect.cs         # Veritabanı bağlantı ortamı seçim formu
│   ├── FrmRegister.cs                 # Kayıt ol ve giriş yap formu
│   ├── CustomerPage.cs                # Müşteri sipariş, sepet ve süre takip formu
│   ├── ShopOwnerPage.cs               # Dükkan sahibi mağaza ve ürün/stok yönetim formu
│   ├── CourierPage.cs                 # Kurye sipariş kabul, rota ve teslimat formu
│   ├── Program.cs                     # Uygulama başlangıç noktası
│   ├── appsettings.json               # Şablon bağlantı ve API ayarları
│   └── rotalyz.csproj                 # .NET 10 Windows Forms proje dosyası
├── RotalyzImage.jpeg                  # Uygulama logosu
├── RotalyzIcon.ico                    # Uygulama pencere ikonu
├── rotalyz.slnx                       # Visual Studio çözüm dosyası
└── README.md
```
