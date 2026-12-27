# NOVA Clip v1.1.0 — Dynamic Notch & Productivity Hub

Release **v1.1.0** transforms NOVA Clip's Top Island into a full **Collapsible Dynamic Notch & Productivity Hub** (adapted for .NET 10 / WPF with NOVA Clip branding from PixelPerch under the MIT License), while preserving Two-Way Phone Sync, DPAPI encryption, and Light Mode defaults.

## What Changed in v1.1.0

### 1. Collapsible Dynamic Notch Pill
- Collapses into a sleek top-center pill showing the white-box black **NOVA Clip** logo, live clock, and active media indicator.
- Smoothly expands on mouse hover or `Ctrl + Shift + Space` and auto-collapses when leaving (paused while typing or dragging).
- **Idle Display Modes**: *Clock & Status Pill*, *Minimal Compact Pill*, *Thin Top Line*, or *Hidden Until Hover (OLED)*.
- **Fullscreen Auto-Hide**: Automatically hides when fullscreen games or videos are active.

### 2. Multi-Tab Productivity Hub Inside the Notch
- **📋 Clips**: 4-slot real-time clipboard bar, OLE drag-and-drop, and right-click **Send to iPhone**.
- **🎵 Media**: Active media title detection + Play/Pause, Previous, Next, and Volume/Mute controls.
- **📁 File Shelf**: Drag files onto the Notch to hold them temporarily and drag them back out into any app or Explorer window.
- **⚡ Quick Controls**: Master Volume (`-` / `Mute` / `+`), Screen Snip, Downloads, Wi-Fi / Bluetooth settings, and Phone Sync URL copy.
- **📝 Notes & Todo**: Auto-saving scratchpad + Todo checklist with natural-language due-tag parsing (e.g. `"call mum tomorrow 6pm"`).
- **🔍 Quick Launch & Calculator (`Alt + Space`)**: Instant inline arithmetic evaluator (`(12 + 8) * 5`) plus Start Menu app & Windows tool launcher.

### 3. Settings Integration & Branding
- Added a dedicated **Dynamic Notch & Productivity Hub** section in **Settings** to toggle auto-collapse, hover-open, fullscreen hide, idle style, `Alt + Space` shortcut, and individual hub tabs.
- Updated **About NOVA Clip** to **Version 1.1.0**.

### 4. Detailed Licenses & Attribution
- Added `assets/licenses/PIXELPERCH-LICENSE.txt` and `assets/licenses/THIRD-PARTY-NOTICES.md` with full MIT license text and attribution for [Rover1218/PixelPerch](https://github.com/Rover1218/PixelPerch).
- Updated root `LICENSE` with third-party attribution details.

### 5. Automated Tests
- Added `NotchProductivityTests` (54/54 total unit tests passing).
