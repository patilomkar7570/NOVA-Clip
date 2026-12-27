# NOVA Clip

<p align="center">
  <img src="assets/logo.png" width="128" height="128" alt="NOVA Clip Logo" />
</p>

<p align="center">
  <strong>Everything you copy. Always within reach.</strong><br>
  <em>Production-Grade Windows Clipboard Manager with Instant Phone-to-PC Sync & Dynamic Island Dock</em>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20(x64)-0078D6?style=flat&logo=windows" alt="Platform" />
  <img src="https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?style=flat&logo=dotnet" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Architecture-WPF%20%2B%20MVVM-239120?style=flat" alt="WPF" />
  <img src="https://img.shields.io/badge/Security-Windows%20DPAPI%20Encrypted-critical?style=flat" alt="DPAPI" />
  <img src="https://img.shields.io/badge/Privacy-100%25%20Offline%20%2F%20Zero%20Cloud-success?style=flat" alt="Offline" />
  <img src="https://img.shields.io/badge/Tests-54%20Passing-brightgreen?style=flat" alt="Tests" />
  <img src="https://img.shields.io/badge/Version-1.1.0-blue?style=flat" alt="Version" />
  <img src="https://img.shields.io/badge/License-MIT-blue?style=flat" alt="License" />
</p>

---

## ⚡ What is NOVA Clip?

**NOVA Clip** is a modern, privacy-first clipboard manager and **Dynamic Notch** built in C# and .NET 10 for Windows 10 and 11. It combines three flagship capabilities:

1. **Collapsible Dynamic Notch** at the top center of your screen — collapses into a sleek clock pill when idle, expands on hover or hotkey, and includes **Clips**, **Calendar & Reminders**, and **Drop Dock**.
2. **Instant 4-Slot Quick Clipboard Bar** with 1-click copy, native OLE drag-and-drop, and right-click **Send to iPhone**.
3. **Two-Way Local Phone ⇄ PC Sync** that lets you share links, text, and files in both directions between your iPhone/Android and Windows PC over local Wi-Fi with **zero cloud servers, zero accounts, and zero telemetry**.

Every item stored on disk is encrypted using native **Windows DPAPI** (`CurrentUser` scope) inside a high-speed SQLite database running in WAL mode.

---

## ✨ Key Features

### 1. 🏝️ Dynamic Notch (Clips · Calendar · Drop Dock) (v1.1.0)
- **Collapsible Top-Center Notch Pill**: Sits unobtrusively at the top center of your screen showing the NOVA Clip logo and live clock.
  - **Expand on Hover or Click**: Smoothly expands when hovered or toggled via <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>Space</kbd>.
  - **Idle Styles & OLED Mode**: Choose between *Clock & Status Pill*, *Minimal Compact Pill*, *Thin Top Line*, or *Hidden Until Hover* in **Settings → Dynamic Notch (Calendar & Drop Dock)**.
  - **Fullscreen Auto-Hide**: Automatically hides when watching fullscreen videos or playing games.
- **3 Focused Pages Inside the Notch**:
  - **📋 Clips**: 4 real-time clipboard slots (`TEXT`, `LINK`, `FILE`, `IMG`) with 1-click copy, native OLE drag-and-drop, and right-click **Send to iPhone**.
  - **📅 Calendar**: Interactive month calendar + quick reminders with natural-language due parsing (e.g. `"call mum tomorrow 6pm"`, `"pay rent friday"`).
  - **📁 Drop Dock**: Swing or drop any files onto the Notch to hold them temporarily, then drag them right back out into any folder or app.
- **Phone Sync Pill**: Shows your phone sync URL right in the notch header for one-click access.

---

### 2. 📱 Two-Way Phone ⇄ PC Local Sync (Cross-Device Clipboard)
Seamlessly sync links, text snippets, and files in **both directions** between your iPhone/Android device and your Windows PC in real time!
- **Two-Way Clipboard Sharing**:
  - **PC ➔ iPhone**: Anything copied on your PC or clicked on the Top Island dock is immediately sent to your phone. Open the web interface on your phone to see latest PC clips and 1-tap copy directly into iOS clipboard or open links in Safari.
  - **iPhone ➔ PC**: Type or paste on your mobile browser, tap **Send to PC**, and it is instantly injected into your Windows system clipboard (`Ctrl+V` ready) and Top Island dock.
  - **Context Menu Actions**: Right-click any slot on your PC Top Island dock and click **📱 Send to iPhone** to push any specific clip on demand.
