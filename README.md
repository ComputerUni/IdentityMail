# IdentityMail - Güvenli E-Posta Yönetim Sistemi

> **Açıklama:** IdentityMail, kullanıcılar arasında güvenli ve yönetilen e-posta iletişimi sağlayan, modern ASP.NET Core ve Entity Framework Core teknolojileri kullanılarak inşa edilmiş bir web uygulamasıdır.

## 📋 İçindekiler

- [Proje Özellikleri](#-proje-özellikleri)
- [Teknoloji Stack](#-teknoloji-stack)
- [Sistem Mimarisi](#-sistem-mimarisi)
- [Veritabanı Şeması](#-veritabanı-şeması)
- [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
- [Kullanıcı Arayüzü ve Kontroller](#-kullanıcı-arayüzü-ve-kontroller)
- [API Endpointları](#-api-endpointları)
- [Kimlik Doğrulama ve Yetkilendirme](#-kimlik-doğrulama-ve-yetkilendirme)
- [Dosya Yapısı](#-dosya-yapısı)
- [Önemli Özellikler](#-önemli-özellikler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
---

## 🎯 Proje Özellikleri

### Kullanıcı İşlevleri
- ✉️ **E-Posta Gönderme & Alma** - Sistem kullanıcıları arasında güvenli mesaj alışverişi
- 📝 **Taslak Mesajlar** - Göndermeneden önce mesajları taslak olarak kaydedip daha sonra düzenleme
- ⭐ **Önemli İşaretleme** - Önemli mesajları hızlıca erişilebilir hale getirme
- 🗂️ **Kategorilendirme** - Mesajları özel kategorilere ayıklama ve organize etme
- 🗑️ **Çöp Kutusu** - Silinen mesajları geri dönüşümlü çöpe taşıma
- 👤 **Profil Yönetimi** - Profil bilgilerini güncelleme, avatar yükleme
- 🔐 **Güvenlik Ayarları** - Şifre değiştirme ve hesap güvenliği
- 📊 **İstatistikler** - Mesaj sayıları, gönderen/alan grafikler

### İdari İşlevler
- 👥 **Kullanıcı Yönetimi** - Tüm sistemi kullanan hesapları izleme ve kontrol
- 🔒 **Hesap Kilitleme/Açma** - Uygunsuz davranış gösteren kullanıcıları devre dışı bırakma
- 👮 **Rol Atama** - Kullanıcılara Admin veya User rolü atama
- 📋 **Raporlama Sistemi** - Uygun olmayan mesajlar hakkında raporlar görüntüleme
- 📈 **İstatistik Panosu** - Sistem genelinde mesaj istatistikleri, kategori analizi, en aktif gönderenler

---

## 🛠 Teknoloji Stack

| Katman | Teknoloji |
|--------|-----------|
| **Framework** | ASP.NET Core (Razor Pages) |
| **.NET Sürümü** | .NET 8 |
| **Veritabanı** | SQL Server |
| **ORM** | Entity Framework Core |
| **Kimlik Doğrulama** | ASP.NET Core Identity |
| **Veri Dönüşümü** | AutoMapper |
| **Sayfalandırma** | X.PagedList |
| **UI Framework** | Bootstrap 5 |
| **Validation** | jQuery Validation & Unobtrusive Validation |

---

## 🏗 Sistem Mimarisi

```
┌─────────────────────────────────────────────────────────┐
│                   Razor Pages (View)                     │
│              [Controllers & View Components]            │
└─────────────────────────────────────────────────────────┘
							↓
┌─────────────────────────────────────────────────────────┐
│                  Business Logic Layer                    │
│          [DTOs, Mappings, Entity Relationships]         │
└─────────────────────────────────────────────────────────┘
							↓
┌─────────────────────────────────────────────────────────┐
│                 Data Access Layer (EF Core)             │
│            [AppDbContext, Entity Configurations]        │
└─────────────────────────────────────────────────────────┘
							↓
┌─────────────────────────────────────────────────────────┐
│                  SQL Server Database                     │
└─────────────────────────────────────────────────────────┘
```

---

## 📊 Veritabanı Şeması

### Ana Tablolar

#### **AppUser** (Kullanıcı)
```csharp
- Id (int) - Birincil anahtar
- Email (string) - Benzersiz e-posta
- UserName (string) - Benzersiz kullanıcı adı
- FirstName (string) - Ad
- LastName (string) - Soyadı
- ProfileImageUrl (string?) - Profil fotoğrafı URL'si
- (Inherited from IdentityUser: PasswordHash, SecurityStamp, vb.)
```

**İlişkiler:**
- **SentMessages** (1:N) - Gönderdiği mesajlar
- **ReceivedMessages** (1:N) - Aldığı mesajlar

---

#### **UserMessage** (E-Posta Mesajı)
```csharp
- Id (int) - Birincil anahtar
- Subject (string) - Başlık
- Body (string) - İçerik
- SendDate (DateTime) - Gönderim tarihi
- IsRead (bool) - Okundu mu?
- IsImportant (bool) - Önemli mi?
- IsDraft (bool) - Taslak mı?
- SenderDeleted (bool) - Gönderen sildi mi?
- ReceiverDeleted (bool) - Alan sildi mi?
- IsHidden (bool) - Gizli mi?
- SenderId (int) - Gönderenin ID'si (FK)
- ReceiverId (int) - Alanın ID'si (FK)
- CategoryId (int?) - Kategori ID'si (FK)
- ParentMessageId (int?) - Cevap verilen mesaj ID'si (FK)
```

**İlişkiler:**
- **Sender** (N:1) - AppUser (gönderen)
- **Receiver** (N:1) - AppUser (alan)
- **Category** (N:1) - Category (kategorilendirme)
- **ParentMessage** (1:N) - Self-referencing (konuşma zinciri)

---

#### **Category** (Kategori)
```csharp
- Id (int) - Birincil anahtar
- Name (string) - Kategori adı
- UserId (string?) - Sahibi olan kullanıcının ID'si
- AppUser (AppUser?) - İlişkili kullanıcı
```

---

#### **Report** (Raporlama)
```csharp
- Id (int) - Birincil anahtar
- MessageId (int) - Rapor edilen mesaj (FK)
- ReportedByUserId (int) - Rapor edenin ID'si (FK)
- Reason (string) - Şikayet nedeni
- Status (ReportStatus) - Rapor durumu [Pending, Resolved, Rejected]
- CreatedAt (DateTime) - Rapor tarihi
```

---

#### **AppRole** (Rol - ASP.NET Identity)
```csharp
- Id (int) - Birincil anahtar
- Name (string) - Rol adı ["Admin", "User"]
- NormalizedName (string) - Normalleştirilmiş ad
```

---

### Veritabanı Silme Davranışları
- **Sender → UserMessage:** Restrict (gönderen silinirse mesajlar korunur)
- **Receiver → UserMessage:** Restrict (alan silinirse mesajlar korunur)

---

## 📥 Kurulum ve Çalıştırma

### Ön Koşullar
- .NET 8 SDK
- SQL Server (LocalDB veya tam sürüm)
- Visual Studio 2022 veya VS Code

### Adımlar

1. **Projeyi Klonlayın**
   ```bash
   git clone https://github.com/ComputerUni/IdentityMail.git
   cd IdentityMail
   ```

2. **Bağlantı Dizesini Yapılandırın**

   `appsettings.json` dosyasında veritabanı bağlantısını ayarlayın:
   ```json
   {
	 "ConnectionStrings": {
	   "DefaultConnection": "Server=.;Database=IdentityMailDb;Trusted_Connection=true;Encrypt=false;"
	 }
   }
   ```

3. **Gerekli Paketleri Yükleyin**
   ```bash
   dotnet restore
   ```

4. **Veritabanını Oluşturun (Migrations)**
   ```bash
   dotnet ef database update
   ```

5. **Projeyi Çalıştırın**
   ```bash
   dotnet run
   ```

6. **Tarayıcıda Açın**
   ```
   https://localhost:7000
   ```

### İlk Admin Hesabı Oluşturma

Uygulama başladığında otomatik olarak **Admin** ve **User** rolleri oluşturulur. İlk admin hesabını oluşturmak için:

1. Uygulamaya kaydolun
2. Veritabanında `AspNetUserRoles` tablosuna Admin rolü atayın:
   ```sql
   INSERT INTO AspNetUserRoles (UserId, RoleId) 
   VALUES (1, (SELECT Id FROM AspNetRoles WHERE Name = 'Admin'))
   ```

---

## 🎨 Kullanıcı Arayüzü ve Kontroller

### Kontroller (Controllers)

#### **AuthController** - Kimlik Doğrulama
- `GET/POST Register` - Yeni hesap oluşturma
- `GET/POST Login` - Giriş yapma
- `POST Logout` - Çıkış yapma
- `GET AccessDenied` - Erişim reddedildi sayfası
- `GET AccountLocked` - Hesap kilitli sayfası

#### **HomeController** - Anasayfa
- `GET Index` - Anasayfa
- `GET Privacy` - Gizlilik politikası

#### **MessageController** - Mesaj Yönetimi
- `GET Index` - Alınan mesajları listele
- `GET MailList` - Gönderilen mesajları listele
- `GET/POST SendMail` - Mesaj gönder
- `GET MailDetail` - Mesaj detayını görüntüle
- `POST ReplyMessage` - Mesaja cevap ver
- `POST MarkAsImportant` - Mesajı önemli işaretle
- `POST DeleteMessage` - Mesajı sil

#### **DraftMailController** - Taslak Mesajlar
- `GET Index` - Taslak mesajları listele
- `GET/POST CreateDraft` - Taslak oluştur
- `GET/POST UpdateDraft` - Taslak düzenle
- `POST SendDraft` - Taslağı gönder
- `POST DeleteDraft` - Taslağı sil

#### **TrashMailController** - Çöp Kutusu
- `GET Index` - Silinen mesajları göster
- `POST RestoreMessage` - Mesajı geri yükle
- `POST PermanentDelete` - Kalıcı olarak sil

#### **ImportantMailController** - Önemli Mesajlar
- `GET Index` - Önemli işaretli mesajları listele

#### **CategoryController** - Kategori Yönetimi
- `GET Index` - Kategorileri listele
- `GET/POST AddCategory` - Kategori ekle
- `GET/POST UpdateCategory` - Kategori düzenle
- `POST DeleteCategory` - Kategori sil

#### **ProfileController** - Profil Yönetimi
- `GET Index` - Profil sayfası
- `POST UpdateProfile` - Profil bilgilerini güncelle
- `POST ChangePassword` - Şifre değiştir
- `POST UploadAvatar` - Profil fotoğrafı yükle

#### **ReportController** - Raporlama
- `GET Index` - Raporlar sayfası
- `POST CreateReport` - Mesaj raporla
- `POST UpdateReportStatus` - Rapor durumunu güncelleme (Admin)

#### **AdminController** - İdari Panel
- `GET Index` - İdari panel anasayfası
- `GET Users` - Kullanıcı listesi
- `POST SetUserActive` - Kullanıcıyı aktif et
- `POST SetUserPassive` - Kullanıcıyı pasif et
- `POST AssignRole` - Kullanıcıya rol ata
- `GET Reports` - Tüm raporları göster

---

### View Components (Görünüm Bileşenleri)

#### **Kullanıcı Arayüzü Bileşenleri** (`_UserLayoutViewComponent`)
- `_UserLayoutHeadViewComponent` - Başlık ve ayarlar
- `_UserLayoutTopBarViewComponent` - Üst navigasyon barı
- `_UserLayoutSideBarViewComponent` - Sol kenar menüsü
- `_UserLayoutProfileCardViewComponent` - Profil kartı
- `_UserLayoutWelcomeHeaderViewComponent` - Hoş geldiniz başlığı
- `_UserLayoutMailListViewComponent` - Mesaj listesi
- `_UserLayoutSendMailListViewComponent` - Gönderilen mesajlar
- `_UserLayoutDraftMailListViewComponent` - Taslak mesajlar
- `_UserLayoutTrashMailListViewComponent` - Çöp kutusu
- `_UserLayoutImportantMailListViewComponent` - Önemli mesajlar
- `_UserLayoutMailDetailViewComponent` - Mesaj detayı
- `_UserLayoutFormBodyViewComponent` - Mesaj gönderme formu
- `_UserLayoutCategoryListViewComponent` - Kategori listesi
- `_UserLayoutAddCategoryViewComponent` - Kategori ekleme
- `_UserLayoutUpdateCategoryViewComponent` - Kategori düzenleme
- `_UserLayoutProfileFormViewComponent` - Profil düzenleme formu
- `_UserLayoutSecurityFormViewComponent` - Güvenlik ayarları
- `_UserLayoutChartsAndRecentViewComponent` - Grafikler ve recent aktiviteler
- `_UserLayoutMetricsViewComponent` - Mesaj metrikleri ve istatistikler
- `_UserLayoutAlertsViewComponent` - Bildirimler ve uyarılar

#### **Admin Arayüzü Bileşenleri** (`_AdminLayoutViewComponent`)
- `_AdminLayoutHeadViewComponent` - Başlık ve ayarlar
- `_AdminLayoutTopBarViewComponent` - Üst navigasyon barı
- `_AdminLayoutSideBarViewComponent` - Sol kenar menüsü
- `_AdminLayoutDashboardStatsViewComponent` - Genel istatistikler
- `_AdminLayoutUsersViewComponent` - Kullanıcı yönetimi
- `_AdminLayoutTopSendersViewComponent` - En aktif gönderenler
- `_AdminLayoutCategoryStatsViewComponent` - Kategori istatistikleri
- `_AdminLayoutReportsViewComponent` - Raporlar sayfası

---

## 🔌 API Endpointları

### Kullanıcı İşlemleri
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| POST | `/Auth/Register` | Yeni kullanıcı kaydı |
| POST | `/Auth/Login` | Kullanıcı girişi |
| POST | `/Auth/Logout` | Kullanıcı çıkışı |

### Mesaj İşlemleri
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| GET | `/Message/Index` | Alınan mesajları listele |
| GET | `/Message/MailList` | Gönderilen mesajları listele |
| GET | `/Message/SendMail` | Mesaj gönderme formu |
| POST | `/Message/SendMail` | Mesaj gönder |
| GET | `/Message/MailDetail/{id}` | Mesaj detayları |
| POST | `/Message/ReplyMessage` | Cevap ver |
| POST | `/Message/MarkAsImportant/{id}` | Önemli işaretle |
| POST | `/Message/DeleteMessage/{id}` | Sil |

### Taslak İşlemleri
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| GET | `/DraftMail/Index` | Taslakları listele |
| POST | `/DraftMail/CreateDraft` | Taslak oluştur |
| POST | `/DraftMail/UpdateDraft` | Taslağı düzenle |
| POST | `/DraftMail/SendDraft` | Taslağı gönder |
| POST | `/DraftMail/DeleteDraft/{id}` | Taslağı sil |

### Kategori İşlemleri
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| GET | `/Category/Index` | Kategorileri listele |
| POST | `/Category/AddCategory` | Kategori ekle |
| POST | `/Category/UpdateCategory` | Kategoryi düzenle |
| POST | `/Category/DeleteCategory/{id}` | Kategori sil |

### Raporlama
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| POST | `/Report/CreateReport` | Mesaj raporla |
| GET | `/Report/Index` | Raporları görüntüle |
| POST | `/Report/UpdateReportStatus` | Rapor durumunu güncelle (Admin) |

### İdari İşlemler
| HTTP | Endpoint | Açıklama |
|------|----------|----------|
| GET | `/Admin/Index` | Panel anasayfası |
| GET | `/Admin/Users` | Kullanıcı listesi |
| POST | `/Admin/SetUserActive/{id}` | Kullanıcıyı aktif et |
| POST | `/Admin/SetUserPassive/{id}` | Kullanıcıyı pasif et |
| POST | `/Admin/AssignRole` | Rol ata |
| GET | `/Admin/Reports` | Raporlar |

---

## 🔐 Kimlik Doğrulama ve Yetkilendirme

### Kimlik Doğrulama Yapılandırması
```csharp
// Program.cs'de ayarlanan konfigurasyonlar:
- RequireUniqueEmail = true (Benzersiz e-posta zorunlu)
- AllowedForNewUsers = true (Yeni kullanıcılar kilitlenebilir)
- LoginPath = "/Auth/Login"
- LogoutPath = "/Auth/Logout"
- AccessDeniedPath = "/Auth/AccessDenied"
- Cookie Name = "IdentityMailCookie"
- Session Timeout = 30 dakika
```

### Rol Tabanlı Yetkilendirme

#### **Admin Rolü**
- İdari panele erişim
- Tüm kullanıcıları yönetebilir
- Şikayet raporlarını gözden geçirebilir
- Sistem istatistiklerini görüntüleyebilir
- Kullanıcı hesaplarını kilit/kilidi açabilir

#### **User Rolü**
- Mesaj gönderip alabilir
- Kategori yönetebilir
- Taslak mesajlar oluşturabilir
- Mesajları raporlayabilir
- Profil bilgilerini düzenleyebilir

### Yetkilendirme Dekoratörleri
```csharp
[Authorize]                    // Giriş yapmış kullanıcılar
[Authorize(Roles = "Admin")]  // Sadece Admin
[AllowAnonymous]              // Herkes
```

---

## 📁 Dosya Yapısı

```
IdentityMailProject/
├── Controllers/                    # İş mantığı ve HTTP istekleri
│   ├── AdminController.cs
│   ├── AuthController.cs
│   ├── CategoryController.cs
│   ├── DraftMailController.cs
│   ├── HomeController.cs
│   ├── ImportantMailController.cs
│   ├── MessageController.cs
│   ├── ProfileController.cs
│   ├── ReportController.cs
│   └── TrashMailController.cs
│
├── Models/                         # ViewModel sınıfları
│   ├── ChartsAndRecentViewModel.cs
│   ├── ErrorViewModel.cs
│   ├── MailDetailViewModel.cs
│   └── UserDashboardMessagesViewModel.cs
│
├── Entities/                       # Veritabanı varlıkları
│   ├── AppUser.cs                 # Kullanıcı entity
│   ├── AppRole.cs                 # Rol entity
│   ├── UserMessage.cs             # Mesaj entity
│   ├── Category.cs                # Kategori entity
│   └── Report.cs                  # Raporlama entity
│
├── Context/                        # Entity Framework DbContext
│   └── AppDbContext.cs
│
├── DTOs/                           # Data Transfer Objects
│   ├── AdminDtos/
│   │   ├── AdminReportListDto.cs
│   │   ├── AdminUserListDto.cs
│   │   ├── TopCategoryDto.cs
│   │   └── TopSenderDto.cs
│   ├── ReportDtos/
│   │   └── CreateReportDto.cs
│   ├── UserDtos/
│   │   ├── LoginDto.cs
│   │   └── RegisterDto.cs
│   ├── UserMessageDtos/
│   │   ├── DraftMailDto.cs
│   │   └── SendMailDto.cs
│   └── UserProfileDtos/
│       └── UserProfileDto.cs
│
├── Mappings/                       # AutoMapper profilleri
│   ├── AdminReportListMapping.cs
│   ├── AdminUserListMapping.cs
│   ├── CreateReportMapping.cs
│   ├── DraftMailMapping.cs
│   └── UserProfileMapping.cs
│
├── Enums/                          # Numaralandırmalar
│   └── ReportStatus.cs
│
├── ViewComponents/                 # Tekrar kullanılabilir UI bileşenleri
│   ├── AdminLayoutViewComponents/
│   │   ├── _AdminLayoutCategoryStatsViewComponent.cs
│   │   ├── _AdminLayoutDashboardStatsViewComponent.cs
│   │   ├── _AdminLayoutHeadViewComponent.cs
│   │   ├── _AdminLayoutReportsViewComponent.cs
│   │   ├── _AdminLayoutSideBarViewComponent.cs
│   │   ├── _AdminLayoutTopBarViewComponent.cs
│   │   ├── _AdminLayoutTopSendersViewComponent.cs
│   │   └── _AdminLayoutUsersViewComponent.cs
│   └── UserLayoutViewComponents/
│       ├── _UserLayoutAddCategoryViewComponent.cs
│       ├── _UserLayoutAlertsViewComponent.cs
│       ├── _UserLayoutCategoryListViewComponent.cs
│       ├── _UserLayoutChartsAndRecentViewComponent.cs
│       ├── _UserLayoutDraftMailListViewComponent.cs
│       ├── _UserLayoutDraftMailUpdateFooterViewComponent.cs
│       ├── _UserLayoutDraftMailUpdateViewComponent.cs
│       ├── _UserLayoutFormBodyViewComponent.cs
│       ├── _UserLayoutHeadViewComponent.cs
│       ├── _UserLayoutImportantMailListViewComponent.cs
│       ├── _UserLayoutMailDetailViewComponent.cs
│       ├── _UserLayoutMailListViewComponent.cs
│       ├── _UserLayoutMainContentViewComponent.cs
│       ├── _UserLayoutMetricsViewComponent.cs
│       ├── _UserLayoutNewMessageHeaderViewComponent.cs
│       ├── _UserLayoutProfileCardViewComponent.cs
│       ├── _UserLayoutProfileFormViewComponent.cs
│       ├── _UserLayoutSecurityFormViewComponent.cs
│       ├── _UserLayoutSendMailFooterViewComponent.cs
│       ├── _UserLayoutSendMailListViewComponent.cs
│       ├── _UserLayoutSideBarViewComponent.cs
│       ├── _UserLayoutTopBarViewComponent.cs
│       ├── _UserLayoutTrashMailListViewComponent.cs
│       ├── _UserLayoutUpdateCategoryViewComponent.cs
│       └── _UserLayoutWelcomeHeaderViewComponent.cs
│
├── CustomValidation/               # Özel doğrulama
│   └── CustomErrorDescriber.cs    # Türkçe hata mesajları
│
├── Migrations/                     # Veritabanı migration'ları
│   └── [migration dosyaları]
│
├── Views/                          # Razor sayfa şablonları
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Ana layout
│   │   ├── Components/             # View Component şablonları
│   │   └── Error.cshtml
│   ├── Admin/
│   │   ├── Index.cshtml
│   │   ├── Reports.cshtml
│   │   └── Users.cshtml
│   ├── Auth/
│   │   ├── Login.cshtml
│   │   ├── Register.cshtml
│   │   ├── AccessDenied.cshtml
│   │   └── AccountLocked.cshtml
│   ├── Message/
│   │   ├── Index.cshtml
│   │   ├── MailList.cshtml
│   │   ├── ReceiveMailList.cshtml
│   │   ├── SendMail.cshtml
│   │   └── MailDetail.cshtml
│   ├── DraftMail/
│   │   ├── DraftMail.cshtml
│   │   └── DraftMailUpdate.cshtml
│   ├── Category/
│   │   ├── Index.cshtml
│   │   ├── AddCategory.cshtml
│   │   └── UpdateCategory.cshtml
│   ├── ImportantMail/
│   │   └── ImportantMail.cshtml
│   ├── TrashMail/
│   │   └── Index.cshtml
│   ├── Profile/
│   │   └── Index.cshtml
│   └── Home/
│       ├── Index.cshtml
│       └── Privacy.cshtml
│
├── wwwroot/                        # Statik dosyalar
│   ├── css/
│   ├── js/
│   ├── lib/                        # Bootstrap, jQuery vb.
│   ├── img/
│   ├── uploads/
│   │   └── avatar/                # Kullanıcı profil resimleri
│   └── stitch_modern_messenger.../  # UI şablonları
│
├── Properties/
│   └── launchSettings.json
│
├── appsettings.json               # Yapılandırma (Production)
├── appsettings.Development.json   # Yapılandırma (Development)
│
└── IdentityMailProject.csproj     # Proje dosyası
```

---

## ⭐ Önemli Özellikler

### 1. **Duyarlı E-Posta Yönetimi**
- **Soft Delete:** Kullanıcılar silinen mesajları çöp kutusundan geri yükleyebilir
- **Konuşma Zinciri:** Cevaplar parent mesajla bağlıdır
- **Taslak Desteği:** Mesajlar göndermeden önce kaydedilebilir

### 2. **Güvenli Kimlik Doğrulama**
- **ASP.NET Core Identity:** Endüstri standardı şifreleme
- **Rol Tabanlı Erişim:** Admin ve User rolleri
- **Hesap Kilitleme:** İstenmeyen aktiviteler için otomatik kilitlenme

### 3. **Kapsamlı Raporlama Sistemi**
- **Uygunsuz İçerik Raporlaması:** Kullanıcılar sorunlu mesajları bildirebilir
- **Rapor Durumu:** Pending, Resolved, Rejected
- **Admin Çalışma Akışı:** Adminler raporları inceleyip yanıtlayabilir

### 4. **Verimli Veri Yönetimi**
- **AutoMapper:** Entity'leri DTO'lara otomatik dönüştürme
- **Entity Relationships:** Uygun foreign key ilişkileri
- **Cascade ve Restrict Rules:** Veri bütünlüğü koruma

### 5. **Türkçe Hata Mesajları**
```csharp
// CustomErrorDescriber.cs
Şifrelerin birbiriyle uyumlu değil.
E-posta adres geçersiz.
Böyle bir kullanıcı bulunmamaktadır.
```

### 6. **İstatistik ve Analitik**
- **Mesaj Metrikleri:** Gönderilen/alınan mesaj sayıları
- **Kategori Analizi:** En çok kullanılan kategoriler
- **Top Senders:** En aktif gönderenler listesi
- **Grafiksel Raporlama:** Chart.js ile görselleştirme

### 7. **Session Yönetimi**
- 30 dakikalık idle timeout
- HttpOnly ve Essential flag'leri etkinleştirilmiş
- HTTPS yeniden yönlendirmesi

### 8. **Bootstrap 5 Responsive Design**
- Mobil dostu arayüz
- Grid sistemi ile esnek layout
- Utilities ve component'ler

---


## 🖼 Ekran Görüntüleri

![](screenshots/1.png)
![](screenshots/2.png)
![](screenshots/3.png)
![](screenshots/4.png)
![](screenshots/5.png)
![](screenshots/6.png)
![](screenshots/7.png)
![](screenshots/8.png)
![](screenshots/9.png)
![](screenshots/10.png)
![](screenshots/11.png)
![](screenshots/12.png)
![](screenshots/13.png)
![](screenshots/14.png)
![](screenshots/15.png)
![](screenshots/16.png)