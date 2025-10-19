# E-Commerce Microservices - User Secrets Kurulum Script'i
# PowerShell için (Windows)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "E-Commerce User Secrets Kurulumu" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Renkli mesajlar için fonksiyonlar
function Write-Success {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-Info {
    param([string]$Message)
    Write-Host "→ $Message" -ForegroundColor Yellow
}

function Write-Error {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
}

# Güçlü şifre oluşturma fonksiyonu
function Generate-StrongPassword {
    Add-Type -AssemblyName System.Web
    return [System.Web.Security.Membership]::GeneratePassword(64, 10)
}

Write-Info "Güçlü şifreler ve secret'lar oluşturuluyor..."
Write-Host ""

# Şifreleri oluştur
$sqlPassword = Generate-StrongPassword
$postgresPassword = Generate-StrongPassword
$visitorSecret = Generate-StrongPassword
$managerSecret = Generate-StrongPassword
$adminSecret = Generate-StrongPassword
$jwtKey = Generate-StrongPassword

Write-Success "Şifreler oluşturuldu!"
Write-Host ""

# =====================================
# IDENTITY SERVER
# =====================================
Write-Info "Identity Server User Secrets yapılandırılıyor..."
Set-Location -Path "IdentityServer\e-commerce.IdentityServer"

try {
    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=e-commerceIdentityDb;User=sa;Password=$sqlPassword"
    dotnet user-secrets set "JwtSettings:Key" "$jwtKey"
    dotnet user-secrets set "JwtSettings:Issuer" "http://localhost:5001"
    dotnet user-secrets set "JwtSettings:Audience" "http://localhost"
    dotnet user-secrets set "ClientSecrets:Visitor" "$visitorSecret"
    dotnet user-secrets set "ClientSecrets:Manager" "$managerSecret"
    dotnet user-secrets set "ClientSecrets:Admin" "$adminSecret"
    
    Write-Success "Identity Server User Secrets kuruldu"
} catch {
    Write-Error "Identity Server User Secrets kurulumu başarısız: $_"
}

Set-Location -Path "..\..\"
Write-Host ""

# =====================================
# MESSAGE SERVICE
# =====================================
Write-Info "Message Service User Secrets yapılandırılıyor..."
Set-Location -Path "Services\Message\ecommerce.Message"

try {
    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=5432;Database=ECommerceMessageDb;User Id=postgres;Password=$postgresPassword"
    
    Write-Success "Message Service User Secrets kuruldu"
} catch {
    Write-Error "Message Service User Secrets kurulumu başarısız: $_"
}

Set-Location -Path "..\..\..\"
Write-Host ""

# =====================================
# WEB UI
# =====================================
Write-Info "Web UI User Secrets yapılandırılıyor..."
Set-Location -Path "Frontends\ecommerce.WebUI"

try {
    dotnet user-secrets init
    dotnet user-secrets set "ClientSettings:EcommerceVisitorClient:ClientSecret" "$visitorSecret"
    dotnet user-secrets set "ClientSettings:EcommerceManagerClient:ClientSecret" "$managerSecret"
    dotnet user-secrets set "ClientSettings:EcommerceAdminClient:ClientSecret" "$adminSecret"
    
    Write-Success "Web UI User Secrets kuruldu"
} catch {
    Write-Error "Web UI User Secrets kurulumu başarısız: $_"
}

Set-Location -Path "..\..\..\"
Write-Host ""

# =====================================
# CATALOG SERVICE
# =====================================
Write-Info "Catalog Service User Secrets yapılandırılıyor..."
Set-Location -Path "Services\Catalog\e-commerce.Catalog"

try {
    dotnet user-secrets init
    dotnet user-secrets set "DatabaseSettings:ConnectionString" "mongodb://localhost:27017"
    
    Write-Success "Catalog Service User Secrets kuruldu"
} catch {
    Write-Error "Catalog Service User Secrets kurulumu başarısız: $_"
}

Set-Location -Path "..\..\..\"
Write-Host ""

# =====================================
# ŞİFRELERİ KAYDET
# =====================================
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "ÖNEMLİ: Aşağıdaki bilgileri kaydedin!" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Şifreleri dosyaya yaz
$secretsFile = "secrets.txt"
$secretsContent = @"
========================================
E-COMMERCE MICROSERVICES - GİZLİ BİLGİLER
========================================
Oluşturulma Tarihi: $(Get-Date -Format "yyyy-MM-dd HH:mm:ss")

⚠️ UYARI: Bu dosyayı GÜVENLİ bir yerde saklayın!
⚠️ Bu dosyayı asla Git'e eklemeyin!

========================================
VERİTABANI BİLGİLERİ
========================================

SQL Server (Identity):
  Server: localhost,1433
  Database: e-commerceIdentityDb
  User: sa
  Password: $sqlPassword

PostgreSQL (Message):
  Server: localhost
  Port: 5432
  Database: ECommerceMessageDb
  User: postgres
  Password: $postgresPassword

MongoDB (Catalog):
  Connection: mongodb://localhost:27017
  Database: ecommerceCatalogDb

========================================
CLIENT SECRETS
========================================

Visitor Client Secret:
  $visitorSecret

Manager Client Secret:
  $managerSecret

Admin Client Secret:
  $adminSecret

========================================
JWT SETTINGS
========================================

JWT Secret Key:
  $jwtKey

Issuer: http://localhost:5001
Audience: http://localhost

========================================
VERİTABANI KURULUM KOMUTLARI
========================================

# SQL Server (Docker):
docker run -d --name ecommerce-sqlserver \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=$sqlPassword" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2019-latest

# PostgreSQL (Docker):
docker run -d --name ecommerce-postgres \
  -e "POSTGRES_PASSWORD=$postgresPassword" \
  -e "POSTGRES_DB=ECommerceMessageDb" \
  -p 5432:5432 \
  postgres:latest

# MongoDB (Docker):
docker run -d --name ecommerce-mongodb \
  -p 27017:27017 \
  mongo:latest

========================================
NOT: User Secrets başarıyla yapılandırıldı.
Projeyi çalıştırmak için bu şifreleri kullanabilirsiniz.
========================================
"@

$secretsContent | Out-File -FilePath $secretsFile -Encoding UTF8

Write-Success "Şifreler '$secretsFile' dosyasına kaydedildi"
Write-Host ""
Write-Host "Kurulum tamamlandı!" -ForegroundColor Green
Write-Host ""
Write-Info "Sıradaki adımlar:"
Write-Host "  1. secrets.txt dosyasını güvenli bir yere taşıyın"
Write-Host "  2. Veritabanlarını başlatın (Docker komutları secrets.txt'de)"
Write-Host "  3. Projeyi çalıştırın: dotnet run"
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan

# Otomatik olarak dosyayı aç
if (Test-Path $secretsFile) {
    Write-Info "secrets.txt dosyası açılıyor..."
    Start-Process notepad.exe -ArgumentList $secretsFile
}

