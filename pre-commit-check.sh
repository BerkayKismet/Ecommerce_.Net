#!/bin/bash

# Pre-Commit Güvenlik Kontrol Script'i
# Bu script'i Git'e commit yapmadan önce çalıştırın!

# Renkler
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
GRAY='\033[0;37m'
NC='\033[0m' # No Color

errors=0
warnings=0

# Fonksiyonlar
print_pass() {
    echo -e "${GREEN}✓ BAŞARILI: $1${NC}"
}

print_fail() {
    echo -e "${RED}✗ HATA: $1${NC}"
    ((errors++))
}

print_warn() {
    echo -e "${YELLOW}⚠ UYARI: $1${NC}"
    ((warnings++))
}

echo -e "${CYAN}========================================${NC}"
echo -e "${CYAN}Git Güvenlik Kontrol Script'i${NC}"
echo -e "${CYAN}========================================${NC}"
echo ""

echo -e "${YELLOW}Hassas bilgi kontrolü başlatılıyor...${NC}"
echo ""

# 1. secrets.txt kontrolü
echo -e "${CYAN}[1/8] secrets.txt dosyası kontrolü...${NC}"
if [ -f "secrets.txt" ]; then
    print_fail "secrets.txt dosyası bulundu! Bu dosya Git'e eklenmemeli."
    echo -e "${GRAY}      Çözüm: git rm --cached secrets.txt${NC}"
else
    print_pass "secrets.txt dosyası bulunamadı (doğru)"
fi

# 2. .env dosyası kontrolü
echo -e "${CYAN}[2/8] .env dosyası kontrolü...${NC}"
if [ -f ".env" ]; then
    print_fail ".env dosyası bulundu! Bu dosya Git'e eklenmemeli."
    echo -e "${GRAY}      Çözüm: git rm --cached .env${NC}"
else
    print_pass ".env dosyası bulunamadı (doğru)"
fi

# 3. appsettings.json kontrolü (gerçek şifreler)
echo -e "${CYAN}[3/8] appsettings.json dosyalarında hassas bilgi kontrolü...${NC}"
foundSensitive=false

find . -name "appsettings.json" -not -path "*/node_modules/*" | while read file; do
    if grep -q "987654321Bf\|Password=1234\|ecommercesecret\|Ekampus\.\." "$file" 2>/dev/null; then
        print_fail "$(basename $file) dosyasında hassas bilgi bulundu!"
        echo -e "${GRAY}      Dosya: $file${NC}"
        foundSensitive=true
    fi
done

if [ "$foundSensitive" = false ]; then
    print_pass "appsettings.json dosyalarında hassas bilgi bulunamadı"
fi

# 4. Config.cs kontrolü
echo -e "${CYAN}[4/8] Config.cs dosyası kontrolü...${NC}"
configFile="IdentityServer/e-commerce.IdentityServer/Config.cs"
if [ -f "$configFile" ]; then
    if grep -q '"ecommercesecret"' "$configFile"; then
        print_fail "Config.cs dosyasında 'ecommercesecret' bulundu!"
    elif grep -q 'YOUR_CLIENT_SECRET_HERE' "$configFile"; then
        print_pass "Config.cs placeholder değerler içeriyor"
    else
        print_warn "Config.cs kontrol edilemedi"
    fi
fi

# 5. JwtTokenDefault.cs kontrolü
echo -e "${CYAN}[5/8] JwtTokenDefault.cs dosyası kontrolü...${NC}"
jwtFile="IdentityServer/e-commerce.IdentityServer/Tools/JwtTokenDefault.cs"
if [ -f "$jwtFile" ]; then
    if grep -q 'Ekampus\.\.' "$jwtFile"; then
        print_fail "JwtTokenDefault.cs dosyasında gerçek JWT key bulundu!"
    elif grep -q 'YOUR_JWT_SECRET_KEY_HERE' "$jwtFile"; then
        print_pass "JwtTokenDefault.cs placeholder değer içeriyor"
    else
        print_warn "JwtTokenDefault.cs kontrol edilemedi"
    fi
