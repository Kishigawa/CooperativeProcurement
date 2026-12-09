# CooperativeProcurement

Учебная информационная система для учета закупочных заказов потребительского кооператива. Проект позволяет создавать заказы, хранить их в JSON, менять статус и получать общую сумму закупок.

## Авторы

Маслаков Святослав и Пестерев Даниил, группа ИС-61.

## Структура решения

- `CooperativeProcurement.Core` — доменные модели, интерфейс репозитория и сервис заказов.
- `CooperativeProcurement.Infrastructure` — реализация JSON-хранилища.
- `CooperativeProcurement.WebAPI` — REST API и внедрение зависимостей.
- `CooperativeProcurement.Analyzers` — анализ исходного кода с помощью Roslyn и пользовательские диагностические правила.
- `CooperativeProcurement.Tests` — модульные тесты xUnit.

Зависимости направлены к ядру: Infrastructure зависит от Core, WebAPI зависит от Core и Infrastructure. Core не зависит от внешних слоев.

## Требования

- .NET 8 SDK
- Git
- Docker Desktop для контейнеризации

## Сборка и запуск

```bash
dotnet restore CooperativeProcurement.sln
dotnet build CooperativeProcurement.sln --configuration Release
dotnet run --project CooperativeProcurement.WebAPI
```

В режиме Development Swagger доступен по адресу `/swagger`. Заказы сохраняются в `CooperativeProcurement.WebAPI/App_Data/orders.json`.

## API

| Метод | Маршрут | Назначение |
|---|---|---|
| GET | `/api/purchaseorders` | Получить все заказы |
| GET | `/api/purchaseorders/{id}` | Получить заказ по идентификатору |
| POST | `/api/purchaseorders` | Создать заказ |
| PUT | `/api/purchaseorders/{id}/status` | Изменить статус |
| DELETE | `/api/purchaseorders/{id}` | Удалить заказ |
| GET | `/api/purchaseorders/total` | Получить общую сумму |

## Анализ кода

```bash
dotnet run --project CooperativeProcurement.Analyzers -- CooperativeProcurement.sln
```

При запуске выбирается синтаксический или семантический режим проверки XML-документации. Анализатор также проверяет правило CP003 для методов `async void` и сохраняет сводные результаты в `analysis_results.json`.

## Тестирование

```bash
dotnet test CooperativeProcurement.sln --configuration Release
dotnet test CooperativeProcurement.Tests --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

Тесты используют xUnit, Moq и FluentAssertions. Репозиторий в тестах сервиса заменяется mock-объектом. Для HTML-отчета покрытия установите `dotnet tool install -g dotnet-reportgenerator-globaltool`, затем выполните:

```bash
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./TestResults/CoverageReport" -reporttypes:Html
```

## CI и Docker

GitHub Actions запускает восстановление пакетов, сборку, тесты и проверку форматирования при push и pull request в `main`.

```bash
docker build -t cooperativeprocurement:latest .
docker run -d -p 8080:8080 --name coop-api cooperativeprocurement:latest
```

Проверка API: `http://localhost:8080/swagger` при включенном Development окружении.

## История изменений

История локального репозитория содержит отдельные коммиты по этапам работ. Для отправки на GitHub добавьте удаленный адрес и выполните `git push -u origin main`. Ветка `fix/inspection-fixes` содержит отдельный этап исправлений после инспекции.