- **Modern Apple-Style Light Theme**: Mobile web interface is designed with a clean, native iOS light theme by default (`#F8FAFC`, crisp typography, and touch-optimized buttons).
- **Zero Cloud & Zero Internet Dependency**: Runs a high-performance local TCP HTTP server directly on your PC. Traffic never leaves your local Wi-Fi router.
- **Works with Any Mobile Browser**: No mobile app installation required. Simply open the local URL in Safari or Chrome on your phone.
- **Instant System Injection**: As soon as you tap **Send to PC** on your phone, the content is:
  1. Ingested into your encrypted database
  2. Injected directly into the Windows system clipboard (`Ctrl+V` ready)
  3. Placed immediately into Slot 1 of your Top Island Bar
  4. Confirmed with a desktop toast notification
- **File Upload Support**: Send photos, PDFs, or documents from your phone straight to your PC's Downloads folder.

---

### 3. 📋 Comprehensive Clipboard Management Suite
- **Complete Clipboard History**: Infinite or bounded storage (up to 500 items, customizable retention).
- **Full Management Dashboard**: Press the brand logo on the island to open the rich Windows desktop dashboard.
- **Live Search & Filter Chips**: Filter instantly by `All`, `Starred`, `Text`, `Links`, `Images`, and `Files`.
- **Favorites & Starred Clips**: Pin crucial snippets, code blocks, URLs, and templates forever.
- **Multi-Item Paste Queue**:
  - Queue up multiple items to paste sequentially across spreadsheets, forms, or documents.
  - <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>C</kbd> — Copy Next item in queue.
  - <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>V</kbd> — Auto-switch back to target app, inject keystrokes via Windows `SendInput`, and advance queue.

---

### 4. 🛡️ Enterprise-Grade Privacy & Security
- **100% Local & Encrypted at Rest**: All payloads (text, HTML, RTF, images, paths) are encrypted on disk via **Windows DPAPI** (`ProtectedData.Protect` with `DataProtectionScope.CurrentUser`). Even if someone steals your `.db` file, they cannot read your clipboard history.
- **Smart Sensitive Data Filter**: Automatically detects and skips capturing sensitive data:
  - Credit Card numbers (validated via the Luhn algorithm)
  - One-Time Passwords (OTPs) and 2FA tokens
  - API Keys, private keys, and passwords
- **Process Blacklist**: Automatically blocks capture from password managers (1Password, Bitwarden, KeePass, KeePassXC, LastPass, Dashlane).
- **Zero Telemetry**: No tracking, no analytics, no background external network requests.

---

## ⌨️ Keyboard Shortcuts

| Shortcut | Action | Scope |
| :--- | :--- | :--- |
| <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>Space</kbd> | **Toggle Top Island Dock** | Global (System-Wide) |
| <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>C</kbd> | **Copy Next** item in Paste Queue | Global (System-Wide) |
| <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>V</kbd> | **Paste Next** item into active target window | Global (System-Wide) |
| <kbd>Esc</kbd> | Dismiss Island Dock | When Dock is active |

*All global shortcuts can be customized in Settings.*

---

## 🚀 Installation Guide

