# SearchService Entegrasyon Rehberi

## 🎯 Genel Bakış

Bu rehber, SearchService'in LeaveService ve LeaveService1 ile nasıl entegre edileceğini ve API Gateway üzerinden nasıl kullanılacağını açıklar.

## 📋 Gereksinimler

### 1. Elasticsearch
- Elasticsearch 7.x veya üzeri çalışır durumda olmalı
- Varsayılan URL: `http://localhost:9200`

### 2. Mikroservisler
- **API Gateway**: http://localhost:5078
- **LeaveService (SQL)**: http://localhost:5258
- **LeaveService1 (MongoDB)**: http://localhost:5259
- **SearchService**: http://localhost:5260

## 🚀 Kurulum Adımları

### 1. Elasticsearch Kurulumu
```bash
# Docker ile Elasticsearch
docker run -d --name elasticsearch -p 9200:9200 -p 9300:9300 -e "discovery.type=single-node" elasticsearch:7.17.5

# Veya Elasticsearch'i manuel olarak kurun
```

### 2. Servisleri Başlatma
```bash
# 1. API Gateway'i başlat
cd ApiGatewayService
dotnet run

# 2. LeaveService'i başlat (SQL)
cd LeaveService/LeaveService
dotnet run

# 3. LeaveService1'i başlat (MongoDB)
cd IZIN2/LeaveService1
dotnet run

# 4. SearchService'i başlat
cd SearchService/SearchService
dotnet run
```

## 🔗 API Gateway Route'ları

### Mevcut Route'lar
```json
{
  "leave": "http://localhost:5258",      // LeaveService (SQL)
  "leave1": "http://localhost:5259",     // LeaveService1 (MongoDB)
  "search": "http://localhost:5260"      // SearchService
}
```

### Kullanım Örnekleri
```bash
# LeaveService üzerinden izin oluştur
curl -X POST "http://localhost:5078/leave/api/leave" \
  -H "Content-Type: application/json" \
  -d '{"personeInd": 123, "izinTipi": 1, "izinBasZamani": "2024-01-15T00:00:00Z"}'

# LeaveService1 üzerinden izin oluştur
curl -X POST "http://localhost:5078/leave1/api/leave" \
  -H "Content-Type: application/json" \
  -d '{"personeInd": 456, "izinTipi": 2, "izinBasZamani": "2024-01-16T00:00:00Z"}'

# SearchService üzerinden arama yap
curl -X GET "http://localhost:5078/search/api/search/search?query=istanbul"
```

## 🔄 Otomatik Entegrasyon

### LeaveService (SQL) Entegrasyonu
LeaveService'te bir izin kaydı oluşturulduğunda:
1. SQL veritabanına kaydedilir
2. Otomatik olarak SearchService'e gönderilir
3. Elasticsearch'e indekslenir
4. `DataSource: "sql"` olarak işaretlenir

### LeaveService1 (MongoDB) Entegrasyonu
LeaveService1'de bir izin kaydı oluşturulduğunda:
1. MongoDB'ye kaydedilir
2. Otomatik olarak SearchService'e gönderilir
3. Elasticsearch'e indekslenir
4. `DataSource: "mongo"` olarak işaretlenir

## 🔍 Arama Özellikleri

### 1. Full-Text Search
```bash
# İzin adresi, açıklama ve onay metni üzerinde arama
curl -X GET "http://localhost:5078/search/api/search/search?query=istanbul"
```

### 2. Filtreleme
```bash
# Personel ID'ye göre filtrele
curl -X GET "http://localhost:5078/search/api/search/search?personelId=123"

# İzin tipine göre filtrele
curl -X GET "http://localhost:5078/search/api/search/search?izinTipi=1"

# Tarih aralığına göre filtrele
curl -X GET "http://localhost:5078/search/api/search/search?startDate=2024-01-01&endDate=2024-12-31"

# Veri kaynağına göre filtrele
curl -X GET "http://localhost:5078/search/api/search/search?dataSource=sql"
curl -X GET "http://localhost:5078/search/api/search/search?dataSource=mongo"
```

### 3. Sayfalama ve Sıralama
```bash
# Sayfalama
curl -X GET "http://localhost:5078/search/api/search/search?page=1&pageSize=10"

# Sıralama
curl -X GET "http://localhost:5078/search/api/search/search?sortBy=IzinBasZamani&sortOrder=desc"
```

## 📊 İstatistikler ve Monitoring

### Health Check
```bash
curl -X GET "http://localhost:5078/search/api/search/health"
```

### İstatistikler
```bash
curl -X GET "http://localhost:5078/search/api/search/stats"
```

## 🛠️ Geliştirme ve Test

### 1. Swagger UI
- **API Gateway**: http://localhost:5078/swagger
- **LeaveService**: http://localhost:5258/swagger
- **LeaveService1**: http://localhost:5259/swagger
- **SearchService**: http://localhost:5260/swagger

### 2. Test Senaryoları
```bash
# 1. Elasticsearch indeksini oluştur
curl -X POST "http://localhost:5078/search/api/search/index/create"

# 2. Test verisi ekle
curl -X POST "http://localhost:5078/search/api/search/index/leave" \
  -H "Content-Type: application/json" \
  -d '{
    "id": "test-1",
    "personelInd": 123,
    "izinBasZamani": "2024-01-15T00:00:00Z",
    "izinTipi": 1,
    "dataSource": "sql"
  }'

# 3. Arama testi
curl -X GET "http://localhost:5078/search/api/search/search?query=test"

# 4. İstatistikleri kontrol et
curl -X GET "http://localhost:5078/search/api/search/stats"
```

## 🔧 Sorun Giderme

### 1. Elasticsearch Bağlantı Hatası
```bash
# Elasticsearch durumunu kontrol et
curl -X GET "http://localhost:9200/_cluster/health"
```

### 2. API Gateway Route Hatası
```bash
# API Gateway loglarını kontrol et
# Ocelot.json dosyasındaki route'ları doğrula
```

### 3. Port Çakışması
```bash
# Kullanılan portları kontrol et
netstat -ano | findstr :5258
netstat -ano | findstr :5259
netstat -ano | findstr :5260
netstat -ano | findstr :5078
```

## 📈 Performans Optimizasyonu

### 1. Elasticsearch Ayarları
- Index sharding ve replication ayarları
- Bulk insert kullanımı
- Query optimization

### 2. Caching
- Redis cache kullanımı
- Elasticsearch query cache
- API Gateway response caching

### 3. Monitoring
- Elasticsearch cluster health
- API response times
- Error rates

## 🎯 Sonraki Adımlar

1. **Production Deployment**
   - Elasticsearch cluster kurulumu
   - Load balancer konfigürasyonu
   - SSL/TLS sertifikaları

2. **Gelişmiş Özellikler**
   - Real-time search
   - Aggregation queries
   - Analytics dashboard

3. **Güvenlik**
   - Authentication/Authorization
   - API key management
   - Rate limiting

4. **Monitoring ve Logging**
   - ELK stack entegrasyonu
   - Application insights
   - Performance monitoring
