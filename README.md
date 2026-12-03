# Разработка корпоративных приложений — FoodDelivery (.NET 10)

Сервис единой службы доставки еды из различных ресторанов.  
Вариант: **26**.

---

## Архитектура решения

| Проект | Назначение |
|---|---|
| `FoodDelivery.Domain` | Доменные сущности (`Category`, `Client`, `Restaurant`, `Dish`, `Order`, `OrderItem`) с разметкой EF Core (`food_delivery`), асинхронные контракты репозиториев (`IRepository`, `IOrderRepository`) и сидер данных `DataSeeder` |
| `FoodDelivery.Application.Contracts` | Контракты асинхронных CRUD- и аналитических сервисов (`IApplicationService`, `IAnalyticsService`), входные DTO с валидацией DataAnnotations и выходные DTO |
| `FoodDelivery.Application` | Прикладные асинхронные сервисы (`CategoryService`, `ClientService`, `RestaurantService`, `DishService`, `OrderService`, `AnalyticsService`) и конфигурация маппинга `Mapster` |
| `FoodDelivery.Infrastructure.InMemory` | Потокобезопасные асинхронные in-memory репозитории поверх `DataSeeder` |
| `FoodDelivery.Infrastructure.EfCore` | Слой персистентности на Entity Framework Core + MS SQL Server: `FoodDeliveryDbContext`, сидирование через `HasData`, EF Core-репозитории и миграции (`InitialCreate`) |
| `FoodDelivery.Api` | ASP.NET Core Web API контроллеры, глобальный обработчик ошибок (`ApiExceptionHandler` -> `ProblemDetails`), OpenAPI + Scalar, фоновый gRPC-клиент (`FoodDeliveryGrpcClient`), интеграция с Aspire и автоприменение миграций в `Development` |
| `FoodDelivery.Generator` | Библиотека генерации синтетических заказов на базе `Bogus` (`OrderGenerator`) с частью намеренно невалидных записей |
| `FoodDelivery.Generator.Grpc` | gRPC-сервер потоковой генерации заказов (`FoodDeliveryGrpcServer`, Server Streaming) |
| `aspire/FoodDelivery.AppHost` | Оркестратор `.NET Aspire`: контейнер MS SQL Server (порт `2433`, БД `food-delivery-db`), `FoodDelivery.Generator.Grpc` и `FoodDelivery.Api` |
| `aspire/FoodDelivery.ServiceDefaults` | Общие настройки Aspire: OpenTelemetry (логи, метрики, трассировка), HealthChecks (`/health`, `/alive`), Service Discovery и Resilience |
| `FoodDelivery.Tests` | Модульные тесты (xUnit v3) аналитических LINQ-запросов 1-й лабораторной работы |

---

## Связи между сущностями (схема `food_delivery`)

- `Order` (`orders`) ссылается на `Client` (`clients`), `Restaurant` (`restaurants`) и содержит коллекцию `OrderItem` (`order_items`)
- `OrderItem` (`order_items`) ссылается на `Order` (`orders`) и `Dish` (`dishes`)
- `Dish` (`dishes`) ссылается на `Category` (`categories`)
- Итоговая сумма заказа (`Order.TotalAmount`) вычисляется на основе цен блюд и количества (`[NotMapped]`)

---

## Аналитические запросы

1. Топ-5 ресторанов по количеству оформленных заказов (`GET /api/analytics/top-restaurants`)
2. Заказы с минимальным временем доставки (`GET /api/analytics/fastest-orders`)
3. Клиенты выбранного ресторана, упорядоченные по ФИО (`GET /api/analytics/restaurants/{restaurantId}/clients`)
4. Сводная статистика по категориям блюд за период (`GET /api/analytics/category-summary`)
5. Клиенты с наибольшей общей суммой заказов (`GET /api/analytics/top-spending-clients`)

---

## Сборка, тесты и запуск

```powershell
# Сборка всего решения
dotnet build FoodDelivery.slnx --configuration Release

# Запуск юнит-тестов
dotnet test FoodDelivery.slnx --configuration Release

# Запуск через .NET Aspire (MS SQL Server + FoodDelivery.Api)
dotnet run --project aspire/FoodDelivery.AppHost
```
