# Pre-Commit Güvenlik Kontrol Script'i
# Bu script'i Git'e commit yapmadan önce çalıştırın!

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Git Güvenlik Kontrol Script'i" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$errors = 0
$warnings = 0

# Fonksiyonlar
function Write-Pass {
    param([string]$Message)
    Write-Host "✓ BAŞARILI: $Message" -ForegroundColor Green
}

function Write-Fail {
    param([string]$Message)
    Write-Host "✗ HATA: $Message" -ForegroundColor Red
    $script:errors++
}

function Write-Warn {
    param([string]$Message)
    Write-Host "⚠ UYARI: $Message" -ForegroundColor Yellow
    $script:warnings++
}

Write-Host "Hassas bilgi kontrolü başlatılıyor..." -ForegroundColor Yellow
Write-Host ""

# 1. secrets.txt kontrolü
Write-Host "[1/8] secrets.txt dosyası kontrolü..." -ForegroundColor Cyan
if (Test-Path "secrets.txt") {
    Write-Fail "secrets.txt dosyası bulundu! Bu dosya Git'e eklenmemeli."
    Write-Host "      Çözüm: git rm --cached secrets.txt" -ForegroundColor Gray
} else {
    Write-Pass "secrets.txt dosyası bulunamadı (doğru)"
}

# 2. .env dosyası kontrolü
Write-Host "[2/8] .env dosyası kontrolü..." -ForegroundColor Cyan
if (Test-Path ".env") {
    Write-Fail ".env dosyası bulundu! Bu dosya Git'e eklenmemeli."
    Write-Host "      Çözüm: git rm --cached .env" -ForegroundColor Gray
} else {
    Write-Pass ".env dosyası bulunamadı (doğru)"
}

# 3. appsettings.json kontrolü (gerçek şifreler)
Write-Host "[3/8] appsettings.json dosyalarında hassas bilgi kontrolü..." -ForegroundColor Cyan
$sensitivePatterns = @(
    "987654321Bf",
    "Password=1234",
    'ClientSecret.*"ecommercesecret"',
    "Ekampus\.\.",
    'Password=(?!YOUR_PASSWORD_HERE)[^";\s]+'
)

$appsettingsFiles = Get-ChildItem -Recurse -Filter "appsettings*.json" -Exclude "appsettings.Production.json","appsettings.Development.json"

$foundSensitive = $false
foreach ($file in $appsettingsFiles) {
    $content = Get-Content $file.FullName -Raw
    foreach ($pattern in $sensitivePatterns) {
        if ($content -match $pattern) {
            Write-Fail "$($file.Name) dosyasında hassas bilgi bulundu!"
            Write-Host "      Dosya: $($file.FullName)" -ForegroundColor Gray
            $foundSensitive = $true
            break
        }
    }
}

if (-not $foundSensitive) {
    Write-Pass "appsettings.json dosyalarında hassas bilgi bulunamadı"
}

# 4. Config.cs kontrolü
Write-Host "[4/8] Config.cs dosyası kontrolü..." -ForegroundColor Cyan
$configFile = "IdentityServer\e-commerce.IdentityServer\Config.cs"
if (Test-Path $configFile) {
    $content = Get-Content $configFile -Raw
    if ($content -match '"ecommercesecret"') {
        Write-Fail "Config.cs dosyasında 'ecommercesecret' bulundu!"
    } elseif ($content -match 'YOUR_CLIENT_SECRET_HERE') {
        Write-Pass "Config.cs placeholder değerler içeriyor"
    } else {
        Write-Warn "Config.cs kontrol edilemedi"
    }
}

# 5. JwtTokenDefault.cs kontrolü
Write-Host "[5/8] JwtTokenDefault.cs dosyası kontrolü..." -ForegroundColor Cyan
$jwtFile = "IdentityServer\e-commerce.IdentityServer\Tools\JwtTokenDefault.cs"
if (Test-Path $jwtFile) {
    $content = Get-Content $jwtFile -Raw
    if ($content -match 'Ekampus\.\.') {
        Write-Fail "JwtTokenDefault.cs dosyasında gerçek JWT key bulundu!"
    } elseif ($content -match 'YOUR_JWT_SECRET_KEY_HERE') {
        Write-Pass "JwtTokenDefault.cs placeholder değer içeriyor"
    } else {
        Write-Warn "JwtTokenDefault.cs kontrol edilemedi"
    }
}

