# Лабораторные работы 3–4

## ЛР3. Семантический анализ и собственные анализаторы

В проект `CooperativeProcurement.Analyzers` добавлены:

- `Analyzers/AnalysisMode.cs` — режимы `Syntactic` и `Semantic`;
- `Analyzers/MethodCommentAnalyzer.cs` — правило `CP001` категории `Documentation`, проверяющее XML-комментарии у доступных извне методов и пропускающее `private` и `override`;
- `Analyzers/CustomAnalyzer.cs` — правило `CP003`, обнаруживающее методы `async void`.

В `Program.cs` добавлен выбор режима и запуск анализаторов для каждой компиляции проекта. Синтаксический режим проверяет XML trivia и наличие `summary`; семантический получает символ через `SemanticModel.GetDeclaredSymbol()` и проверяет документацию через `GetDocumentationCommentXml()`.

Запуск из корня решения:

```bash
dotnet restore
dotnet run --project CooperativeProcurement.Analyzers
```

При запуске выбрать `1` для синтаксического или `2` для семантического режима.

## ЛР4. Статический анализ кода

В проекты `Core`, `Infrastructure` и `WebAPI` добавлены пакеты `StyleCop.Analyzers` и `SonarAnalyzer.CSharp`. В корне решения добавлен `.editorconfig` с настройками отступов, именования, `this.` для полей и уровнями диагностик StyleCop/Sonar.

В файлы проектов добавлены настройки:

- `TreatWarningsAsErrors`;
- `EnforceCodeStyleInBuild`;
- `AnalysisLevel=latest`;
- `AnalysisMode=AllEnabledByDefault`.

Проверка:

```bash
dotnet restore
dotnet build CooperativeProcurement.sln
```

Для автоматического исправления однозначных правил форматирования:

```bash
dotnet format CooperativeProcurement.sln
```

Затем повторить сборку и проверить список предупреждений.

## Важно о проверке

В текущей среде отсутствует .NET SDK (`dotnet` не найден), поэтому фактические `restore`, `build`, `dotnet format` и запуск анализатора здесь выполнить не удалось. Перед сдачей необходимо выполнить команды выше в Visual Studio или среде с .NET 8 SDK, устранить оставшиеся предупреждения и приложить реальные скриншоты вывода обоих режимов ЛР3 и списка ошибок/результата сборки ЛР4. Скриншоты в отчете не подменены макетами.
