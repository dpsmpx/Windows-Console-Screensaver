#!/usr/bin/env bash
# Run from the repository root on Linux with the .NET 10 SDK, jq and zip.
set -euo pipefail

dotnet build LiveWallpaperTerminalWindows.sln -c Release
dotnet publish src/MyScreensaver -c Release --no-build -o artifacts/publish

# Use the license files from the exact runtime packs selected by the SDK.
config=src/MyScreensaver/bin/Release/net10.0-windows/win-x64/WinTerminal.runtimeconfig.json
version=$(jq -er '.runtimeOptions.includedFrameworks[] | select(.name == "Microsoft.NETCore.App") | .version' "$config")
packages=$(jq -er '.project.restore.packagesPath' src/MyScreensaver/obj/project.assets.json)
core="$packages/microsoft.netcore.app.runtime.win-x64/$version"
desktop="$packages/microsoft.windowsdesktop.app.runtime.win-x64/$version"

stage=$(mktemp -d artifacts/package.XXXXXX)
trap 'rm -rf "$stage"' EXIT
cp artifacts/publish/WinTerminal.exe "$stage/WinTerminal.scr"
cp LICENSE "$core/THIRD-PARTY-NOTICES.TXT" "$stage/"
cp "$core/LICENSE.TXT" "$stage/LICENSE-NET.txt"
cp "$desktop/LICENSE" "$stage/LICENSE-WindowsDesktop.txt"
(cd "$stage" && zip -q WinTerminal-win-x64.zip WinTerminal.scr LICENSE *.txt *.TXT)
mv "$stage/WinTerminal-win-x64.zip" artifacts/
