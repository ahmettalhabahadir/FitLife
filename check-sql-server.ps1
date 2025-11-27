# SQL Server Instance Kontrol Script'i
Write-Host "SQL Server Instance'ları kontrol ediliyor..." -ForegroundColor Yellow

# Yöntem 1: Registry'den kontrol
Write-Host "`n1. Registry'den SQL Server instance'ları:" -ForegroundColor Cyan
try {
    $instances = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL' -ErrorAction SilentlyContinue
    if ($instances) {
        $instances.PSObject.Properties | Where-Object { $_.Name -ne 'PSPath' -and $_.Name -ne 'PSParentPath' -and $_.Name -ne 'PSChildName' -and $_.Name -ne 'PSDrive' -and $_.Name -ne 'PSProvider' } | ForEach-Object {
            Write-Host "   - $($_.Name): $($_.Value)" -ForegroundColor Green
        }
    } else {
        Write-Host "   SQL Server instance bulunamadı." -ForegroundColor Red
    }
} catch {
    Write-Host "   Registry erişim hatası: $_" -ForegroundColor Red
}

# Yöntem 2: SQL Server servislerini kontrol
Write-Host "`n2. Çalışan SQL Server servisleri:" -ForegroundColor Cyan
$sqlServices = Get-Service -Name "*SQL*" -ErrorAction SilentlyContinue | Where-Object { $_.Status -eq 'Running' }
if ($sqlServices) {
    $sqlServices | ForEach-Object {
        Write-Host "   - $($_.Name): $($_.Status) (DisplayName: $($_.DisplayName))" -ForegroundColor Green
    }
} else {
    Write-Host "   Çalışan SQL Server servisi bulunamadı." -ForegroundColor Red
}

# Yöntem 3: SQL Server Browser servisini kontrol
Write-Host "`n3. SQL Server Browser servisi:" -ForegroundColor Cyan
$browserService = Get-Service -Name "SQLBrowser" -ErrorAction SilentlyContinue
if ($browserService) {
    Write-Host "   - Durum: $($browserService.Status)" -ForegroundColor $(if ($browserService.Status -eq 'Running') { 'Green' } else { 'Yellow' })
    if ($browserService.Status -ne 'Running') {
        Write-Host "   UYARI: SQL Server Browser servisi çalışmıyor. Named instance'lar için gerekli olabilir." -ForegroundColor Yellow
    }
} else {
    Write-Host "   SQL Server Browser servisi bulunamadı." -ForegroundColor Yellow
}

# Önerilen Connection String'ler
Write-Host "`n4. Önerilen Connection String'ler:" -ForegroundColor Cyan
Write-Host "   SQL Server Express (varsayılan):" -ForegroundColor White
Write-Host "   Server=localhost\SQLEXPRESS;Database=FitLifeDB;Integrated Security=True;TrustServerCertificate=True;" -ForegroundColor Gray
Write-Host "`n   Varsayılan instance:" -ForegroundColor White
Write-Host "   Server=localhost;Database=FitLifeDB;Integrated Security=True;TrustServerCertificate=True;" -ForegroundColor Gray

Write-Host "`n5. Test için SQL Server Management Studio (SSMS) veya sqlcmd kullanabilirsiniz." -ForegroundColor Cyan
Write-Host "   Örnek sqlcmd komutu:" -ForegroundColor White
Write-Host "   sqlcmd -S localhost\SQLEXPRESS -E" -ForegroundColor Gray

