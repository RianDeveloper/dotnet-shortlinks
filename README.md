# ShortLinks

REST API для сокращения ссылок с учётом переходов и статистикой. Слои: Domain, Application, Infrastructure, Api.

## Стек

- .NET 8, ASP.NET Core Minimal APIs
- EF Core 8, SQLite
- xUnit, `WebApplicationFactory`
- Swagger в среде Development

## Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Запуск локально

```bash
dotnet restore
dotnet build
```

API (по умолчанию см. `launchSettings.json`):

```bash
dotnet run --project src/ShortLinks.Api
```

В Development при старте применяются миграции EF Core; файл БД SQLite создаётся рядом с рабочей директорией (см. `ConnectionStrings:Default` в `appsettings.json`).

## Конфигурация

| Ключ | Назначение |
|------|------------|
| `ConnectionStrings:Default` | Строка подключения SQLite |
| `App:PublicBaseUrl` | Базовый URL для полной короткой ссылки в ответе `POST /links` |
| `App:CodeLength` | Длина случайного кода (ограничивается 7–12) |
| `App:MaxCreateAttempts` | Попыток генерации уникального кода при коллизии |

## HTTP API

| Метод | Путь | Описание |
|--------|------|----------|
| `POST` | `/links` | Тело: `{ "targetUrl": "https://..." }`. Ответ: код и короткий URL |
| `GET` | `/{code}` | Редирект 302 на целевой URL; неизвестный код — 404 |
| `GET` | `/links/{code}/stats` | Переходы, дата создания, целевой URL |

Ошибки возвращаются в формате [Problem Details](https://www.rfc-editor.org/rfc/rfc7807) (JSON).

## Тесты

```bash
dotnet test
```

## Docker

Сборка и запуск (порт `8080`, см. `Dockerfile`):

```bash
docker build -t shortlinks .
docker run --rm -p 8080:8080 shortlinks
```

Переменные окружения в образе задают среду Development и базовый URL для ответов API; при необходимости переопределите `App__PublicBaseUrl` и строку подключения.
