# SQL Server Bağlantı Rehberi

## Sorun
SQL Server bağlantı hatası alıyorsanız, aşağıdaki çözümleri deneyin.

## Çözüm 1: SQL Server Express

Eğer SQL Server Express yüklüyse:

**appsettings.json** dosyasında:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=FitLifeDB;Integrated Security=True;TrustServerCertificate=True;"
}
```

### SQL Server Express Instance Adını Bulma

PowerShell'de şu komutu çalıştırın:
```powershell
.\check-sql-server.ps1
```

Veya manuel olarak:
```powershell
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL'
```

## Çözüm 2: Varsayılan SQL Server Instance

Eğer varsayılan instance kullanıyorsanız:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FitLifeDB;Integrated Security=True;TrustServerCertificate=True;"
}
```

## Çözüm 3: SQL Server Authentication

Eğer Windows Authentication çalışmıyorsa, SQL Server Authentication kullanabilirsiniz:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=FitLifeDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
}
```

## SQL Server Yüklü Değilse

### SQL Server Express Yükleyin
1. [SQL Server Express İndirme Sayfası](https://www.microsoft.com/sql-server/sql-server-downloads)
2. "Express" sürümünü indirin ve yükleyin
3. Yükleme sırasında "Mixed Mode Authentication" seçeneğini işaretleyin
4. Yukarıdaki Çözüm 1'i kullanın

### SQL Server Developer Edition (Alternatif)
Ücretsiz ve tam özellikli. [İndirme Sayfası](https://www.microsoft.com/sql-server/sql-server-downloads)

## Test Etme

Bağlantıyı test etmek için:

```bash
dotnet ef database update
```

Veya uygulamayı çalıştırın:
```bash
dotnet run
```

## Hata Mesajları ve Çözümleri

### "A network-related or instance-specific error occurred"
- SQL Server servisinin çalıştığından emin olun
- Instance adının doğru olduğundan emin olun
- SQL Server Browser servisinin çalıştığından emin olun (named instance için)

### "Cannot open database"
- Veritabanının oluşturulduğundan emin olun
- `dotnet ef database update` komutunu çalıştırın

### "Login failed"
- Windows Authentication kullanıyorsanız, kullanıcı hesabınızın SQL Server'a erişim izni olduğundan emin olun
- SQL Server Authentication kullanıyorsanız, kullanıcı adı ve şifrenin doğru olduğundan emin olun

