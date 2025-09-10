
# Student Automation System

## Proje Açıklaması
Bu proje, stajyer adayların temel CRUD işlemleri, kullanıcı yönetimi ve basit raporlama içeren bir öğrenci otomasyon sistemi geliştirmesini amaçlar. Backend .NET 9 ve PostgreSQL, frontend ise Blazor WebAssembly ile hazırlanmıştır.

## Kurulum ve Çalıştırma

### Backend
1. `cd Backend`
2. `dotnet restore`
3. `dotnet ef database update` (veritabanı bağlantı ayarlarını yapınız)
4. `dotnet run`

### Frontend
1. `cd Frontend`
2. `dotnet run`

### Docker (opsiyonel)
- `docker-compose up` ile backend ve veritabanını başlatabilirsiniz.

## Test Kullanıcıları
- Admin: admin@test.com / Admin123!
- Öğretmen: teacher@test.com / Teacher123!
- Öğrenci: student@test.com / Student123!

## Bonuslar
- Swagger/OpenAPI
- Docker Compose
- Unit Test (örnek endpoint)
- Şifre hashleme

## Yapılan Bonuslar
- [x] Swagger/OpenAPI
- [x] Docker Compose
- [x] Unit Test
- [x] Şifre hashleme

## Notlar
- Parolalar hashlenmektedir.
- Kodlar clean code prensiplerine uygundur.
- Geliştirici dokümantasyonu ve kod içi açıklamalar eklenmiştir.
