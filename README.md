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

## API

| Метод | Путь | Что делает |
|-------|------|------------|
| POST | `/api/users` | Создать гостя |
| GET | `/api/users/{id}` | Гость по id |
| GET | `/api/users/{userId}/bookings` | Брони гостя |
| POST | `/api/venues` | Создать площадку (места 1..N создаются автоматически) |
| GET | `/api/venues` | Список площадок |
| GET | `/api/venues/{id}` | Площадка по id |
| POST | `/api/events` | Создать мероприятие |
| GET | `/api/events` | Список мероприятий со свободными местами |
| GET | `/api/events/{id}` | Мероприятие по id |
| GET | `/api/events/{id}/seats` | Схема мест со статусами |
| DELETE | `/api/events/{id}` | Удалить мероприятие без броней |
| POST | `/api/bookings` | Забронировать места (`seatNumbers`) |
| GET | `/api/bookings/{id}` | Бронь по id |
| POST | `/api/bookings/{id}/pay` | Оплатить (заглушка), выдаются билеты |
| POST | `/api/bookings/{id}/cancel` | Отменить неоплаченную бронь |

Ошибки возвращаются в формате ProblemDetails: `400` — неверные данные или нарушено правило,
`404` — не найдено, `409` — место занято или конфликт данных.

Фоновая задача раз в минуту переводит неоплаченные брони старше 15 минут в `Expired`.

### Пример сценария в Swagger

1. `POST /api/users` → запомнить `id` гостя
2. `POST /api/venues` с `seatCount: 10` → запомнить `id` площадки
3. `POST /api/events` с `venueId` и датой в будущем → запомнить `id` мероприятия
4. `GET /api/events/{id}/seats` → все места `Available`
5. `POST /api/bookings` с `userId`, `eventId`, `seatNumbers: [1, 2]` → бронь `Pending`
6. `POST /api/bookings/{id}/pay` → бронь `Confirmed`, в ответе билеты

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
