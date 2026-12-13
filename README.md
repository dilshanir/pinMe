# PinMe

Pin any window "always on top" with one hotkey. Lives in the system tray. Windows 10/11.

## Download
Go to **Releases** (right side of this GitHub page) → download `PinMe-win-x64.zip` → unzip → double-click `PinMe.exe`.
No installer, no .NET needed. Windows SmartScreen may warn because the exe is unsigned: *More info → Run anyway*.

## Use
1. Click the window you want on top.
2. Press **Ctrl+Alt+T**. A balloon says `Pinned: <title>`. Press again to unpin.
3. Right-click the tray icon → Exit (this unpins everything PinMe pinned).

Windows running as administrator can't be pinned unless PinMe is also run as administrator; PinMe tells you when this happens.

## Build
Needs the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
```
dotnet test
dotnet publish src/PinMe/PinMe.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
```
Output: `publish/PinMe.exe`.

## Publish a release
```
git tag v1.0.0
git push origin v1.0.0
```
GitHub Actions builds the exe and attaches the zip to a new Release.

## Settings
`%APPDATA%\PinMe\settings.json`
