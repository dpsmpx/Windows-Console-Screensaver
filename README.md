# Windows Console Screensaver

[Русская версия](#русская-версия)

A Windows x64 screensaver built with C# and Windows Forms. It draws a simulated
console with a blinking cursor. The prompt is static and cannot run commands.

## Download and run

Look for `WinTerminal-win-x64.zip` under [Releases](https://github.com/dpsmpx/Windows-Console-Screensaver/releases).
If there is no release yet, use the build instructions below. **Code → Download ZIP**
provides the source tree.

Extract the release and launch `WinTerminal.scr /s` on Windows. The new build
bundles .NET 8 in the executable. Click, move the mouse or press a character key
to exit. The settings dialog is a placeholder. The preview mode is incomplete.

## Build from source

Install the **.NET 8 SDK**. From the repository root in Windows PowerShell, run

```powershell
dotnet build LiveWallpaperTerminalWindows.sln -c Release
dotnet publish src/MyScreensaver -c Release --no-build -o artifacts/publish
Copy-Item artifacts/publish/MyScreensaver.exe artifacts/WinTerminal.scr
& .\artifacts\WinTerminal.scr /s
```

The solution builds [src/MyScreensaver](src/MyScreensaver) for `net8.0-windows`
and `win-x64`. Keep trimming disabled for Windows Forms. The standalone
[prototypes](prototypes) and [file listing script](tools/GenerateFileList.ps1)
are excluded from the build.

On Linux with the .NET 8 SDK, Bash, jq and zip, run `bash tools/package.sh`.
[GitHub Actions](.github/workflows/build.yml) uses this script to produce
`artifacts/WinTerminal-win-x64.zip`. Pushing a tag matching `v*` also prepares
a draft release for review.

## Legacy build and licenses

The [previous .NET 9.0.3 package](https://github.com/dpsmpx/Windows-Console-Screensaver/tree/c484f26a09096b6f08d2e86bfb14ac1d11595285)
requires the files alongside its `WinTerminal.scr`. Keep them together.
The imported project targets .NET 8 and produces a different package.

The project includes the [GNU GPL v3](LICENSE). Runtime components retain
their own licenses. The packaging script includes notices from the .NET 8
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
Новая сборка содержит среду .NET 8 внутри исполняемого файла. Для выхода
двиньте мышь, щёлкните кнопкой мыши или нажмите клавишу с символом.
Окно настроек пока показывает только сообщение. Предпросмотр не завершён.

### Сборка

Установите **.NET 8 SDK** и выполните [команды PowerShell](#build-from-source)
из корня проекта. Решение собирает только [src/MyScreensaver](src/MyScreensaver).
Прототипы C# и HTML лежат в [prototypes](prototypes). Скрипт
[GenerateFileList.ps1](tools/GenerateFileList.ps1) создаёт список файлов
текущего каталога и не участвует в сборке.

В Linux для упаковки нужны .NET 8 SDK, Bash, jq и zip. Команда
`bash tools/package.sh` создаёт `artifacts/WinTerminal-win-x64.zip`.
GitHub Actions сохраняет этот архив после сборки. При отправке тега
вида `v1.0.0` создаётся черновик релиза для проверки.

### Предыдущая версия и лицензии

[Сборка на .NET 9.0.3](https://github.com/dpsmpx/Windows-Console-Screensaver/tree/c484f26a09096b6f08d2e86bfb14ac1d11595285)
сохранилась в истории Git. Для её запуска оставьте все файлы рядом
с `WinTerminal.scr`. Исходный проект рассчитан на .NET 8.

В репозитории есть [лицензия GNU GPL v3](LICENSE). У компонентов .NET
собственные условия лицензирования. Скрипт упаковки добавляет лицензии
и уведомления из пакетов .NET 8. Файл [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt)
в корне относится к прежней сборке на .NET 9.0.3.
