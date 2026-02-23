# Adesso World League – Kura Çekimi API

Adesso World League için **32 takımın** (8 ülke × 4 takım) gruplara yerleştirildiği kura çekimi **Web API** projesidir.

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Framework | .NET 8 / ASP.NET Core |
| Mimari | Clean Architecture (4 katman) |
| ORM | Entity Framework Core 8 |
| Veritabanı | SQLite |
| Test | xUnit · FluentAssertions · Moq |
| Containerization | Docker (multi-stage, Alpine, non-root) |
| Orkestrasyon | Kubernetes (Deployment, PVC, Service, Ingress) |

## Proje Yapısı (Clean Architecture)

```
src/
├── Adesso.LeagueDraw.Api/            # Web API – endpoint, DI, health check
├── Adesso.LeagueDraw.Application/    # Use case'ler, DTO'lar, servis arayüzleri
├── Adesso.LeagueDraw.Domain/         # Entity'ler ve value object'ler
└── Adesso.LeagueDraw.Infrastructure/ # EF Core, DbContext, repository'ler, migration
tests/
├── Adesso.LeagueDraw.UnitTests/       # DrawService ve GroupName unit testleri
└── Adesso.LeagueDraw.IntegrationTests/# API endpoint integration testleri (WebApplicationFactory)
```

## İş Kuralları

- **Grup sayısı:** Yalnızca **4** veya **8** olabilir.
- **Her grupta aynı ülkeden en fazla 1 takım** bulunur.
- 4 grup seçildiğinde her grupta **8 takım** (8 ülke × 1), 8 grup seçildiğinde **4 takım** yer alır.
- Kura çekimini yapan kişinin adı/soyadı ve sonuçlar veritabanında saklanır.

## Kurulum ve Çalıştırma

```bash
dotnet restore
dotnet build
dotnet run --project src/Adesso.LeagueDraw.Api
```

API varsayılan olarak `http://localhost:5000` adresinde çalışır.

### Veritabanı

SQLite kullanılır. Uygulama ilk başlatıldığında veritabanı otomatik oluşturulur ve **seed data** (8 ülke, 32 takım) yüklenir. Ek bir migration komutu gerekmez.

## API Kullanımı

### Kura Çekimi

```http
POST /api/draw
Content-Type: application/json

{
  "groupCount": 8,
  "firstName": "Yasin",
  "lastName": "Gülgör"
}
```

**Başarılı Yanıt (200 OK):**

```json
{
  "groups": [
    {
      "groupName": "A",
      "teams": [
        { "name": "Adesso İstanbul" },
        { "name": "Adesso Berlin" },
        { "name": "Adesso Paris" },
        { "name": "Adesso Amsterdam" }
      ]
    },
    {
      "groupName": "B",
      "teams": [
        { "name": "Adesso Ankara" },
        { "name": "Adesso Frankfurt" },
        { "name": "Adesso Marsilya" },
        { "name": "Adesso Rotterdam" }
      ]
    }
  ]
}
```

**Hata Yanıtları:**

| Kod | Durum | Açıklama |
|-----|-------|----------|
| 400 | Bad Request | Geçersiz grup sayısı veya eksik ad/soyad |
| 500 | Internal Server Error | Beklenmeyen sunucu hatası |

### Health Check

```http
GET /health
```

`{"status":"healthy"}` yanıtı döner. Docker ve Kubernetes health probe'ları bu endpoint'i kullanır.

## Testler

```bash
dotnet test
```

| Proje | Kapsam |
|-------|--------|
| **UnitTests** | DrawService iş kuralları (validation, grup sayısı, aynı ülke kontrolü), GroupName value object |
| **IntegrationTests** | `WebApplicationFactory` ile gerçek HTTP istekleri, 200/400 durumları, camelCase JSON doğrulaması |

## Docker

```bash
docker compose up --build
```

- **Multi-stage build** (SDK → Alpine runtime) ile küçük image
- **Non-root** kullanıcı ile güvenli çalışma
- SQLite verisi `leaguedraw-data` Docker volume ile kalıcıdır
- Health check: `curl http://localhost:8080/health`

API `http://localhost:8080` adresinde erişilebilir.

## Kubernetes

```bash
kubectl apply -f k8s/
```

| Dosya | Açıklama |
|-------|----------|
| `namespace.yaml` | `adesso-leaguedraw` namespace |
| `configmap.yaml` | Loglama vb. uygulama ayarları |
| `deployment.yaml` | Deployment + PVC (SQLite verisi için) + liveness/readiness probe |
| `service.yaml` | ClusterIP Service (port 80 → 8080) |
| `ingress.yaml` | Opsiyonel; external erişim için (nginx ingress controller) |

Detaylar ve local cluster talimatları için bkz. [k8s/README.md](k8s/README.md).

## Mimari Notlar

- **Domain katmanı** hiçbir dış bağımlılığa sahip değildir (saf C#).
- **Application katmanı** yalnızca Domain'e bağımlıdır; interface'ler burada tanımlanır.
- **Infrastructure** katmanı EF Core, SQLite ve repository implementasyonlarını içerir.
- **API** katmanı DI container'ı kurar, validation yapar ve HTTP response'ları yönetir.
- Kura algoritması her ülkenin takımlarını karıştırır, ardından round-robin mantığıyla gruplara dağıtır. Her grupta aynı ülkeden en fazla bir takım olması garanti edilir.
