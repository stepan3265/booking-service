# Booking Service

Сервис бронирования мест на мероприятия. Бэкенд на ASP.NET Core (.NET 10), PostgreSQL, EF Core.

## Структура

```
src/
  BookingService.Domain/          сущности и бизнес-правила (без зависимостей)
  BookingService.Application/     сценарии использования (бронь, оплата, отмена)
  BookingService.Infrastructure/  EF Core, PostgreSQL, миграции
  BookingService.Api/             Web API, Swagger
tests/
  BookingService.Tests/           xUnit-тесты
```

## Доменная модель

| Сущность    | Что это |
|-------------|---------|
| User        | Гость, который бронирует места |
| Venue       | Площадка |
| Seat        | Физическое место на площадке (номер) |
| Event       | Мероприятие на площадке, одна цена на все места |
| EventSeat   | Место на конкретном мероприятии: Available / Reserved / Sold |
| Booking     | Бронь: Pending → Confirmed / Cancelled / Expired |
| Ticket      | Билет на место, выдаётся после оплаты |

Бронь держит места 15 минут. Если её не оплатили, она переходит в `Expired`, места освобождаются.
Двойная бронь одного места исключается оптимистичной блокировкой (колонка `xmin` в PostgreSQL).

## Запуск локально

Нужны .NET 10 SDK и Docker.

```bash
docker compose up -d                 # PostgreSQL на localhost:5432
dotnet tool restore                  # ставит dotnet-ef
dotnet ef database update -p src/BookingService.Infrastructure -s src/BookingService.Api
dotnet run --project src/BookingService.Api
```

Swagger: `https://localhost:<порт>/swagger`

## Тесты

```bash
dotnet test
```
