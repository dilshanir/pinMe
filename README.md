<div align="center">

<img src="src/PinMe/Assets/pinme.png" alt="PinMe logo" width="96" />

# PinMe

**Keep any window on top with one shortcut.**

A small, free Windows tray app. Press <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd> and the window stays on top of everything else. Press it again to let it go.

[![Latest release](https://img.shields.io/github/v/release/dilshanir/pinMe?label=latest%20release&style=for-the-badge)](https://github.com/dilshanir/pinMe/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/dilshanir/pinMe/total?style=for-the-badge)](https://github.com/dilshanir/pinMe/releases)
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet)

### [⬇️ Download PinMe for Windows](https://github.com/dilshanir/pinMe/releases/latest/download/PinMe-win-x64.zip)

<sub>Latest version · 64-bit · no installer · no .NET needed</sub>

</div>

---

## Why PinMe?

You're following a YouTube tutorial while typing code. You're copying numbers from a PDF into a spreadsheet. You're watching a build log while you work in another app. Every time you click the other window, the one you needed disappears behind it.

PinMe fixes that. Pin the window you need, and it stays on top while you work everywhere else.

## Contents

- [Download and install](#download-and-install)
- [How to use it](#how-to-use-it)
- [Features](#features)
- [Settings](#settings)
- [Troubleshooting](#troubleshooting)
- [Releases](#releases)
- [Build from source](#build-from-source)
- [Publishing a new release](#publishing-a-new-release-for-maintainers)
- [Project structure](#project-structure)
- [Contributing](#contributing)
- [License](#license)

---

## Download and install

It takes less than a minute.

1. **Download** [`PinMe-win-x64.zip`](https://github.com/dilshanir/pinMe/releases/latest/download/PinMe-win-x64.zip) from the [latest release](https://github.com/dilshanir/pinMe/releases/latest).
2. **Unzip** it anywhere you like, for example your Desktop or `C:\Tools\PinMe`.
3. **Double-click `PinMe.exe`.** A pin icon appears in your system tray (bottom-right, near the clock).

That's it. There is no installer, and you don't need to install .NET.

> [!NOTE]
> **Windows may show a blue "Windows protected your PC" screen.** This happens because the app isn't code-signed yet, not because something is wrong. Click **More info**, then **Run anyway**.

| Requirement | Details |
|---|---|
| Operating system | Windows 10 or Windows 11 |
| Architecture | 64-bit (x64) |
| Extra software | None. .NET is bundled inside the exe |

---

## How to use it

### Pin a window

1. Click the window you want to keep on top.
2. Press <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd>.
3. A small notification says **Pinned: _window title_**, and a coloured border appears around the window.

### Unpin a window

Click the pinned window and press <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd> again.

### Use the tray menu

Right-click the PinMe icon in the system tray:

| Menu item | What it does |
|---|---|
| *Your pinned windows* | Lists every pinned window. Click one to unpin it. |
| **Pin a window** | Pin a window from the menu instead of using the shortcut. |
| **Select window on screen…** | Click any window on screen to pin it. |
| **Settings…** | Change the shortcut and the border. You can also double-click the tray icon. |
| **Start with Windows** | Launch PinMe automatically when you sign in. |
| **Exit** | Close PinMe. Every window PinMe pinned is unpinned first. |

---

## Features

- **One shortcut** to pin and unpin: <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd> by default, and you can change it.
- **Coloured border** so you can always see which windows are pinned. You choose the colour and thickness, or turn it off.
- **Pin as many windows as you like**, and see them all in the tray menu.
- **Point and click** to pick a window with *Select window on screen…*
- **Start with Windows** if you want it always ready.
- **Clean exit**: closing PinMe unpins everything it pinned, so nothing gets stuck on top.
- **Lightweight**: a single portable `.exe` that lives quietly in the tray.

---

## Settings

Open **Settings…** from the tray menu, or double-click the tray icon.

| Setting | Default | How to change it |
|---|---|---|
| Shortcut | <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd> | Click the shortcut box and press your new key combination |
| Border | On | Tick or untick to show or hide it |
| Border colour | Amber (`#FFB020`) | Pick a colour |
| Border thickness | 3 px | Choose a thickness |

Your settings are saved here:

```
%APPDATA%\PinMe\settings.json
```

To go back to the defaults, close PinMe, delete that file and start PinMe again.

---

## Troubleshooting

<details>
<summary><b>I can't pin a particular window</b></summary>

That window is probably running **as administrator**. Windows doesn't let a normal app change an administrator window. Right-click `PinMe.exe` and choose **Run as administrator**, then try again. PinMe tells you when this happens.
</details>

<details>
<summary><b>The shortcut doesn't do anything</b></summary>

Another app may already be using <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>T</kbd>. If PinMe can't register the shortcut, it opens **Settings** so you can choose a different one.
</details>

<details>
<summary><b>Windows says "Windows protected your PC"</b></summary>

PinMe isn't code-signed yet, so Windows SmartScreen doesn't recognise it. Click **More info**, then **Run anyway**.
</details>

<details>
<summary><b>How do I uninstall PinMe?</b></summary>

1. Right-click the tray icon and untick **Start with Windows** (if you turned it on).
2. Choose **Exit**.
3. Delete `PinMe.exe`.
4. Optional: delete the `%APPDATA%\PinMe` folder to remove your settings.

Nothing else is installed on your PC.
</details>

---

## Releases

Every version is listed on the **[Releases page](https://github.com/dilshanir/pinMe/releases)**. The newest one is always at the top.

| Version | Date | What's new | Download |
|---|---|---|---|
| **v1.0.0** | 14 Dec 2026 | First public release: pin with a shortcut, coloured border, tray menu, on-screen window picker, settings window, Start with Windows | [PinMe-win-x64.zip](https://github.com/dilshanir/pinMe/releases/download/v1.0.0/PinMe-win-x64.zip) |

> [!TIP]
> Click **Watch → Custom → Releases** at the top of this page to get notified when a new version comes out.

---

## Build from source

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows.

```bash
# 1. Get the code
git clone https://github.com/dilshanir/pinMe.git
cd pinMe

# 2. Run the tests
dotnet test

# 3. Build a single, self-contained exe
dotnet publish src/PinMe/PinMe.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
```

Your app will be at `publish/PinMe.exe`.

---

## Publishing a new release (for maintainers)

Releases are built automatically by GitHub Actions ([`release.yml`](.github/workflows/release.yml)).

1. Update `<Version>` in [`src/PinMe/PinMe.csproj`](src/PinMe/PinMe.csproj), for example `1.1.0`.
2. Add the new version to the [Releases](#releases) table above.
3. Commit, then create and push a tag that starts with `v`:

   ```bash
   git tag v1.1.0
   git push origin v1.1.0
   ```

4. GitHub Actions then:
   - runs the tests,
   - builds `PinMe.exe`,
   - zips it as `PinMe-win-x64.zip`,
   - creates a new Release with the zip attached and auto-generated release notes.

Within a few minutes the new version appears on the [Releases page](https://github.com/dilshanir/pinMe/releases), and the **Download** button at the top of this README points to it automatically.

---

## Project structure

```
pinMe/
├── .github/workflows/release.yml   # Builds and publishes a Release when you push a v* tag
├── src/PinMe/
│   ├── Program.cs                  # App entry point
│   ├── TrayApp.cs                  # Tray icon and menu
│   ├── HotkeyManager.cs            # Global keyboard shortcut
│   ├── PinManager.cs               # Keeps track of pinned windows
│   ├── WindowApi.cs                # Window helpers (always-on-top, titles)
│   ├── WindowPicker.cs             # "Select window on screen…"
│   ├── BorderOverlay.cs            # Coloured border around pinned windows
│   ├── Settings.cs                 # Saved settings and Start with Windows
│   ├── SettingsForm.cs             # Settings window
│   ├── NativeMethods.cs            # Windows API calls
│   └── Assets/                     # App icon and logo
└── tests/PinMe.Tests/              # Unit tests
```

**Built with:** C#, .NET 8, Windows Forms.

---

## Contributing

Ideas, bug reports and pull requests are welcome.

- **Found a bug or have an idea?** [Open an issue](https://github.com/dilshanir/pinMe/issues). Tell us your Windows version and what you expected to happen.
- **Want to fix something?** Fork the repo, create a branch, make sure `dotnet test` passes, and open a pull request.

---

## License

A license hasn't been chosen for this project yet. Until a `LICENSE` file is added, all rights are reserved by the author.

---

<div align="center">

Made by [dilshanir](https://github.com/dilshanir) · If PinMe saves you some alt-tabbing, a ⭐ on this repo is appreciated.

</div>
