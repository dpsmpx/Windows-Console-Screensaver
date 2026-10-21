# Windows Console Screensaver

A Windows screensaver that displays a simulated terminal/console with a Windows welcome message.

**Repository status:** this repository currently preserves a prebuilt application package. It does **not** contain the original source project or the files required for a reproducible source build.

## Overview

The screensaver's visual concept is a simulated console showing a Windows greeting. The executable package is built for **Windows x64** and includes the .NET runtime files needed by this deployment.

The repository's runtime metadata identifies the target as `.NET 9.0 / win-x64`, with `Microsoft.NETCore.App` and `Microsoft.WindowsDesktop.App` version `9.0.3` included. A separate installation of the .NET runtime should therefore not be necessary for this bundled build.

## Try the existing build

1. Open the [repository](https://github.com/dpsmpx/Windows-Console-Screensaver).
2. Select **Code → Download ZIP** and extract the archive.
3. Keep the extracted files together in the same directory.
4. Run `WinTerminal.scr` from the repository root to test the screensaver.

**Do not copy or move only `WinTerminal.scr`.** The app depends on accompanying application, runtime, and configuration files in the same directory. The `.scr` file is currently byte-for-byte identical to `MyScreensaver.exe`; the .NET app assembly and sidecar files retain the `MyScreensaver` name.

### Windows screensaver installation

No installer or setup script is included. The repository documents direct testing of the bundled `.scr`; it does not provide a verified procedure for registering the application in Windows' Screen Saver Settings while preserving all of its side-by-side dependencies. Avoid using an installation method that separates the `.scr` file from the accompanying files.

## Package contents

| File or directory | Purpose |
| --- | --- |
| `WinTerminal.scr` | Screensaver entry point |
| `MyScreensaver.exe` | .NET application host |
| `MyScreensaver.dll` | Managed application assembly |
| `MyScreensaver.deps.json` | Dependency metadata generated for the published application |
| `MyScreensaver.runtimeconfig.json` | .NET runtime configuration |
| `*.dll`, native runtime files and language directories | Bundled .NET runtime/framework, support assemblies and localized resources |
| `MyScreensaver.pdb` | Debug symbols from the published build |
| `createdump.exe` | .NET runtime diagnostic utility |
| `publish/` | A second copy of the published runtime files |
| `LICENSE` | Repository license text |

### Note about the current layout

The root directory contains the runnable package and `WinTerminal.scr`. The `publish/` directory currently duplicates the published runtime files found at the root; the duplicate files have matching Git object IDs. This duplication increases the repository size and can be cleaned up in a future revision. The `.scr` entry point is present at the root, not inside `publish/`.

## Source code and building

The current repository does not include source files (`.cs`, `.vb`, etc.), a project or solution file (`.csproj`, `.sln`), or build scripts. The published binaries and .NET metadata identify the runtime target, but do not reliably identify the original IDE or the source language.

As a result:

- This repository can be used to preserve and test the existing binary package.
- The application cannot currently be rebuilt from source using only the contents of this repository.
- No verified build command, development environment, automated test suite, or minimum supported Windows version is documented here.

To make the project reproducible for development, the original source files, project/solution files, dependency declarations, and build/publish instructions need to be added.

## License and third-party components

The repository includes a `LICENSE` file containing the **GNU General Public License v3.0**. The package also includes .NET runtime and compatibility assemblies. Their upstream license terms may apply independently; review the relevant Microsoft and third-party notices before redistributing a modified bundle. This repository does not currently include a separate third-party notices inventory.

---

# Русская версия

Заставка для Windows, отображающая имитацию терминала/консоли с приветствием Windows.

**Состояние репозитория:** здесь сохранена готовая сборка приложения, а не полный исходный проект. Исходный код и файлы, необходимые для воспроизводимой сборки из исходников, в текущем репозитории отсутствуют.

## Запуск готовой сборки

1. Откройте [репозиторий](https://github.com/dpsmpx/Windows-Console-Screensaver).
2. Выберите **Code → Download ZIP** и распакуйте архив.
3. Оставьте все распакованные файлы вместе в одной папке.
4. Для проверки запустите `WinTerminal.scr` из корневой папки.

**Не переносите отдельно файл `WinTerminal.scr`.** Для запуска нужны соседние файлы приложения, библиотеки .NET и конфигурация. В текущей сборке `WinTerminal.scr` побайтно совпадает с `MyScreensaver.exe`, а имя основной сборки и файлов конфигурации остаётся `MyScreensaver`.

## Техническая информация

- Целевая платформа: **Windows x64**.
- Метаданные сборки указывают на **.NET 9.0**, версия включённых компонентов среды выполнения — **9.0.3**.
- В дистрибутив включены компоненты `Microsoft.NETCore.App` и `Microsoft.WindowsDesktop.App`; отдельная установка .NET для этой сборки, вероятно, не требуется.
- Установщик и сценарий регистрации заставки в настройках Windows не предоставлены. Не используйте способ установки, который отделяет `.scr` от сопутствующих файлов.

## Состав репозитория

- `WinTerminal.scr` — исполняемый файл заставки.
- `MyScreensaver.exe` — хост приложения .NET.
- `MyScreensaver.dll` — управляемая сборка приложения.
- `MyScreensaver.deps.json` и `MyScreensaver.runtimeconfig.json` — метаданные зависимостей и настройки .NET.
- Остальные DLL, нативные компоненты и языковые каталоги — включённая среда выполнения и локализованные ресурсы.
- `MyScreensaver.pdb` — отладочные символы.
- `createdump.exe` — диагностическая утилита .NET.
- `publish/` — дублирующая копия опубликованных файлов сборки.
- `LICENSE` — текст лицензии репозитория.

## Исходники и сборка

В репозитории отсутствуют исходные файлы, `.csproj`, `.sln` и сценарии сборки. По имеющимся бинарным файлам можно определить целевую платформу .NET, но достоверно установить исходный язык программирования и IDE невозможно. Поэтому текущую версию можно сохранить и тестировать как готовую сборку, но нельзя воспроизводимо пересобрать из исходников только средствами этого репозитория.

Каталог `publish/` содержит копии файлов, уже размещённых в корне, что увеличивает размер репозитория. Перед дальнейшей разработкой стоит добавить исходный проект, инструкции по сборке и перечень сторонних компонентов.

## Лицензия

В файле `LICENSE` находится **GNU GPL v3.0**. При этом включённые в дистрибутив компоненты .NET и сторонние библиотеки могут иметь собственные условия распространения. Перед публикацией изменённого пакета следует проверить соответствующие лицензии и уведомления; отдельного перечня сторонних компонентов в репозитории сейчас нет.
