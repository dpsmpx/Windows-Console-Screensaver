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

The repository contains multiple software components, and **the terms that apply to one component do not automatically replace the terms that apply to another**.

### Licenses identified in the current package

- **GNU General Public License v3.0 (GPL-3.0)** — the repository's root [`LICENSE`](./LICENSE) file declares this license for the project. It applies to project code to the extent the relevant rights holder has licensed that code under GPL-3.0; it does not override separate licenses for bundled third-party components.
- **.NET Library License (Microsoft)** — applies to the Windows-distribution binaries `coreclr.dll` and `Microsoft.DiaSymReader.Native.amd64.dll` present in this package. See Microsoft's [official Windows .NET license mapping](https://github.com/dotnet/core/blob/v9.0.3/license-information-windows.md) and the [license terms](https://dotnet.microsoft.com/dotnet_library_license.htm).
- **MIT License** — applies to the other .NET runtime/framework binaries under Microsoft's Windows .NET license mapping, and to the `Microsoft.Windows.Compatibility` 9.0.3 NuGet package referenced by the deployment metadata. See the [.NET runtime license](https://github.com/dotnet/runtime/blob/v9.0.3/LICENSE.TXT) and [Microsoft.Windows.Compatibility 9.0.3](https://www.nuget.org/packages/Microsoft.Windows.Compatibility/9.0.3).
- **Additional third-party notices and licenses** — the bundled .NET runtime's upstream notice inventory includes, among others, Apache License 2.0, BSD-family licenses (including BSD 2-Clause and other BSD-style terms), the zlib license, Unicode data terms, the W3C Software and Document Notice and License, the Apache License 2.0 with LLVM Exceptions, ISO and Internet Society notices, and public-domain/CC0 or other component-specific permissions.

### Full third-party notices

[`THIRD-PARTY-NOTICES.txt`](./THIRD-PARTY-NOTICES.txt) is included from the official `.NET Runtime v9.0.3` source distribution **without changes**. It contains the full upstream copyright and license notices for the third-party materials recorded by the .NET Runtime project. Consult that file for the original wording and the component-specific conditions; the summary above is not a substitute for those notices.

The notice inventory is the upstream .NET Runtime inventory, not a claim that every listed project is a direct dependency of this screensaver. The package metadata specifically identifies `.NET 9.0.3 / win-x64` and `Microsoft.Windows.Compatibility 9.0.3`.

Before redistributing a modified bundle, preserve the applicable license texts and notices. This README is an informational summary, not legal advice.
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

## Лицензии и сторонние компоненты

В репозитории находятся компоненты с разными условиями лицензирования. **Лицензия проекта не отменяет отдельные условия лицензий входящих в сборку библиотек и среды выполнения.**

- **GNU General Public License v3.0 (GPL-3.0)** — файл [`LICENSE`](./LICENSE) в корне репозитория указывает эту лицензию для проекта. Она распространяется на код проекта в той мере, в какой правообладатель лицензировал этот код под GPL-3.0; она не заменяет лицензии сторонних компонентов.
- **.NET Library License (Microsoft)** — применяется к Windows-компонентам `coreclr.dll` и `Microsoft.DiaSymReader.Native.amd64.dll`, присутствующим в дистрибутиве. См. [официальную схему лицензирования .NET для Windows](https://github.com/dotnet/core/blob/v9.0.3/license-information-windows.md) и [условия лицензии](https://dotnet.microsoft.com/dotnet_library_license.htm).
- **MIT License** — применяется к остальным бинарным файлам .NET runtime/framework согласно лицензированию Windows-сборки Microsoft, а также к пакету NuGet `Microsoft.Windows.Compatibility` версии 9.0.3, который указан в метаданных приложения. См. [лицензию .NET Runtime](https://github.com/dotnet/runtime/blob/v9.0.3/LICENSE.TXT) и [Microsoft.Windows.Compatibility 9.0.3](https://www.nuget.org/packages/Microsoft.Windows.Compatibility/9.0.3).
- **Дополнительные лицензии и уведомления сторонних компонентов** — в upstream-уведомлениях .NET Runtime перечислены, в частности, Apache License 2.0, лицензии семейства BSD (включая BSD 2-Clause и другие BSD-условия), zlib License, условия использования данных Unicode, W3C Software and Document Notice and License, Apache License 2.0 with LLVM Exceptions, уведомления ISO и Internet Society, а также public-domain/CC0 и другие специальные условия отдельных компонентов.

### Полные уведомления сторонних компонентов

Файл [`THIRD-PARTY-NOTICES.txt`](./THIRD-PARTY-NOTICES.txt) добавлен без изменений из официального исходного репозитория **.NET Runtime v9.0.3**. Он содержит полные уведомления об авторских правах и лицензиях сторонних материалов, отражённых проектом .NET Runtime. Ориентируйтесь на исходные формулировки и условия для конкретных компонентов в этом файле; краткое описание выше их не заменяет.

Этот перечень является официальным перечнем уведомлений .NET Runtime, а не утверждением, что каждый упомянутый в нём проект — прямая зависимость заставки. Метаданные самой сборки указывают на `.NET 9.0.3 / win-x64` и `Microsoft.Windows.Compatibility 9.0.3`.

При распространении изменённого дистрибутива сохраняйте применимые лицензии и уведомления. Этот README носит информационный характер и не является юридической консультацией.