### Option 1: Windows Installer (Recommended)
1. Download **`NOVA-Clip-Setup.exe`** from the [Latest Release](https://github.com/patilomkar7570/NOVA-Clip/releases/latest).
2. Run the installer. No administrator rights required (installs to `%LOCALAPPDATA%\Programs\NOVA Clip`).
3. Select whether to enable **Start with Windows** and **Desktop Shortcut**.
4. Click **Finish** — NOVA Clip starts minimized in your system tray and starts the Phone Sync server automatically.

### Option 2: Portable Edition (Zero Installation)
1. Download **`NOVA-Clip-Portable.zip`** from the [Latest Release](https://github.com/patilomkar7570/NOVA-Clip/releases/latest).
2. Extract the ZIP archive anywhere on your PC.
3. Double-click `NOVA.Clip.App.exe` to run. All data is kept isolated in `%LOCALAPPDATA%\NOVA.Clip`.

### Option 3: Build from Source
**Prerequisites**:
- Windows 10 (1809+) or Windows 11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```powershell
# 1. Clone repository
git clone https://github.com/patilomkar7570/NOVA-Clip.git
cd NOVA-Clip

# 2. Build Release configuration
dotnet build -c Release

# 3. Run automated tests (54 unit tests)
dotnet test -c Release --no-build

# 4. Publish self-contained executable
dotnet publish src/NOVA.Clip.App/NOVA.Clip.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o publish/win-x64

# 5. Launch
./publish/win-x64/NOVA.Clip.App.exe
```

---

## 📖 How to Use NOVA Clip

### 1. Using the Dynamic Notch (Clips · Calendar · Drop Dock)
1. Hover over the top-center **NOVA Clip** pill (or press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>Space</kbd>) to expand the Dynamic Notch.
2. **📋 Clips**: Click any of the 4 slots to copy immediately (`COPIED` confirmation), drag-and-drop into any app, or right-click → **📱 Send to iPhone**.
3. **📅 Calendar**: Pick any date on the month calendar and type a reminder like `"call mum tomorrow 6pm"` or `"pay rent friday"` — press **Enter** to save.
4. **📁 Drop Dock**: Drag any file or folder onto the Notch from Explorer or your Desktop; it switches to **Drop Dock** and holds the file so you can switch windows and drag it right back out.
5. Click the white-box logo on the left anytime to open the full NOVA Clip Dashboard.

### 2. Using Two-Way Phone ⇄ PC Sync (iPhone / Android)
1. Make sure your phone and your Windows PC are connected to the **same Wi-Fi network**.
2. Click the blue **📱 Phone Sync** button in the Dynamic Notch, or open the URL shown (e.g., `http://192.168.x.x:5892`) in Safari (iOS) or Chrome (Android).
3. **PC ➔ iPhone**: Anything you copy on your PC (or right-click → **📱 Send to iPhone**) appears in **Received from PC** with 1-tap **Copy to iPhone Clipboard** and **Open Link in Safari**.
4. **iPhone ➔ PC**: Paste text/links or upload photos/files and tap **Send to PC Clipboard** — it immediately enters your PC's clipboard (`Ctrl+V` ready) and Slot 1 of the Notch.

> **Pro Tip**: In Safari on your iPhone, tap **Share** → **Add to Home Screen** to pin NOVA Clip Phone Sync like a native iOS app!

### 3. Using the Sequential Paste Queue
1. Open the Full Dashboard and navigate to **Paste Queue**.
2. Add multiple items in the order you need them pasted.
3. Switch to your destination program (e.g., Excel or web form).
4. Press <kbd>Ctrl</kbd> + <kbd>Alt</kbd> + <kbd>V</kbd> repeatedly to paste each item one by one without alt-tabbing!

---

## 🛠️ Configuration & Settings

NOVA Clip stores user preferences in `%LOCALAPPDATA%\NOVA.Clip\settings.json`.

- **Dynamic Notch Settings**: Customize auto-collapse, hover-to-expand, fullscreen auto-hide, idle pill style (*Clock*, *Minimal Pill*, *Thin Line*, or *Hidden Until Hover*), and toggle **Calendar** or **Drop Dock** pages in **Settings → Dynamic Notch (Calendar & Drop Dock)**.
- **Auto-Startup on Boot**: NOVA Clip automatically launches minimized in the background on Windows boot so both the Dynamic Notch and Phone Sync are always ready.
- **Theme Modes**: Supports **Light Mode** (default) and **Dark Mode** with high-contrast type badges.
- **Excluded Processes**: Configure sensitive applications (password managers, banking apps) to never capture clipboard data.

---

## 🏗️ Project Architecture

```
NOVA-Clip/
├── src/
│   ├── NOVA.Clip.Core/            # Domain models, interfaces, configuration, enums
│   ├── NOVA.Clip.Infrastructure/  # Win32 APIs, SQLite (WAL), DPAPI, Phone Sync, Notch Services
│   ├── NOVA.Clip.App/             # WPF Views, MVVM CommunityToolkit ViewModels, Themes
│   └── NOVA.Clip.Tests/           # Comprehensive xUnit test suite (54 tests)
├── installer/                     # Inno Setup 6 compilation script (NovaClip.iss)
├── assets/                        # Icons, logos, installer graphics, and third-party licenses
│   └── licenses/                  # Detailed MIT & third-party notices (PixelPerch attribution)
├── scripts/                       # Automated build, publish, and packaging scripts
└── dist/                          # Packaged installer and portable ZIP releases
```

---

## 🧪 Test Suite

NOVA Clip comes with a comprehensive automated test suite (**54 tests**) covering:
- DPAPI encryption roundtrip & payload integrity
- Heuristic privacy filter (credit cards Luhn verification, API keys, password manager checks)
- Clipboard service ingestion & duplicate suppression
- Sequential paste queue advancement & fallback logic
- Two-way Phone Sync payload deserialization & file safety
- Dynamic Notch Calendar natural-language reminder parsing, Drop Dock metadata, and Settings defaults

Run tests with:
```powershell
dotnet test -c Release
```

---

## 📄 License & Third-Party Notices

Distributed under the **MIT License**. See [LICENSE](LICENSE) for full details.

Dynamic Notch (Calendar & Drop Dock) interaction patterns in v1.1.0 are adapted for C# / WPF from [PixelPerch](https://github.com/Rover1218/PixelPerch) (Copyright © 2026 Rover1218, MIT License). Detailed third-party licenses and attributions are included in [`assets/licenses/PIXELPERCH-LICENSE.txt`](assets/licenses/PIXELPERCH-LICENSE.txt) and [`assets/licenses/THIRD-PARTY-NOTICES.md`](assets/licenses/THIRD-PARTY-NOTICES.md).

---

<p align="center">
  Crafted with care for Windows power users.
</p>
