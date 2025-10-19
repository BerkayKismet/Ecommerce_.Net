# 🛒 E-Commerce Microservices Project

Bu proje, .NET 6.0 ile geliştirilmiş mikroservis mimarisine sahip bir e-ticaret uygulamasıdır.

## ⚠️ ÖNEMLİ GÜVENLİK UYARISI

Bu repository'de **ASLA** gerçek şifreler, veritabanı bağlantı bilgileri veya API key'leri bulunmamalıdır!
Tüm hassas bilgiler için **User Secrets** veya **Environment Variables** kullanın.

**Önemli:** Kurulum yapmadan önce mutlaka `setup-secrets.ps1` veya `setup-secrets.sh` script'ini çalıştırın!

## 🏗️ Mimari

Bu proje aşağıdaki mikroservis mimarisini kullanmaktadır:

- **API Gateway (Ocelot)** - Port 5000
- **Identity Server** - Port 5001 (Authentication & Authorization)
- **Catalog Service** - Port 7001 (MongoDB)
- **Message Service** - Port 7078 (PostgreSQL)
- **Images Service** - Port 7077
- **Web UI** - Frontend uygulaması

## 📋 Gereksinimler

- .NET 6.0 SDK
- MongoDB (Catalog servisi için)
- PostgreSQL (Message servisi için)
- SQL Server (Identity Server için)
- Visual Studio 2022 veya üzeri (veya VS Code)

## 🚀 Hızlı Kurulum (Otomatik)

### Adım 1: Repository'yi Klonlayın

```bash
git clone <repository-url>
cd e-commerce
```

### Adım 2: User Secrets Kurulumu (OTOMATİK - ÖNERİLEN)

Proje, otomatik olarak güçlü şifreler oluşturan ve User Secrets'ı yapılandıran script'ler içerir:

#### Windows (PowerShell):
```powershell
cd e-commerce
.\setup-secrets.ps1
```

#### Linux/Mac (Bash):
```bash
cd e-commerce
chmod +x setup-secrets.sh
./setup-secrets.sh
```

