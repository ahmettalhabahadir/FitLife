# REST API Dokümantasyonu

Bu proje, ödev gereksinimlerine uygun olarak REST API endpoint'leri içermektedir. Tüm endpoint'ler LINQ sorguları ile veritabanı filtreleme işlemleri gerçekleştirir.

## Base URL
```
https://localhost:5001/api
```
veya
```
http://localhost:5000/api
```

## API Endpoint'leri

### 1. Trainers API (`/api/trainers`)

#### Tüm Antrenörleri Listeleme
**Endpoint:** `GET /api/trainers`

**Açıklama:** Tüm antrenörleri LINQ sorgusu ile getirir (FirstName'e göre sıralı).

**Örnek İstek:**
```bash
GET /api/trainers
```

**Örnek Yanıt:**
```json
[
  {
    "id": "trainer-id-1",
    "firstName": "Ahmet",
    "lastName": "Yılmaz",
    "email": "ahmet@example.com",
    "phone": "05551234567",
    "specialties": [
      {
        "id": "service-id-1",
        "name": "Personal Training"
      }
    ]
  }
]
```

#### Belirli Bir Tarihte Uygun Antrenörleri Getirme
**Endpoint:** `GET /api/trainers/available`

**Açıklama:** Belirli bir tarihte uygun antrenörleri LINQ sorguları ile filtreler. Meşgul antrenörleri hariç tutar ve opsiyonel olarak hizmet ID'sine göre filtreler.

**Query Parametreleri:**
- `dateTime` (zorunlu): Randevu tarihi ve saati (ISO 8601 formatında, örn: `2024-01-15T10:00:00`)
- `serviceId` (opsiyonel): Hizmet ID'si ile filtreleme

**Örnek İstek:**
```bash
GET /api/trainers/available?dateTime=2024-01-15T10:00:00&serviceId=service-id-1
```

**Örnek Yanıt:**
```json
{
  "dateTime": "2024-01-15T10:00:00",
  "serviceId": "service-id-1",
  "count": 2,
  "trainers": [
    {
      "id": "trainer-id-1",
      "firstName": "Ahmet",
      "lastName": "Yılmaz",
      "email": "ahmet@example.com",
      "phone": "05551234567",
      "specialties": [...]
    }
  ]
}
```

**Kullanılan LINQ Sorguları:**
- `Where()` - Meşgul antrenörleri filtreleme
- `Select()` - Antrenör ID'lerini seçme
- `Distinct()` - Tekrarlanan ID'leri kaldırma
- `Any()` - Hizmet uzmanlığı kontrolü
- `Contains()` - Meşgul antrenör listesinde kontrol

#### Hizmete Göre Antrenörleri Getirme
**Endpoint:** `GET /api/trainers/by-service/{serviceId}`

**Açıklama:** Belirli bir hizmete göre antrenörleri LINQ sorgusu ile filtreler.

**Örnek İstek:**
```bash
GET /api/trainers/by-service/service-id-1
```

#### Antrenör Detayı
**Endpoint:** `GET /api/trainers/{id}`

**Açıklama:** Belirli bir antrenörün detaylarını getirir.

**Örnek İstek:**
```bash
GET /api/trainers/trainer-id-1
```

---

### 2. Appointments API (`/api/appointments`)

#### Üye Randevularını Getirme
**Endpoint:** `GET /api/appointments/member/{memberId?}`

**Açıklama:** Üye randevularını LINQ sorguları ile getirir (DateTime'a göre azalan sırada). Eğer `memberId` belirtilmezse, giriş yapmış kullanıcının randevuları getirilir.

**Query Parametreleri:**
- `memberId` (opsiyonel): Üye ID'si. Belirtilmezse giriş yapmış kullanıcının ID'si kullanılır.

**Örnek İstek:**
```bash
GET /api/appointments/member/user-id-123
```

veya giriş yapmış kullanıcı için:
```bash
GET /api/appointments/member
```

**Örnek Yanıt:**
```json
{
  "memberId": "user-id-123",
  "count": 3,
  "appointments": [
    {
      "id": "appointment-id-1",
      "memberId": "user-id-123",
      "trainerId": "trainer-id-1",
      "serviceId": "service-id-1",
      "dateTime": "2024-01-15T10:00:00",
      "status": "Pending",
      "member": {...},
      "trainer": {...},
      "service": {...}
    }
  ]
}
```

**Kullanılan LINQ Sorguları:**
- `Where()` - Üye ID'sine göre filtreleme
- `OrderByDescending()` - Tarihe göre azalan sıralama
- `Include()` - İlişkili verileri yükleme (Member, Trainer, Service)

#### Tüm Randevuları Getirme (Admin)
**Endpoint:** `GET /api/appointments`

**Açıklama:** Tüm randevuları LINQ sorgusu ile getirir (DateTime'a göre azalan sırada).

**Örnek İstek:**
```bash
GET /api/appointments
```

#### Randevu Detayı
**Endpoint:** `GET /api/appointments/{id}`

**Açıklama:** Belirli bir randevunun detaylarını getirir.

**Örnek İstek:**
```bash
GET /api/appointments/appointment-id-1
```

---

## LINQ Sorguları Kullanımı

Tüm API endpoint'leri Entity Framework Core üzerinden LINQ sorguları kullanır:

### TrainerService'te Kullanılan LINQ Metodları:
- `Where()` - Filtreleme
- `Select()` - Projeksiyon
- `OrderBy()` / `OrderByDescending()` - Sıralama
- `ToListAsync()` - Asenkron liste dönüşümü
- `FirstOrDefaultAsync()` - Tek kayıt getirme
- `Any()` - Varlık kontrolü
- `Contains()` - Liste içinde arama
- `Distinct()` - Tekrarları kaldırma
- `Include()` - İlişkili verileri yükleme

### AppointmentService'te Kullanılan LINQ Metodları:
- `Where()` - Üye ID'sine göre filtreleme
- `OrderByDescending()` - Tarihe göre azalan sıralama
- `Include()` - İlişkili verileri yükleme
- `AnyAsync()` - Asenkron varlık kontrolü

## Test Etme

### cURL ile Test

**Tüm antrenörleri listeleme:**
```bash
curl -X GET "https://localhost:5001/api/trainers" -k
```

**Belirli tarihte uygun antrenörleri getirme:**
```bash
curl -X GET "https://localhost:5001/api/trainers/available?dateTime=2024-01-15T10:00:00" -k
```

**Üye randevularını getirme:**
```bash
curl -X GET "https://localhost:5001/api/appointments/member/user-id-123" -k
```

### Postman ile Test

1. Postman'i açın
2. Yeni bir request oluşturun
3. Method olarak `GET` seçin
4. URL'yi girin (örn: `https://localhost:5001/api/trainers`)
5. SSL certificate validation'ı kapatın (Settings → SSL certificate verification: OFF)
6. Send'e tıklayın

### Tarayıcı ile Test

Tarayıcıda şu URL'leri açabilirsiniz:
- `https://localhost:5001/api/trainers`
- `https://localhost:5001/api/trainers/available?dateTime=2024-01-15T10:00:00`

## Ödev Gereksinimleri Karşılanması

✅ **REST API Kullanımı:** Projenin en az bir bölümünde REST API kullanılarak veritabanı ile iletişim sağlanmaktadır.

✅ **LINQ Sorguları ile Filtreleme:** API üzerinden LINQ sorguları ile filtreleme en az bir modülde gerçekleştirilmektedir:
- ✅ Tüm antrenörleri listeleme (`GET /api/trainers`)
- ✅ Belirli bir tarihte uygun antrenörleri getirme (`GET /api/trainers/available`)
- ✅ Üye randevularını getirme (`GET /api/appointments/member/{memberId}`)

## Hata Yönetimi

Tüm endpoint'ler hata durumlarında uygun HTTP status kodları döner:
- `200 OK` - Başarılı
- `400 Bad Request` - Geçersiz parametre
- `404 Not Found` - Kayıt bulunamadı
- `500 Internal Server Error` - Sunucu hatası

Hata yanıtları JSON formatındadır:
```json
{
  "error": "Hata mesajı",
  "message": "Detaylı hata açıklaması"
}
```

