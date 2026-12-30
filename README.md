# Windows Console Screensaver

[Русская версия](#русская-версия)

A Windows x64 screensaver built with C# and Windows Forms. It draws a simulated
console with a blinking cursor. The prompt is static and cannot run commands.

## Download and run

Look for `WinTerminal-win-x64.zip` under [Releases](https://github.com/dpsmpx/Windows-Console-Screensaver/releases).
If there is no release yet, use the build instructions below. **Code → Download ZIP**
provides the source tree.

Extract the release and launch `WinTerminal.scr /s` on Windows. The new build
bundles .NET 10 in the executable. The greeting and username are fixed text.
Press a key, click, scroll or move the mouse more than three pixels to exit.

| Command | Behavior |
| --- | --- |
| `WinTerminal.scr /s` or no arguments | Show the console on each display. |
| `WinTerminal.scr /p HWND` | Embed a live preview in the supplied window. |
| `WinTerminal.scr /c` | Explain that there are no settings. |

Windows supplies the numeric window handle for preview. The screensaver also
accepts `/p:HWND` and `/c:HWND`. Invalid arguments exit without opening a window.

## Build from source

Install the **.NET 10 SDK**. From the repository root in Windows PowerShell, run

```powershell
dotnet build LiveWallpaperTerminalWindows.sln -c Release
dotnet publish src/MyScreensaver -c Release --no-build -o artifacts/publish
Copy-Item artifacts/publish/WinTerminal.exe artifacts/WinTerminal.scr
& .\artifacts\WinTerminal.scr /s
```

The solution builds [src/MyScreensaver](src/MyScreensaver) for `net10.0-windows`
and `win-x64`. Keep trimming disabled for Windows Forms. The standalone
[prototypes](prototypes) and [file listing script](tools/GenerateFileList.ps1)
are excluded from the build.

On Linux with the .NET 10 SDK, Bash, jq and zip, run `bash tools/package.sh`.
[GitHub Actions](.github/workflows/build.yml) uses this script to produce
`artifacts/WinTerminal-win-x64.zip`. A Windows job runs the packaged
screensaver inside a test window. Tags matching `v*` create a draft release
only after this check passes.

### Verify on Windows

After building, run the same check locally from the repository root.

```powershell
dotnet run --project tests/Smoke -c Release -- artifacts/WinTerminal.scr
```

The test checks invalid arguments, preview sizing and shutdown when the host
closes. For an interactive check, open Screen Saver Settings, verify the live
preview, start full screen and try Escape and mouse input. On a multi-monitor
system, confirm every screen is covered and all windows close together.

## Legacy build and licenses

The [previous .NET 9.0.3 package](https://github.com/dpsmpx/Windows-Console-Screensaver/tree/c484f26a09096b6f08d2e86bfb14ac1d11595285)
requires the files alongside its `WinTerminal.scr`. Keep them together.
The current build bundles .NET 10 into a single executable.

The project includes the [GNU GPL v3](LICENSE). Runtime components retain
their own licenses. The packaging script includes notices from the .NET 10
runtime pack and licenses from the .NET and Windows Desktop packs.
[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) in the repository covers
the historical .NET 9.0.3 runtime. See the [original license notes](https://github.com/dpsmpx/Windows-Console-Screensaver/blob/c484f26a09096b6f08d2e86bfb14ac1d11595285/README.md#license-and-third-party-components)
for that package.

## Русская версия

Заставка для Windows x64 имитирует окно консоли с мигающим курсором.
Строка приглашения статична и не выполняет команды.

### Запуск

В разделе [Releases](https://github.com/dpsmpx/Windows-Console-Screensaver/releases)
выберите `WinTerminal-win-x64.zip`. Если релиза ещё нет, соберите проект
по инструкции ниже. **Code → Download ZIP** скачивает исходный код.

Распакуйте архив релиза и запустите `WinTerminal.scr /s` в Windows.
Среда .NET 10 встроена в исполняемый файл. Версия Windows и имя пользователя
в приветствии заданы в коде. Заставка не считывает эти данные из системы.

- `/s` или запуск без параметров открывает заставку на всех экранах.
- `/p HWND` встраивает предпросмотр в окно, указанное Windows.
- `/c` сообщает, что дополнительных настроек нет.

Для выхода нажмите клавишу, щёлкните кнопкой мыши, прокрутите колесо
или сдвиньте мышь больше чем на три пикселя по любой оси.

### Сборка

Установите **.NET 10 SDK** и выполните [команды PowerShell](#build-from-source)
из корня проекта. Решение собирает только [src/MyScreensaver](src/MyScreensaver).
Прототипы C# и HTML лежат в [prototypes](prototypes). Скрипт
[GenerateFileList.ps1](tools/GenerateFileList.ps1) создаёт список файлов
текущего каталога и не участвует в сборке.

В Linux для упаковки нужны .NET 10 SDK, Bash, jq и zip. Команда
`bash tools/package.sh` создаёт `artifacts/WinTerminal-win-x64.zip`.
GitHub Actions проверяет собранный файл на Windows. При отправке тега
вида `v1.0.0` черновик релиза создаётся после успешной проверки.

[Автоматический тест](#verify-on-windows) проверяет реакцию на ошибочные
параметры, размер области предпросмотра и завершение при закрытии окна.
Перед выпуском дополнительно проверьте предпросмотр в настройках заставки
Windows, выход по Escape и мыши и работу с несколькими мониторами.

### Предыдущая версия и лицензии

[Сборка на .NET 9.0.3](https://github.com/dpsmpx/Windows-Console-Screensaver/tree/c484f26a09096b6f08d2e86bfb14ac1d11595285)
сохранилась в истории Git. Для её запуска оставьте все файлы рядом
с `WinTerminal.scr`. В новой сборке для запуска достаточно одного файла `WinTerminal.scr`.

В репозитории есть [лицензия GNU GPL v3](LICENSE). У компонентов .NET
собственные условия лицензирования. Скрипт упаковки добавляет лицензии
и уведомления из пакетов .NET 10. Файл [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt)
в корне относится к прежней сборке на .NET 9.0.3.
