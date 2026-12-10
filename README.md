# ClockLab — лабораторная работа №2

Небольшое приложение на **.NET MAUI 10** для Windows.

## Что реализовано

- Аналоговые часы показывают системное время компьютера с точностью до секунды.
- Секундомер: старт, пауза и сброс; отображение `минуты:секунды:сотые`.
- Циферблат и цифры секундомера рисуются графическими примитивами через `GraphicsView` и `ICanvas`.
- Часы вынесены в отдельный переиспользуемый компонент `ClockControl`.
- Секундомер вынесен в `StopwatchControl`.
- GitHub Actions собирает приложение только для Windows x64.

## Открытие в Visual Studio

1. Установить Visual Studio 2026 и рабочую нагрузку **.NET Multi-platform App UI development**.
2. Открыть `ClockLab.sln`.
3. Выбрать `Debug` и `Windows Machine`.
4. Запустить через `F5` или `Ctrl+F5`.

Проверить установку MAUI workload можно в терминале:

```powershell
dotnet workload list
```

Для установки Windows workload через SDK 10:

```powershell
dotnet workload install maui-windows
```

## Сборка для GitHub

Workflow находится в `.github/workflows/windows-build.yml`.

При push в ветку `main` GitHub Actions:

1. Устанавливает .NET 10 SDK.
2. Устанавливает MAUI Windows workload.
3. Публикует приложение для Windows x64.
4. Создаёт ZIP и сохраняет его как Artifact.

При push тега вида `v1.0` workflow также прикрепляет ZIP к GitHub Release.

## Структура

- `MainPage.xaml` — интерфейс.
- `MainPage.xaml.cs` — кнопки и логика секундомера.
- `ClockControl.cs` — компонент аналоговых часов и их отрисовка.
- `StopwatchControl.cs` — компонент секундомера и графическая отрисовка цифр.
- `MauiProgram.cs`, `App.xaml` — запуск MAUI.
- `Platforms/Windows` — стандартная точка входа Windows.

В проекте нет сторонних NuGet-библиотек и MVVM-архитектуры.


## Универсальный компонент секундомера

`StopwatchControl` не формирует время самостоятельно. Он получает готовую строку через публичное свойство `Value`:

```csharp
StopwatchDisplay.Value = "12:34:56";
```

Компонент перебирает символы строки и рисует цифры и двоеточия. Количество символов заранее не задано: ширина и размер элементов автоматически рассчитываются по длине строки и доступной области. Например, можно передать `"12:34"`, `"12:34:56"` или `"123:45:67"`. Формат секундомера формируется отдельно в `MainPage.xaml.cs`.
