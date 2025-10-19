#!/bin/bash

# E-Commerce Microservices - User Secrets Kurulum Script'i
# Bash için (Linux/Mac)

# Renkler
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${CYAN}========================================${NC}"
echo -e "${CYAN}E-Commerce User Secrets Kurulumu${NC}"
echo -e "${CYAN}========================================${NC}"
echo ""

# Fonksiyonlar
print_success() {
    echo -e "${GREEN}✓ $1${NC}"
}

print_info() {
    echo -e "${YELLOW}→ $1${NC}"
}

print_error() {
    echo -e "${RED}✗ $1${NC}"
}

# Güçlü şifre oluşturma
generate_password() {
    openssl rand -base64 48 | tr -d "=+/" | cut -c1-64
}

print_info "Güçlü şifreler ve secret'lar oluşturuluyor..."
echo ""

# Şifreleri oluştur
SQL_PASSWORD=$(generate_password)
POSTGRES_PASSWORD=$(generate_password)
VISITOR_SECRET=$(generate_password)
MANAGER_SECRET=$(generate_password)
ADMIN_SECRET=$(generate_password)
JWT_KEY=$(generate_password)

print_success "Şifreler oluşturuldu!"
echo ""

# =====================================
# IDENTITY SERVER
# =====================================
print_info "Identity Server User Secrets yapılandırılıyor..."
cd "IdentityServer/e-commerce.IdentityServer" || exit

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=e-commerceIdentityDb;User=sa;Password=$SQL_PASSWORD"
dotnet user-secrets set "JwtSettings:Key" "$JWT_KEY"
dotnet user-secrets set "JwtSettings:Issuer" "http://localhost:5001"
dotnet user-secrets set "JwtSettings:Audience" "http://localhost"
dotnet user-secrets set "ClientSecrets:Visitor" "$VISITOR_SECRET"
dotnet user-secrets set "ClientSecrets:Manager" "$MANAGER_SECRET"
dotnet user-secrets set "ClientSecrets:Admin" "$ADMIN_SECRET"

if [ $? -eq 0 ]; then
    print_success "Identity Server User Secrets kuruldu"
else
    print_error "Identity Server User Secrets kurulumu başarısız"
fi

cd "../.."
echo ""

# =====================================
# MESSAGE SERVICE
# =====================================
print_info "Message Service User Secrets yapılandırılıyor..."
cd "Services/Message/ecommerce.Message" || exit

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=5432;Database=ECommerceMessageDb;User Id=postgres;Password=$POSTGRES_PASSWORD"

if [ $? -eq 0 ]; then
    print_success "Message Service User Secrets kuruldu"
else
    print_error "Message Service User Secrets kurulumu başarısız"
fi

cd "../../.."
echo ""

# =====================================
# WEB UI
# =====================================
print_info "Web UI User Secrets yapılandırılıyor..."
cd "Frontends/ecommerce.WebUI" || exit

dotnet user-secrets init
dotnet user-secrets set "ClientSettings:EcommerceVisitorClient:ClientSecret" "$VISITOR_SECRET"
dotnet user-secrets set "ClientSettings:EcommerceManagerClient:ClientSecret" "$MANAGER_SECRET"
dotnet user-secrets set "ClientSettings:EcommerceAdminClient:ClientSecret" "$ADMIN_SECRET"

if [ $? -eq 0 ]; then
    print_success "Web UI User Secrets kuruldu"
else
    print_error "Web UI User Secrets kurulumu başarısız"
fi

cd "../.."
echo ""

# =====================================
# CATALOG SERVICE
# =====================================
print_info "Catalog Service User Secrets yapılandırılıyor..."
cd "Services/Catalog/e-commerce.Catalog" || exit

dotnet user-secrets init
dotnet user-secrets set "DatabaseSettings:ConnectionString" "mongodb://localhost:27017"

if [ $? -eq 0 ]; then
    print_success "Catalog Service User Secrets kuruldu"
else
    print_error "Catalog Service User Secrets kurulumu başarısız"
fi

cd "../../.."
echo ""

# =====================================
# ŞİFRELERİ KAYDET
# =====================================
echo -e "${CYAN}========================================${NC}"
echo -e "${YELLOW}ÖNEMLİ: Aşağıdaki bilgileri kaydedin!${NC}"
echo -e "${CYAN}========================================${NC}"
echo ""

# Şifreleri dosyaya yaz
SECRETS_FILE="secrets.txt"
cat > "$SECRETS_FILE" << EOF
========================================
E-COMMERCE MICROSERVICES - GİZLİ BİLGİLER
========================================
Oluşturulma Tarihi: $(date +"%Y-%m-%d %H:%M:%S")

⚠️ UYARI: Bu dosyayı GÜVENLİ bir yerde saklayın!
⚠️ Bu dosyayı asla Git'e eklemeyin!

========================================
VERİTABANI BİLGİLERİ
========================================

SQL Server (Identity):
  Server: localhost,1433
  Database: e-commerceIdentityDb
  User: sa
  Password: $SQL_PASSWORD

PostgreSQL (Message):
  Server: localhost
  Port: 5432
  Database: ECommerceMessageDb
  User: postgres
  Password: $POSTGRES_PASSWORD

MongoDB (Catalog):
  Connection: mongodb://localhost:27017
  Database: ecommerceCatalogDb

========================================
CLIENT SECRETS
========================================

Visitor Client Secret:
  $VISITOR_SECRET

Manager Client Secret:
  $MANAGER_SECRET

Admin Client Secret:
  $ADMIN_SECRET

========================================
JWT SETTINGS
========================================

JWT Secret Key:
  $JWT_KEY

Issuer: http://localhost:5001
Audience: http://localhost

========================================
VERİTABANI KURULUM KOMUTLARI
========================================

# SQL Server (Docker):
docker run -d --name ecommerce-sqlserver \\
  -e "ACCEPT_EULA=Y" \\
  -e "SA_PASSWORD=$SQL_PASSWORD" \\
  -p 1433:1433 \\
  mcr.microsoft.com/mssql/server:2019-latest

# PostgreSQL (Docker):
docker run -d --name ecommerce-postgres \\
  -e "POSTGRES_PASSWORD=$POSTGRES_PASSWORD" \\
  -e "POSTGRES_DB=ECommerceMessageDb" \\
  -p 5432:5432 \\
  postgres:latest

# MongoDB (Docker):
docker run -d --name ecommerce-mongodb \\
  -p 27017:27017 \\
  mongo:latest

========================================
NOT: User Secrets başarıyla yapılandırıldı.
Projeyi çalıştırmak için bu şifreleri kullanabilirsiniz.
========================================
EOF

print_success "Şifreler '$SECRETS_FILE' dosyasına kaydedildi"
echo ""
echo -e "${GREEN}Kurulum tamamlandı!${NC}"
echo ""
print_info "Sıradaki adımlar:"
echo "  1. secrets.txt dosyasını güvenli bir yere taşıyın"
echo "  2. Veritabanlarını başlatın (Docker komutları secrets.txt'de)"
echo "  3. Projeyi çalıştırın: dotnet run"
echo ""
echo -e "${CYAN}========================================${NC}"

# Dosya izinlerini ayarla
chmod 600 "$SECRETS_FILE"
print_info "secrets.txt dosyası sadece sizin okuyabileceğiniz şekilde ayarlandı (chmod 600)"

