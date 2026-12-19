# .NET Web API learning path

[![CI](https://github.com/Anilduz/dotnetcore/actions/workflows/ci.yml/badge.svg)](https://github.com/Anilduz/dotnetcore/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)

Five small projects I built while learning ASP.NET Core Web API, in the order I built them. Each step adds one idea on top of the previous one. All of them now target .NET 10 and build in one solution.

🇹🇷 [Türkçe açıklama](#türkçe)

| Step | Project | What it covers |
|---|---|---|
| 01 | [HelloSwagger](src/01-HelloSwagger) | First Web API, controllers, Swagger UI |
| 02 | [BookStoreCrud](src/02-BookStoreCrud) | CRUD endpoints over an in-memory list, `Startup` style hosting |
| 03 | [BookStoreCqrs](src/03-BookStoreCqrs) | EF Core InMemory, seed data, command/query classes, view models instead of entities |
| 04 | [LinqPractices](src/04-LinqPractices) | Console app: `Where`, `First`/`Single`, `OrderBy`, projection, `Any` against EF Core |
| 05 | [ECommerceWebApi](src/05-ECommerceWebApi) | Products and categories with relations, `Include`, create/read endpoints, 404/400 handling |

## Run

```bash
dotnet build
dotnet run --project src/05-ECommerceWebApi
# open /swagger
```

```bash
curl http://localhost:5000/products
curl http://localhost:5000/products/1
curl -X POST http://localhost:5000/products -H "content-type: application/json" \
  -d '{"name":"Pixel 9","categoryId":2,"price":30000,"publishDate":"2024-08-01"}'
```

All data lives in memory and is reseeded on start. Names in the seed data are fictional.

## Where this went next

- [ECommerceApi](https://github.com/Anilduz/ECommerceApi): the same domain with tests and a cleaner structure
- [OutboxKit](https://github.com/Anilduz/OutboxKit), [EdgeGate](https://github.com/Anilduz/EdgeGate): production-style patterns

## Türkçe

Bu repo, ASP.NET Core Web API öğrenirken yaptığım beş küçük projeyi yaptığım sırayla bir araya getiriyor. Her adım bir öncekinin üzerine tek bir yeni fikir ekliyor. Hepsi artık .NET 10'u hedefliyor ve tek bir solution içinde derleniyor.

1. **HelloSwagger**: İlk Web API, controller'lar ve Swagger UI.
2. **BookStoreCrud**: Bellek içi liste üzerinde CRUD endpoint'leri, `Startup` tarzı hosting.
3. **BookStoreCqrs**: EF Core InMemory, seed verisi, command/query sınıfları, entity yerine view model kullanımı.
4. **LinqPractices**: EF Core üzerinde `Where`, `First`/`Single`, `OrderBy`, projection ve `Any` alıştırmaları yapan konsol uygulaması.
5. **ECommerceWebApi**: İlişkili ürün ve kategoriler, `Include`, oluşturma/okuma endpoint'leri, 404/400 yönetimi.

### Çalıştırma

```bash
dotnet build
dotnet run --project src/05-ECommerceWebApi
# /swagger adresini açın
```

Tüm veriler bellekte tutulur ve her açılışta yeniden yüklenir. Seed verisindeki isimler hayalidir.

### Sonrası

Aynı alanın testli ve daha temiz bir versiyonu için [ECommerceApi](https://github.com/Anilduz/ECommerceApi), production tarzı desenler için [OutboxKit](https://github.com/Anilduz/OutboxKit) ve [EdgeGate](https://github.com/Anilduz/EdgeGate) repolarına bakabilirsiniz.