Bu script:
- ✅ Güçlü, rastgele şifreler oluşturur
- ✅ Tüm servisler için User Secrets yapılandırır
- ✅ Şifreleri `secrets.txt` dosyasına kaydeder (bu dosya .gitignore'da)
- ✅ Docker komutlarını hazırlar

### Adım 3: Veritabanlarını Başlatın (Docker ile - Önerilen)

Script'in oluşturduğu `secrets.txt` dosyasındaki komutları çalıştırın:

```bash
# Dosyada hazır komutlar var, örnek:
docker run -d --name ecommerce-sqlserver -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=..." -p 1433:1433 mcr.microsoft.com/mssql/server:2019-latest
docker run -d --name ecommerce-postgres -e "POSTGRES_PASSWORD=..." -p 5432:5432 postgres:latest
docker run -d --name ecommerce-mongodb -p 27017:27017 mongo:latest
```

### Adım 4: Identity Server Migration

```bash
cd IdentityServer/e-commerce.IdentityServer
dotnet ef database update
```

### Adım 5: Servisleri Çalıştırma

**Önerilen Sıra:**

1. **Identity Server** (Port 5001)
```bash
cd IdentityServer/e-commerce.IdentityServer
dotnet run
```

2. **Catalog Service** (Port 7001)
```bash
cd Services/Catalog/e-commerce.Catalog
dotnet run
```

3. **Message Service** (Port 7078)
```bash
cd Services/Message/ecommerce.Message
dotnet run
```

4. **Images Service** (Port 7077)
```bash
cd Services/Images/ecommerce.Images
dotnet run
```

5. **API Gateway - Ocelot** (Port 5000)
```bash
cd ApiGateway/ecommerce.OcelotGateway
dotnet run
```

6. **Web UI** (Frontend)
```bash
cd Frontends/ecommerce.WebUI
dotnet run
```

## 🚀 Manuel Kurulum (İleri Seviye)

Otomatik kurulum yerine manuel yapılandırma yapmak isterseniz:

### 1. Veritabanlarını Hazırlama

#### MongoDB (Catalog Service)
```bash
# MongoDB'yi varsayılan ayarlarla başlatın (port 27017)
mongod
```

#### PostgreSQL (Message Service)
```sql
-- PostgreSQL'de veritabanı oluşturun
CREATE DATABASE "ECommerceMessageDb";
```

#### SQL Server (Identity Server)
```sql
-- SQL Server'da veritabanı oluşturun
CREATE DATABASE [e-commerceIdentityDb];
```

### 2. User Secrets Manuel Yapılandırma

```bash
# Identity Server
cd IdentityServer/e-commerce.IdentityServer
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=e-commerceIdentityDb;User=sa;Password=GÜÇLÜ_ŞİFRE"
dotnet user-secrets set "ClientSecrets:Visitor" "GÜÇLÜ_SECRET"
dotnet user-secrets set "ClientSecrets:Manager" "GÜÇLÜ_SECRET"
dotnet user-secrets set "ClientSecrets:Admin" "GÜÇLÜ_SECRET"

# Message Service
cd ../../Services/Message/ecommerce.Message
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=5432;Database=ECommerceMessageDb;User Id=postgres;Password=GÜÇLÜ_ŞİFRE"

# Web UI
cd ../../Frontends/ecommerce.WebUI
dotnet user-secrets init
dotnet user-secrets set "ClientSettings:EcommerceVisitorClient:ClientSecret" "GÜÇLÜ_SECRET"
dotnet user-secrets set "ClientSettings:EcommerceManagerClient:ClientSecret" "GÜÇLÜ_SECRET"
dotnet user-secrets set "ClientSettings:EcommerceAdminClient:ClientSecret" "GÜÇLÜ_SECRET"
```

**Güçlü Secret Oluşturma:**
```powershell
# PowerShell (Windows)
[System.Web.Security.Membership]::GeneratePassword(64, 10)

# Bash (Linux/Mac)
openssl rand -base64 64
```

## 🔐 Güvenlik

### 🔑 Client Credentials

Projede 3 farklı client tanımlıdır:

- **Visitor Client** (`ecommerceVisitorId`) - Ziyaretçi yetkisi
- **Manager Client** (`EcommerceManagerId`) - Yönetici yetkisi  
- **Admin Client** (`EcommerceAdminId`) - Admin yetkisi

### ⚠️ Güvenlik Kontrol Listesi

- [x] `.gitignore` hassas dosyaları içeriyor
- [x] `appsettings.json` dosyalarında placeholder değerler var
- [ ] **User Secrets yapılandırıldı mı?** (`setup-secrets.ps1/sh` çalıştırın)
- [ ] **secrets.txt güvenli bir yere kaydedildi mi?**
- [ ] Production için HTTPS aktif mi?
- [ ] Production için güçlü şifreler kullanılıyor mu?

### 🔒 Production İçin Öneriler

1. **Şifreleri Değiştirin:** Tüm placeholder değerleri güçlü şifrelerle değiştirin
2. **Azure Key Vault:** Production'da Azure Key Vault veya AWS Secrets Manager kullanın
3. **HTTPS Zorunlu:** `RequireHttps = true` yapın
4. **CORS:** Allowed origins'i spesifik domain'lerle sınırlandırın
5. **Rate Limiting:** API'lere rate limiting ekleyin

## 📦 Teknolojiler

### Backend
- .NET 6.0
- IdentityServer4
- Ocelot API Gateway
- Entity Framework Core
- MongoDB Driver
- PostgreSQL (Npgsql)
- AutoMapper
- JWT Bearer Authentication

### Frontend
- ASP.NET Core MVC
- Bootstrap
- jQuery

### Veritabanları
- MongoDB (Catalog)
- PostgreSQL (Message)
- SQL Server (Identity)

## 📁 Proje Yapısı

```
e-commerce/
├── ApiGateway/
│   └── ecommerce.OcelotGateway/        # API Gateway
├── IdentityServer/
│   └── e-commerce.IdentityServer/      # Authentication & Authorization
├── Services/
│   ├── Catalog/
│   │   └── e-commerce.Catalog/         # Ürün kataloğu servisi
│   ├── Message/
│   │   └── ecommerce.Message/          # Mesajlaşma servisi
│   └── Images/
│       └── ecommerce.Images/           # Görsel yönetim servisi
├── Frontends/
│   ├── ecommerce.DtoLayer/             # DTO'lar
│   └── ecommerce.WebUI/                # Web arayüzü
├── setup-secrets.ps1                   # Windows için otomatik kurulum
├── setup-secrets.sh                    # Linux/Mac için otomatik kurulum
├── pre-commit-check.ps1                # Git güvenlik kontrolü (Windows)
├── pre-commit-check.sh                 # Git güvenlik kontrolü (Linux/Mac)
├── env.example.txt                     # Environment variables şablonu
└── .gitignore                          # Git ignore kuralları
```

## 🔧 Yapılandırma

### Ocelot Gateway Routes

API Gateway aşağıdaki route'ları yönlendirir:

- `/services/catalog/*` → Catalog Service (7001)
- `/services/message/*` → Message Service (7078)
- `/services/images/*` → Images Service (7077)

### Identity Server Scopes

- `CatalogFullPermission` - Catalog için tam yetki
- `CatalogReadPermission` - Catalog için okuma yetkisi
- `MessageFullPermission` - Message için tam yetki
- `ImageFullPermission` - Images için tam yetki
- `OcelotFullPermission` - Gateway için tam yetki

## 🧪 Test Kullanıcıları

İlk çalıştırmada SeedData ile test kullanıcıları oluşturulur.
*(Kullanıcı bilgileri için `SeedData.cs` dosyasına bakın)*

## 📝 Notlar

- **İLK KURULUM:** Mutlaka `setup-secrets.ps1` veya `setup-secrets.sh` çalıştırın!
- **Git'e Eklemeden Önce:** `pre-commit-check.ps1` veya `pre-commit-check.sh` çalıştırın
- Development ortamında HTTPS sertifika hatası alırsanız: `dotnet dev-certs https --trust`
- Tüm servislerin aynı anda çalışması gerekir
- İlk çalıştırmada veritabanları otomatik oluşturulur
- `secrets.txt` dosyasını **asla** Git'e eklemeyin!
- `appsettings.json` dosyaları sadece **şablon değerler** içerir

## 🐛 Sorun Giderme

### Port Zaten Kullanılıyor
```bash
# Windows'ta portu kullanan işlemi bulun
netstat -ano | findstr :5001
# İşlemi sonlandırın
taskkill /PID [ProcessId] /F
```

### MongoDB Bağlantı Hatası
- MongoDB servisinin çalıştığından emin olun
- Connection string'i kontrol edin

### Identity Server Token Hatası
- Identity Server'ın çalıştığından emin olun
- Client ID ve Secret'ların doğru olduğunu kontrol edin
- User Secrets'ın doğru yapılandırıldığından emin olun

### User Secrets Görüntüleme
```bash
# Mevcut secret'ları görmek için
cd [ServisKlasörü]
dotnet user-secrets list
```

### Git Güvenlik Kontrolü
```bash
# Windows
.\pre-commit-check.ps1

# Linux/Mac
chmod +x pre-commit-check.sh
./pre-commit-check.sh
```

## 📄 Lisans

Bu proje akademik amaçlı bir bitirme projesidir.

## 👥 Katkıda Bulunanlar

- [Proje Sahibi]

## 📞 İletişim

Sorularınız için: [İletişim Bilgisi]

---

## 🎯 Hızlı Başlangıç Özeti

```bash
# 1. Repository'yi klonlayın
git clone <repository-url>
cd e-commerce

# 2. User Secrets'ı yapılandırın (Windows)
.\setup-secrets.ps1

# 3. Veritabanlarını başlatın (secrets.txt'deki komutları kullanın)
docker run -d --name ecommerce-sqlserver ...
docker run -d --name ecommerce-postgres ...
docker run -d --name ecommerce-mongodb ...

# 4. Migration çalıştırın
cd IdentityServer/e-commerce.IdentityServer
dotnet ef database update

# 5. Servisleri başlatın (her biri ayrı terminal'de)
dotnet run  # Identity Server
dotnet run  # Catalog Service
dotnet run  # Message Service
dotnet run  # Images Service
dotnet run  # API Gateway
dotnet run  # Web UI
```