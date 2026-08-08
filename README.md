# Device Sense v2.0

**AI-Powered System Health & Storage Advisor for Windows**

Developed by Saifuulah Khan Jadoon - COMSATS University Islamabad, Abbottabad Campus

---

## Requirements

- Windows 10/11 (64-bit)
- [.NET 8 Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) - download **Desktop Runtime x64**
- Visual Studio 2022 (Community or higher) with:
  - .NET Desktop Development workload
  - .NET 8 SDK

---

## How to Build & Run

### Option 1 - Visual Studio (Recommended)

1. Open `DeviceSense.sln` in Visual Studio 2022
2. Set **DeviceSense.UI** as the startup project
3. Select **Release | x64** from the toolbar
4. Press **F5** or click **Run**

### Option 2 - Command Line

```bash
cd DeviceSense
dotnet restore
dotnet build src/DeviceSense.UI/DeviceSense.UI.csproj -c Release
dotnet run --project src/DeviceSense.UI/DeviceSense.UI.csproj
```

---

## First-Time Setup - AI Advisor

1. Launch the app
2. Click **Settings** (gear icon, top-right)
3. Paste your **Gemini API key** (or Anthropic Claude key)
4. Select your provider (Gemini / Claude)
5. Click **Save API Key**
6. The AI Advisor panel on the right is now active

You can get a free Gemini key at: https://aistudio.google.com/apikey

---

## Features

| Section | What you get |
|---|---|
| Dashboard | Live overview - CPU, RAM, Storage, Battery, Wi-Fi, real-time charts |
| Performance | CPU/GPU/RAM live graphs, per-core usage, temperature, top processes |
| Storage | Drive health, category breakdown, junk cleanup |
| Battery | Health gauge, cycle count, history graph, usage breakdown |
| Network | Live download/upload speed, per-app bandwidth, Wi-Fi signal |
| Security | Defender status, firewall, outdated driver detection |
| System Health | Uptime, startup app manager, crash log viewer |
| Peripherals | Connected USB/Bluetooth devices, display and audio inventory |
| Software | Installed program inventory, app sizes, stale-app flags |
| Insights | Deterministic good/warning/critical recommendation engine |
| AI Advisor | Ask anything in English/Urdu - answers grounded in live system data |
| Admin (LAN) | Monitor CPU/RAM/Battery/Storage health of other PCs on the same network from one PC (see below) |

---

## Admin / LAN Monitoring - How It Actually Works

This is a prototype feature for labs or offices where one Admin PC wants to check the
health of every other PC on the LAN without walking up to each machine.

**What is required on every PC (including the Admin's own PC):**
1. DeviceSense must be **installed** on that PC (one-time setup).
2. That's it. From v2.1 onward, Agent Mode **starts automatically** the moment the PC
   boots and the user logs in — no one needs to open the app or click anything.

**How the automatic behavior works:**
- On first launch, DeviceSense silently registers itself to auto-start with Windows
  (`HKCU\...\Run`), launching itself in `--background` mode on every boot.
- As soon as it starts, Agent Mode turns on by itself and begins serving this PC's live
  health data on the LAN.
- If the user "closes" the window (X button), the app doesn't actually exit — it minimizes
  to the **system tray** and keeps Agent Mode running. The app only fully exits if someone
  right-clicks the tray icon and chooses **Exit**.

**What the Admin PC needs to do:**
1. Open the "Admin (LAN)" tab.
2. Add each PC's IP address once (Name + IP + Port).
3. From then on, the Admin sees live CPU usage, RAM usage, Battery health, Storage and
   an overall health score for every added PC - all from their own screen, with no need
   to physically go to or operate any other PC, and no need to ask anyone to "open the app."

**Still manual / not yet built:** the Admin still has to type in each PC's IP once when
adding it (no auto-discovery yet), and there's no authentication on the agent endpoint —
fine for a trusted lab LAN, but not something to expose beyond that yet.

---

## Troubleshooting

**App won't start:**  
-> Make sure .NET 8 Desktop Runtime x64 is installed.

**No hardware sensor data (temps, fan speeds):**  
-> Run the app **as Administrator** (right-click -> Run as administrator).  
-> LibreHardwareMonitor requires elevated privileges for sensor access.

**AI Advisor says "API key not configured":**  
-> Go to Settings and enter your Gemini or Claude API key.

**WMI errors / blank data:**  
-> Open Services (services.msc) and ensure **Windows Management Instrumentation** is running.

---

## Architecture

```
DeviceSense.UI       - WPF frontend, MVVM, LiveCharts2 charts
DeviceSense.Core     - Data collection (WMI, LibreHWMonitor), Insight Engine
DeviceSense.AI       - AI client (Gemini / Claude), PromptBuilder, ChatService
DeviceSense.Data     - SQLite health history (Entity Framework Core)
```

## NuGet Packages Used

- **LiveChartsCore.SkiaSharpView.WPF** - all charts
- **LibreHardwareMonitorLib** - CPU/GPU temperature, fan speed, sensor data
- **CommunityToolkit.Mvvm** - MVVM source generators, ObservableObject
- **System.Management** - WMI queries (battery, drivers, processes)
- **Microsoft.EntityFrameworkCore.Sqlite** - local history DB
- **Microsoft.Extensions.DependencyInjection** - DI container
