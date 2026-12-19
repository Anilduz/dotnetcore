# .NET Web API learning path

[![CI](https://github.com/Anilduz/dotnetcore/actions/workflows/ci.yml/badge.svg)](https://github.com/Anilduz/dotnetcore/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)

Five small projects I built while learning ASP.NET Core Web API, in the order I built them. Each step adds one idea on top of the previous one. All of them now target .NET 10 and build in one solution.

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
