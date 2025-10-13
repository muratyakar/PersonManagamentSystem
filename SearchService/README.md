# SearchService

Bu mikroservis, LeaveService ve LeaveService1'den gelen izin verilerini Elasticsearch'te saklar ve hızlı arama/filtreleme işlemleri sağlar.

## Özellikler

- **Elasticsearch Entegrasyonu**: NEST client kullanarak Elasticsearch ile entegrasyon
- **Full-Text Search**: İzin adresi, açıklama ve onay metni üzerinde arama
- **Filtreleme**: Personel ID, izin tipi, tarih aralığı ve veri kaynağına göre filtreleme
- **Sayfalama**: Büyük veri setleri için sayfalama desteği
- **Sıralama**: Çeşitli alanlara göre sıralama
- **CRUD İşlemleri**: İzin kayıtlarını ekleme, güncelleme, silme
- **Health Check**: Servis durumu kontrolü
- **API Gateway Entegrasyonu**: Ocelot API Gateway üzerinden erişim

## API Endpoints

### Arama İşlemleri

#### POST /api/search/search
Arama isteği gönderir.

**Request Body:**
```json
{
  "query": "istanbul",
  "personelId": 123,
  "izinTipi": 1,
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-12-31T23:59:59Z",
  "dataSource": "all",
  "page": 1,
  "pageSize": 10,
  "sortBy": "IzinBasZamani",
  "sortOrder": "desc"
}
```

#### GET /api/search/search
Query parametreleri ile arama yapar.

**Query Parameters:**
- `query`: Arama metni
- `personelId`: Personel ID
- `izinTipi`: İzin tipi
- `startDate`: Başlangıç tarihi
- `endDate`: Bitiş tarihi
- `dataSource`: Veri kaynağı (sql, mongo, all)
- `page`: Sayfa numarası
- `pageSize`: Sayfa boyutu
- `sortBy`: Sıralama alanı
- `sortOrder`: Sıralama yönü (asc, desc)

### İndeks İşlemleri

#### POST /api/search/index/create
Elasticsearch indeksini oluşturur.

#### DELETE /api/search/index
Elasticsearch indeksini siler.

#### POST /api/search/index/leave
Yeni izin kaydını indekse ekler.

#### PUT /api/search/index/leave
İzin kaydını günceller.

#### DELETE /api/search/index/leave/{id}
İzin kaydını siler.

### İstatistikler

#### GET /api/search/stats
Toplam kayıt sayısını döner.

#### GET /api/search/health
Servis durumunu kontrol eder.

## Konfigürasyon

### appsettings.json
```json
{
  "Elasticsearch": {
    "Url": "http://localhost:9200"
  }
}
```

## Kurulum

1. Elasticsearch'i çalıştırın (varsayılan: http://localhost:9200)
2. Projeyi build edin: `dotnet build`
3. Projeyi çalıştırın: `dotnet run`
4. Swagger UI'a erişin: http://localhost:5260/swagger

## API Gateway Entegrasyonu

Bu servis API Gateway üzerinden `/search` prefix'i ile erişilebilir:

- **API Gateway URL**: http://localhost:5078
- **SearchService Route**: `/search/{everything}`
- **Tam URL Örnekleri**:
  - `http://localhost:5078/search/api/search/search`
  - `http://localhost:5078/search/api/search/health`
  - `http://localhost:5078/search/api/search/stats`

## Kullanım Örnekleri

### Basit Arama (API Gateway üzerinden)
```bash
curl -X GET "http://localhost:5078/search/api/search/search?query=istanbul&page=1&pageSize=10"
```

### Personel Bazlı Arama (API Gateway üzerinden)
```bash
curl -X GET "http://localhost:5078/search/api/search/search?personelId=123&dataSource=sql"
```

### Tarih Aralığı Arama (API Gateway üzerinden)
```bash
curl -X GET "http://localhost:5078/search/api/search/search?startDate=2024-01-01&endDate=2024-12-31"
```

### İzin Kaydı Ekleme (API Gateway üzerinden)
```bash
curl -X POST "http://localhost:5078/search/api/search/index/leave" \
  -H "Content-Type: application/json" \
  -d '{
    "id": "1",
    "personelInd": 123,
    "izinBasZamani": "2024-01-15T00:00:00Z",
    "izinTipi": 1,
    "dataSource": "sql"
  }'
```

### Health Check (API Gateway üzerinden)
```bash
curl -X GET "http://localhost:5078/search/api/search/health"
```

## Veri Modeli

### LeaveSearchModel
```csharp
public class LeaveSearchModel
{
    public string Id { get; set; }
    public int? PersonelInd { get; set; }
    public DateTime IzinBasZamani { get; set; }
    public int IzinTipi { get; set; }
    public string? IzinAdresi { get; set; }
    public string? DigerAciklama { get; set; }
    public string DataSource { get; set; } // "sql" veya "mongo"
    public DateTime IndexedAt { get; set; }
    // ... diğer alanlar
}
```

## Entegrasyon

Bu servis, LeaveService ve LeaveService1'den gelen verileri Elasticsearch'te saklar. Her iki serviste de bir izin kaydı eklendiğinde/güncellendiğinde/silindiğinde, bu servise de aynı işlem yapılmalıdır.

### Örnek Entegrasyon Kodu (API Gateway üzerinden)
```csharp
// LeaveService veya LeaveService1'de
public async Task<IActionResult> CreateLeave([FromBody] LeaveRequest request)
{
    // Ana veritabanına kaydet
    var leave = new Leave { /* ... */ };
    _context.Leaves.Add(leave);
    await _context.SaveChangesAsync();

    // Elasticsearch'e de kaydet (API Gateway üzerinden)
    var searchModel = new LeaveSearchModel
    {
        Id = leave.Id.ToString(),
        PersonelInd = leave.PersonelInd,
        IzinBasZamani = leave.IzinBasZamani,
        IzinTipi = leave.IzinTipi,
        DataSource = "sql", // veya "mongo"
        IndexedAt = DateTime.UtcNow
    };

    // API Gateway üzerinden çağrı
    await _httpClient.PostAsJsonAsync("http://localhost:5078/search/api/search/index/leave", searchModel);

    return Ok(leave);
}
```

## Mikroservis Portları

- **API Gateway**: http://localhost:5078
- **LeaveService (SQL)**: http://localhost:5258
- **LeaveService1 (MongoDB)**: http://localhost:5259
- **SearchService**: http://localhost:5260

## Performans

- Elasticsearch sayesinde büyük veri setlerinde hızlı arama
- Full-text search ile esnek arama imkanı
- Sayfalama ile bellek kullanımını optimize etme
- Filtreleme ile gereksiz veri transferini önleme
- API Gateway ile merkezi yönetim ve rate limiting
