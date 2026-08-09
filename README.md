# CurrencyWidget

Красивый WinUI 3 виджет курсов валют для Windows. Живёт прямо на рабочем столе, показывает актуальные курсы к гривне, аккуратно подсвечивает движение вверх или вниз и не пытается быть огромным финансовым комбайном. Просто маленькая, чистая вещь, которая всегда под рукой.

![Platform](https://img.shields.io/badge/platform-Windows-0078D4)
![UI](https://img.shields.io/badge/UI-WinUI%203-5C2D91)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

## Что умеет

- Показывает курсы валют в UAH.
- Поддерживает несколько валют и окно выбора списка.
- Показывает тренд курса: вверх, вниз или без изменений.
- Использует Monobank для рыночного курса и НБУ для официальной истории/тренда.
- Обновляется автоматически каждые 5 минут.
- Есть ручное обновление одной кнопкой.
- Поддерживает автозапуск вместе с Windows.
- Запоминает позицию и размер окна.
- Может быть закреплённым или перетаскиваемым.
- Имеет три режима фона: прозрачный, акриловый и тёмный.

## Внешний вид

Виджет спроектирован как небольшой desktop overlay:

- компактная карточка без лишнего шума;
- SVG-флаги валют;
- мягкие цвета для текста;
- зелёный/красный акцент для тренда;
- аккуратные hover-состояния для кнопок;
- прозрачный и acrylic режимы для красивой посадки поверх обоев.

## Источники данных

CurrencyWidget использует два источника:

- **Monobank API** — текущий рыночный курс покупки/продажи.
- **НБУ API** — официальный курс и история, по которой считается направление движения.

Если Monobank временно отдаёт ошибку или rate limit, виджет старается не падать в ошибку целиком и использует доступные fallback-данные.

## Режимы фона

### Transparent

Полупрозрачный overlay-режим для рабочего стола. Он оставляет виджет читаемым, но не превращает его в тяжёлую непрозрачную плитку.

### Acrylic

Акриловый режим на базе WinUI/Windows App SDK `DesktopAcrylicBackdrop`. Даёт более стеклянный, системный эффект.

### Dark

Плотный тёмный режим для максимальной читаемости.

Подробности реализации лежат в [docs/TRANSPARENCY.md](docs/TRANSPARENCY.md).

## Сборка

Требования:

- Windows 10 1809+ или Windows 11.
- .NET 10 SDK.
- Visual Studio 2026/Build Tools с поддержкой Windows App SDK, либо совместимый MSBuild toolchain.

Сборка:

```powershell
dotnet build CurrencyWidget.WinUI.csproj -p:Platform=x64 -c Release
```

Публикация:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\publish.ps1 -Platform x64 -Configuration Release
```

После публикации приложение появится здесь:

```text
publish\CurrencyWidget.WinUI.exe
```

## Тесты

```powershell
dotnet test tests\CurrencyWidget.Tests\CurrencyWidget.Tests.csproj -p:Platform=x64 -c Release
```

## Структура проекта

```text
src/
  App/                    запуск приложения и сервисы
  Application/            бизнес-сервисы и абстракции
  Domain/                 настройки, валюты, модели курсов
  Infrastructure/         API-клиенты, настройки, логирование
  Platform/Windows/       Win32/AppWindow интеграция
  Presentation/           WinUI views, controls, theme

tests/
  CurrencyWidget.Tests/   unit-тесты

docs/
  TRANSPARENCY.md         заметки по прозрачности и acrylic
```

## Настройки

Пользовательские настройки хранятся в:

```text
%APPDATA%\CurrencyWidget\settings.json
```

Логи приложения:

```text
%APPDATA%\CurrencyWidget\winui-crash.log
```

## Технические заметки

- UI написан на WinUI 3.
- Окно настроено как borderless desktop widget через `AppWindow` и Win32 window styles.
- Тренд курса хранится отдельно от текущего отображаемого курса.
- Обновление курсов защищено от параллельных запусков таймера.
- При выгрузке страницы таймер останавливается, а активные запросы отменяются.

## Roadmap

- Добавить скриншоты в README.
- Добавить релизы с готовыми `.zip`/installer artifacts.
- Добавить настройку интервала обновления.
- Добавить выбор источника курса.
- Добавить больше визуальных preset-режимов.

## License

MIT