# 6. .gitignore kontrolü
Write-Host "[6/8] .gitignore dosyası kontrolü..." -ForegroundColor Cyan
if (Test-Path ".gitignore") {
    $gitignore = Get-Content ".gitignore" -Raw
    $requiredPatterns = @("secrets.txt", ".env", "*.Development.json")
    $allFound = $true
    
    foreach ($pattern in $requiredPatterns) {
        if ($gitignore -notmatch [regex]::Escape($pattern)) {
            Write-Fail ".gitignore dosyasında '$pattern' bulunamadı!"
            $allFound = $false
        }
    }
    
    if ($allFound) {
        Write-Pass ".gitignore dosyası doğru yapılandırılmış"
    }
} else {
    Write-Fail ".gitignore dosyası bulunamadı!"
}

# 7. Git staged files kontrolü
Write-Host "[7/8] Git staged files kontrolü..." -ForegroundColor Cyan
try {
    $stagedFiles = git diff --cached --name-only 2>$null
    if ($stagedFiles) {
        $dangerousFiles = $stagedFiles | Where-Object { 
            $_ -match "secrets\.txt|\.env$|\.Development\.json$" 
        }
        
        if ($dangerousFiles) {
            Write-Fail "Git stage'de hassas dosyalar bulundu:"
            foreach ($file in $dangerousFiles) {
                Write-Host "      - $file" -ForegroundColor Red
            }
            Write-Host "      Çözüm: git reset HEAD <dosya>" -ForegroundColor Gray
        } else {
            Write-Pass "Git stage'de hassas dosya yok"
        }
    } else {
        Write-Warn "Git staged file bulunamadı (commit edilecek bir şey yok)"
    }
} catch {
    Write-Warn "Git kontrolü yapılamadı (Git repository değil)"
}

# 8. Dokümantasyon kontrolü
Write-Host "[8/8] Dokümantasyon dosyaları kontrolü..." -ForegroundColor Cyan
$requiredDocs = @("README.md", "SECURITY-GUIDE.md", "GIT-SETUP.md")
$allDocsExist = $true

foreach ($doc in $requiredDocs) {
    if (-not (Test-Path $doc)) {
        Write-Warn "$doc dosyası bulunamadı"
        $allDocsExist = $false
    }
}

if ($allDocsExist) {
    Write-Pass "Tüm dokümantasyon dosyaları mevcut"
}

# Sonuç
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Kontrol Sonuçları" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

if ($errors -eq 0 -and $warnings -eq 0) {
    Write-Host ""
    Write-Host "🎉 TEBRİKLER! Tüm kontroller başarılı!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Projeniz GitHub'a yüklenmeye hazır!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Sıradaki adımlar:" -ForegroundColor Yellow
    Write-Host "  1. git add ." -ForegroundColor White
    Write-Host "  2. git commit -m 'Initial commit'" -ForegroundColor White
    Write-Host "  3. git push origin main" -ForegroundColor White
    Write-Host ""
} elseif ($errors -eq 0) {
    Write-Host ""
    Write-Host "⚠️  Kontroller tamamlandı ama $warnings uyarı var" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Uyarıları gözden geçirip devam edebilirsiniz." -ForegroundColor Yellow
    Write-Host ""
} else {
    Write-Host ""
    Write-Host "❌ $errors HATA bulundu!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Lütfen yukarıdaki hataları düzeltin ve tekrar çalıştırın." -ForegroundColor Red
    Write-Host ""
    exit 1
}

Write-Host "Detaylı bilgi için: GIT-SETUP.md" -ForegroundColor Cyan
Write-Host ""

