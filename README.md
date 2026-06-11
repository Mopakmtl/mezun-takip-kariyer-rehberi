# 🎓 Mezun Takip ve Kariyer Rehberi

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core%20MVC-9.0-512BD4?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0.15-512BD4?logo=entity-framework)
![MySQL](https://img.shields.io/badge/MySQL-9.0.15-4479A1?logo=mysql)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap)
![jQuery](https://img.shields.io/badge/jQuery-3.7-0769AD?logo=jquery)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 📋 Proje Adı ve Açıklaması

**Mezun Takip ve Kariyer Rehberi**, üniversite mezunlarının birbirleriyle bağlantıda kalmasını, kariyer profillerini oluşturmasını ve iş ilanlarını paylaşmasını sağlayan bir web platformudur. Mezunlar; mezuniyet yılı, bölüm, şu anki şirket ve unvan gibi bilgileri içeren profiller oluşturabilir, ayrıca iş ilanları yayınlayabilir ve diğer mezunların ilanlarını görüntüleyebilir.

**Hedef Kitle:** Üniversite mezunları, öğrenciler, kariyer merkezleri ve işverenler.

---

## ✨ Özellikler

- **Kullanıcı Yönetimi**: Kayıt olma, giriş yapma, oturum yönetimi (Session)
- **Mezun Profili Oluşturma**: Bölüm, mezuniyet yılı, şirket, unvan, LinkedIn bilgileri
- **İş İlanı Yönetimi**: İlan ekleme, düzenleme, silme
- **İlan Kategorileri**: Kategorilere göre iş ilanı listeleme
- **Filtreleme ve Arama**: Bölüm, şirket ve kategoriye göre filtreleme
- **Ana Sayfa**: Tüm iş ilanlarını tarih sırasıyla görüntüleme
- **Oturum Bazlı Yetkilendirme**: Kullanıcılar yalnızca kendi ilanlarını düzenleyip silebilir

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Sürüm | Amaç |
|-----------|-------|------|
| ASP.NET Core MVC | 9.0 | Web uygulama framework'ü |
| C# | 12.0 | Backend programlama dili |
| .NET | 9.0 | Geliştirme platformu |
| Entity Framework Core | 9.0.15 | ORM (Nesne-İlişkisel Eşleme) |
| MySQL | 8.0+ | Veritabanı yönetim sistemi |
| MySql.EntityFrameworkCore | 9.0.15 | MySQL - EF Core sağlayıcısı |
| Bootstrap | 5.3 | Frontend UI framework'ü |
| jQuery | 3.7 | JavaScript kütüphanesi |
| HTML5 / CSS3 | - | İşaretleme ve stil dili |

---

## 🗄️ Veritabanı Şeması (ERD)

### Tablolar ve Sütunlar

| Tablo | Sütun | Tip | Açıklama |
|-------|-------|-----|----------|
| **Kullanicilar** | Id | int (PK) | Kullanıcı ID |
| | AdSoyad | string | Ad soyad |
| | Email | string | E-posta adresi |
| | Sifre | string | Şifre |
| | Rol | string | Kullanıcı rolü (Admin/User) |
| | Telefon | string? | Telefon numarası |
| | KayitTarihi | DateTime | Kayıt tarihi |
| **MezunProfiller** | Id | int (PK) | Profil ID |
| | KullaniciId | int (FK, Unique) | Kullanıcı ID |
| | MezuniyetYili | int | Mezuniyet yılı |
| | Bolum | string | Bölüm adı |
| | SuAnkiSirket | string? | Şu anki şirket |
| | Unvan | string? | Unvan |
| | LinkedInLink | string? | LinkedIn profili |
| **IlanKategoriler** | Id | int (PK) | Kategori ID |
| | Ad | string | Kategori adı |
| **IsIlanlari** | Id | int (PK) | İlan ID |
| | Baslik | string | İlan başlığı |
| | Sirket | string | Şirket adı |
| | Aciklama | string | İlan açıklaması |
| | YayinTarihi | DateTime | Yayın tarihi |
| | KategoriId | int (FK) | Kategori ID |
| | KullaniciId | int (FK) | Kullanıcı ID |

### İlişkiler

| İlişki | Kaynak | Hedef | Tip |
|--------|--------|-------|-----|
| Bire-Bir | MezunProfiller (KullaniciId) | Kullanicilar (Id) | Her mezun profili bir kullanıcıya aittir |
| Bire-Çok | IsIlanlari (KategoriId) | IlanKategoriler (Id) | Her kategori birden çok ilana sahiptir |
| Bire-Çok | IsIlanlari (KullaniciId) | Kullanicilar (Id) | Her kullanıcı birden çok ilan yayınlayabilir |

---

## 🚀 Kurulum Adımları

### 1. Projeyi Clone'la

```bash
git clone https://github.com/Mopakmtl/mezun-takip-kariyer-rehberi.git
cd mezun-takip-kariyer-rehberi
```

### 2. MySQL'de Veritabanı Oluştur

MySQL'de aşağıdaki komutu çalıştırın:

```sql
CREATE DATABASE MezunTakipDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

### 3. Connection String'i Güncelle

`appsettings.json` dosyasındaki bağlantı dizesini kendi MySQL bilgilerinize göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MezunTakipDb;User=root;Password=SIFRENIZ;"
  }
}
```

### 4. Migration İşlemleri

Paket Yöneticisi Konsolu'nu açın ve aşağıdaki komutları çalıştırın:

```bash
Add-Migration InitialCreate
Update-Database
```

Veya .NET CLI kullanarak:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Projeyi Çalıştır

```bash
dotnet run
```

Tarayıcınızda `https://localhost:5001` adresine giderek uygulamayı kullanmaya başlayabilirsiniz.

---

## 📁 Proje Yapısı

```
MezunTakip/
├── Controllers/
│   ├── HomeController.cs         # Ana sayfa ve filtreleme işlemleri
│   ├── IsIlaniController.cs      # İş ilanı CRUD işlemleri
│   ├── KullaniciController.cs    # Kullanıcı kayıt/giriş/çıkış işlemleri
│   └── MezunProfilController.cs  # Mezun profili CRUD işlemleri
├── Data/
│   └── AppDbContext.cs           # EF Core veritabanı bağlam sınıfı
├── Models/
│   ├── ErrorViewModel.cs         # Hata görüntüleme modeli
│   ├── IlanKategori.cs           # İlan kategorisi modeli
│   ├── IsIlani.cs                # İş ilanı modeli
│   ├── Kullanici.cs              # Kullanıcı modeli
│   └── MezunProfil.cs            # Mezun profili modeli
├── Views/
│   ├── Home/                     # Ana sayfa görünümleri
│   ├── IsIlani/                  # İş ilanı görünümleri
│   ├── Kullanici/                # Kullanıcı görünümleri
│   ├── MezunProfil/              # Mezun profili görünümleri
│   └── Shared/                   # Paylaşılan görünümler (_Layout.cshtml vb.)
├── wwwroot/                      # Statik dosyalar (CSS, JS, resimler)
├── Program.cs                    # Uygulama giriş noktası ve servis yapılandırması
├── appsettings.json              # Uygulama yapılandırma dosyası
└── MezunTakip.csproj             # Proje dosyası (bağımlılıklar)
```

---

## 🌐 API / Controller Endpoint'leri

| HTTP Metodu | Route | Controller | Action | Açıklama |
|-------------|-------|------------|--------|----------|
| GET | / | Home | Index | Ana sayfa - tüm ilanlar listelenir |
| GET | /?bolum=&sirket= | Home | Index | Bölüm ve şirkete göre filtreleme |
| GET | /Kullanici/Register | Kullanici | Register | Kayıt sayfası |
| POST | /Kullanici/Register | Kullanici | Register | Yeni kullanıcı kaydı |
| GET | /Kullanici/Login | Kullanici | Login | Giriş sayfası |
| POST | /Kullanici/Login | Kullanici | Login | Kullanıcı girişi |
| GET | /Kullanici/Logout | Kullanici | Logout | Oturumu kapat |
| GET | /Kullanici/Profile | Kullanici | Profile | Kullanıcı profili |
| GET | /IsIlani | IsIlani | Index | İlan listesi (filtreleme ile) |
| GET | /IsIlani/Create | IsIlani | Create | Yeni ilan ekleme sayfası |
| POST | /IsIlani/Create | IsIlani | Create | Yeni ilan kaydetme |
| GET | /IsIlani/Edit/{id} | IsIlani | Edit | İlan düzenleme sayfası |
| POST | /IsIlani/Edit | IsIlani | Edit | İlan güncelleme |
| GET | /IsIlani/Delete/{id} | IsIlani | Delete | İlan silme |
| GET | /MezunProfil/Create | MezunProfil | Create | Mezun profili oluşturma sayfası |
| POST | /MezunProfil/Create | MezunProfil | Create | Mezun profili kaydetme |
| GET | /MezunProfil/Edit | MezunProfil | Edit | Mezun profili düzenleme sayfası |
| POST | /MezunProfil/Edit | MezunProfil | Edit | Mezun profili güncelleme |

---

## ⚙️ İş Mantığı

### Kullanıcı Oturum Yönetimi
- Kullanıcı kaydı ve girişi **Session** tabanlıdır.
- Kullanıcı giriş yapmadığında, iş ilanı oluşturma, düzenleme ve silme işlemleri kısıtlanır; kullanıcı otomatik olarak giriş sayfasına yönlendirilir.
- Kayıt sırasında e-posta adresinin benzersiz olması kontrol edilir.

### Mezun Profili
- Her kullanıcı yalnızca **bir** mezun profili oluşturabilir (KullaniciId alanı unique index ile korunur).
- Profil bilgileri (bölüm, mezuniyet yılı, şirket, unvan, LinkedIn) tamamen kullanıcı tarafından doldurulur.
- Profil oluşturulduktan sonra düzenlenebilir.

### İş İlanları
- İlanlar yalnızca giriş yapmış kullanıcılar tarafından oluşturulabilir.
- Her ilan, yayınlayan kullanıcıya (KullaniciId) ve bir kategoriye (KategoriId) bağlanır.
- Kullanıcılar yalnızca kendi ilanlarını düzenleyebilir ve silebilir.
- Ana sayfada tüm ilanlar yayın tarihine göre (en yeni en üstte) listelenir.
- Filtreleme: Bölüm adına ve/veya şirket adına göre ilanlar filtrelenebilir.

---

## 📸 Ekran Görüntüleri

> *Ekran görüntüleri yakında eklenecektir.*

| Sayfa | Görüntü |
|-------|---------|
| Ana Sayfa | ![]() |
| Kullanıcı Giriş | ![]() |
| Kullanıcı Kayıt | ![]() |
| İlan Listesi | ![]() |
| İlan Ekleme | ![]() |
| Mezun Profili | ![]() |

---

## 📄 Lisans

Bu proje **MIT** lisansı ile lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına bakınız.

---

<p align="center">⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!</p>
