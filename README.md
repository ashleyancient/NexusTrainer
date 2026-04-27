# NEXUS TRAINER

Профессиональный игровой трейнер на WPF / .NET 8 с интерфейсом в стиле киберпанк/HUD.

## Возможности

- **Подключение к процессам** — ReadProcessMemory / WriteProcessMemory / VirtualProtectEx через P/Invoke
- **Читы** — 5 категорий (Персонаж / Ресурсы / Скорость / Предметы / Мир), включение, заморозка, применение, адреса
- **Оверлей** — TopMost прозрачное click-through окно, настройка позиции, прозрачности, шрифта
- **Глобальные хоткеи** — RegisterHotKey + WM_HOTKEY, запись комбинаций, визуализация конфликтов
- **Профили** — JSON-файлы в `%AppData%/NexusTrainer/Profiles/`, импорт/экспорт
- **Журнал** — цветные строки, фильтры, поиск, экспорт в .txt
- **Stealth-режим**, кастомный ToggleSwitch, Toast-уведомления, SplashScreen
- **Memory Scanner** — поиск значений в памяти (демо-реализация)
- **Демо-данные** — 5 игр: Witcher 3, GTA V, Dark Souls III, Fallout 4, Minecraft

## Архитектура

- **MVVM** строго (CommunityToolkit.Mvvm)
- **DI** через `Microsoft.Extensions.DependencyInjection`
- **JSON**: `Newtonsoft.Json`

### Структура

```
App.xaml(.cs)            — точка входа + DI контейнер
Resources/               — Colors, Buttons, Inputs, Animations, Scrollbars, Converters
Helpers/                 — NativeMethods (P/Invoke), RelayCommand, ValueConverters
Models/                  — CheatItem, GameProfile, HotkeyBinding, LogEntry, ...
Services/                — Memory / Hotkey / ProcessScanner / Overlay / Profile / Log / Notification / DemoData
ViewModels/              — MainVM + 7 вкладок + Connection / Cheats / ...
Views/                   — MainWindow, SplashScreen, OverlayWindow, MemoryScannerWindow + 7 UserControls + Dialogs
Controls/                — ToggleSwitch (custom control)
Themes/Generic.xaml      — стиль custom control
```

## Требования

- **Windows 10 / 11**
- **.NET 8 SDK** + Windows Desktop SDK
- Visual Studio 2022 (17.8+) или `dotnet` CLI

> WPF — Windows-only. На Linux/macOS проект не соберётся.

## Сборка

```powershell
cd NexusTrainer
dotnet restore
dotnet build -c Release
dotnet run
```

Или откройте `NexusTrainer.sln` в Visual Studio и нажмите F5.

## Важно

Трейнер предназначен **только для офлайн одиночных игр**. Не используйте в онлайн-играх — риск бана и нарушения EULA. Демо-адреса в профилях условные и не будут работать на реальной игре без актуального сканирования памяти.

## Лицензия

Образовательный пример. Используйте на свой страх и риск.
