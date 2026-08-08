# DeviceSense — Fixes Applied (this package)

## 1. CPU / RAM graph not displaying correctly — FIXED
**File:** `src/DeviceSense.UI/ViewModels/PerformanceViewModel.cs`,
`src/DeviceSense.UI/Views/PerformanceView.xaml`

**Root cause:** The CPU tab's chart and the RAM tab's chart were both bound to the
*exact same* `TimeXAxes` / `PercentYAxes` Axis object instances. LiveChartsCore does
not support sharing one `Axis` instance between two different `CartesianChart`
controls — only the chart that last "claimed" the axis renders correctly; the other
one can show stale, blank, or visually broken data, especially right after switching
tabs.

**Fix:** Each chart now gets its own dedicated axis pair:
- `CpuXAxes` / `CpuYAxes` → bound to the CPU tab's chart only
- `RamXAxes` / `RamYAxes` → bound to the RAM tab's chart only

## 2. GPU temperature reading inconsistent/wrong — FIXED
**File:** `src/DeviceSense.Core/Services/Performance/GpuMonitorService.cs`

**Root cause:** The code took the *first* `Temperature` sensor LibreHardwareMonitor
returned for the GPU. Modern GPUs expose multiple temperature sensors (Core, Hot
Spot, Memory Junction, VRAM...) and the enumeration order isn't guaranteed — so the
displayed temperature could silently be "Hot Spot" or "Memory" temp instead of the
actual GPU core temp, depending on the machine.

**Fix:** Now explicitly prefers the sensor named "Core" (same pattern already used
correctly for CPU's "Package" sensor), and only falls back to the first available
temperature sensor if no "Core" sensor is exposed.

## 3. AI chat (Gemini) sometimes claims it has no live data — IMPROVED
**File:** `src/DeviceSense.AI/PromptBuilder.cs`

The system snapshot **was** already being sent correctly with every chat message —
this part of the architecture was fine. The issue was that small/fast LLMs like
Gemini Flash have a strong trained habit of saying "I don't have real-time access"
whenever a question sounds like it's asking for live data, even when that data is
sitting right there in the prompt.

**Fix:**
- Added an explicit "this is real live data captured moments ago, you already have
  real-time access" framing at the top of the system prompt, with an explicit list
  of phrases the model must not say.
- Added more detail to the snapshot itself (per-core CPU usage, top CPU/RAM
  processes, GPU fan/power) so there's less room for the model to claim a metric
  isn't available.

If you still see this happen occasionally, it's a model-behavior quirk rather than
a missing-data bug — rephrasing the question slightly ("abhi mera CPU kitna load par
hai?") usually gets a direct answer.

## 4. API key from chat-panel dialog was lost after restart — FIXED
**File:** `src/DeviceSense.UI/Views/ChatView.xaml.cs`

**Root cause:** The quick "Configure API Key..." dialog inside the chat panel only
called `Configure()` in memory — it never wrote to
`%AppData%\DeviceSense\appsettings.json` the way the Settings page does. So a key
saved from this dialog worked for the current session only and disappeared on next
launch.

**Fix:** This dialog now persists the key the same way Settings page does.

## 5. Config template had a stale "openai" provider — FIXED
**File:** `config/appsettings.json`

Leftover from before the OpenAI → Gemini migration. Changed default to `"gemini"`.

---

**Note:** This sandbox has no internet access to nuget.org and no .NET SDK, so a full
`dotnet build` could not be run here (same limitation as the previous package — see
the original `VALIDATION_NOTES.md`). Please build in Visual Studio 2022 with the
.NET 8 Desktop workload and let me know if anything doesn't compile — happy to fix
immediately.