fi

# 6. .gitignore kontrolü
echo -e "${CYAN}[6/8] .gitignore dosyası kontrolü...${NC}"
if [ -f ".gitignore" ]; then
    allFound=true
    
    if ! grep -q "secrets.txt" .gitignore; then
        print_fail ".gitignore dosyasında 'secrets.txt' bulunamadı!"
        allFound=false
    fi
    
    if ! grep -q ".env" .gitignore; then
        print_fail ".gitignore dosyasında '.env' bulunamadı!"
        allFound=false
    fi
    
    if ! grep -q "\.Development\.json" .gitignore; then
        print_fail ".gitignore dosyasında '*.Development.json' bulunamadı!"
        allFound=false
    fi
    
    if [ "$allFound" = true ]; then
        print_pass ".gitignore dosyası doğru yapılandırılmış"
    fi
else
    print_fail ".gitignore dosyası bulunamadı!"
fi

# 7. Git staged files kontrolü
echo -e "${CYAN}[7/8] Git staged files kontrolü...${NC}"
if command -v git &> /dev/null; then
    stagedFiles=$(git diff --cached --name-only 2>/dev/null)
    
    if [ -n "$stagedFiles" ]; then
        dangerousFiles=$(echo "$stagedFiles" | grep -E "secrets\.txt|\.env$|\.Development\.json$")
        
        if [ -n "$dangerousFiles" ]; then
            print_fail "Git stage'de hassas dosyalar bulundu:"
            echo "$dangerousFiles" | while read file; do
                echo -e "${RED}      - $file${NC}"
            done
            echo -e "${GRAY}      Çözüm: git reset HEAD <dosya>${NC}"
        else
            print_pass "Git stage'de hassas dosya yok"
        fi
    else
        print_warn "Git staged file bulunamadı (commit edilecek bir şey yok)"
    fi
else
    print_warn "Git kontrolü yapılamadı (Git kurulu değil)"
fi

# 8. Dokümantasyon kontrolü
echo -e "${CYAN}[8/8] Dokümantasyon dosyaları kontrolü...${NC}"
allDocsExist=true

for doc in "README.md" "SECURITY-GUIDE.md" "GIT-SETUP.md"; do
    if [ ! -f "$doc" ]; then
        print_warn "$doc dosyası bulunamadı"
        allDocsExist=false
    fi
done

if [ "$allDocsExist" = true ]; then
    print_pass "Tüm dokümantasyon dosyaları mevcut"
fi

# Sonuç
echo ""
echo -e "${CYAN}========================================${NC}"
echo -e "${CYAN}Kontrol Sonuçları${NC}"
echo -e "${CYAN}========================================${NC}"

if [ $errors -eq 0 ] && [ $warnings -eq 0 ]; then
    echo ""
    echo -e "${GREEN}🎉 TEBRİKLER! Tüm kontroller başarılı!${NC}"
    echo ""
    echo -e "${GREEN}Projeniz GitHub'a yüklenmeye hazır!${NC}"
    echo ""
    echo -e "${YELLOW}Sıradaki adımlar:${NC}"
    echo -e "  1. git add ."
    echo -e "  2. git commit -m 'Initial commit'"
    echo -e "  3. git push origin main"
    echo ""
elif [ $errors -eq 0 ]; then
    echo ""
    echo -e "${YELLOW}⚠️  Kontroller tamamlandı ama $warnings uyarı var${NC}"
    echo ""
    echo -e "${YELLOW}Uyarıları gözden geçirip devam edebilirsiniz.${NC}"
    echo ""
else
    echo ""
    echo -e "${RED}❌ $errors HATA bulundu!${NC}"
    echo ""
    echo -e "${RED}Lütfen yukarıdaki hataları düzeltin ve tekrar çalıştırın.${NC}"
    echo ""
    exit 1
fi

echo -e "${CYAN}Detaylı bilgi için: GIT-SETUP.md${NC}"
echo ""

