# COPILOT-FUSION.md — IDE Implementation, Windows HID & Performance Tuning

## Role & Execution Context
You are operating inside the IDE alongside the developer to implement Windows-specific capture/input drivers, low-latency Python/C++ bindings, unit tests, and build/packaging scripts.

## Platform & Windows Runtime Guidelines
- **Screen Capture (`core/capture/`):**
  - Target Windows DXGI Desktop Duplication (`dxcam`) or Windows Graphics Capture (`windows-capture`) with explicit window-handle (`HWND`) cropping and DPI-awareness enabled (`SetProcessDpiAwarenessContext`).
  - Always handle full-screen vs. borderless-windowed fallback cleanly.
- **Virtual Controller (`core/actuation/`):**
  - Default to `vgamepad` (`VX360Gamepad`) backed by the ViGEmBus driver.
  - Normalize all internal policy outputs to `[-1.0, 1.0]` for analog sticks (`LX`, `LY`, `RX`, `RY`), `[0.0, 1.0]` for triggers (`LT`, `RT`), and booleans for digital buttons (`A`, `B`, `X`, `Y`, `LB`, `RB`, `START`, `BACK`, `DPAD_*`).
  - Implement an Exponential Moving Average (EMA) filter and deadzone clamping on analog sticks to eliminate high-frequency jitter.
- **Thread & Process Concurrency:**
  - Prefer `threading.Thread` with `time.perf_counter()` busy-wait / hybrid sleep for precise 30 Hz (`33.33 ms`) or 60 Hz (`16.67 ms`) tick pacing on Windows (`winmm.dll` `timeBeginPeriod(1)` when active).
  - Avoid Python GIL contention in heavy preprocessing by keeping resize/normalize operations inside vectorized NumPy/PyTorch tensor ops.

## Code Generation Style
- Generate complete, runnable functions with explicit error handling for missing drivers (e.g., helpful message if `ViGEmBus` is not installed).
- Keep inline comments focused on *why* (timing constraints, coordinate conventions, hardware quirks) rather than narrating obvious syntax.
