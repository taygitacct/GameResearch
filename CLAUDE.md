# CLAUDE.md — Autonomous 3D Game-Playing AI Framework

## Project Overview
You are building a modular, local-first application wrapper around 3D PC games that allows an autonomous AI agent to perceive game state, execute real-time motor controls via virtual gamepad/HID, reason over menus/objectives via a VLM planner, and improve iteratively through offline reinforcement/imitation learning.

## Architectural Invariants (DO NOT VIOLATE)
1. **Strict Dual-Loop Separation:**
   - **Fast Reflex Loop (`30–60 Hz`):** Must remain strictly non-blocking (< 16–33 ms budget). Never call synchronous VLM endpoints, disk I/O, or heavy OCR inside the reflex tick.
   - **Slow Planner Loop (`0.5–2 Hz`):** Runs asynchronously via worker thread/process (`asyncio` or `multiprocessing`). Communicates with the reflex loop exclusively through thread-safe atomic state objects or lock-free ring buffers.
2. **Safety Kill-Switch:** Every runner or harness entrypoint MUST bind an OS-level global emergency stop hotkey (default: `F12` or `Ctrl+Shift+Esc`) that immediately zeroes all virtual gamepad axes/buttons (`vgamepad`) and halts inference.
3. **Offline / Anti-Cheat Safety:** Never write code targeting online multiplayer executables or bypassing kernel-level anti-cheat drivers. Restrict capture (`dxcam` / WGC) and virtual HID (`ViGEmBus`) to single-player offline games or open-source sandboxes.
4. **VRAM Discipline:** Assume a 12 GB VRAM consumer GPU running both the 3D game and local inference. Always support 4-bit quantized VLM endpoints (OpenAI-compatible local API via Ollama/`llama.cpp`) and configurable capture downsampling (`224x224` / `256x256`).

## Canonical Repository Structure
```text
game-agent-framework/
├── configs/                 # YAML configs (capture, controller mappings, model endpoints, VRAM budgets)
├── core/
│   ├── capture/             # DXGI / Windows Graphics Capture & frame ring buffer
│   ├── actuation/           # ViGEmBus virtual Xbox 360 controller & keyboard fallback + kill-switch
│   ├── reflex/              # Fast policy inference (NitroGen / SmolVLA / ONNX / PyTorch)
│   ├── planner/             # Async VLM planner (Qwen3-VL), stuck detector, HUD/OCR parser
│   ├── memory/              # Trajectory & reward dataset recorder (Parquet / HDF5)
│   └── training/            # Offline Behavior Cloning (BC) & AWR fine-tuning pipelines
├── interfaces/              # Abstract base classes (BaseCapture, BaseActuator, BasePolicy, BasePlanner)
├── scripts/                 # CLI entrypoints: record_human.py, run_agent.py, train_offline.py
├── tests/                   # Unit tests, mock frame/gamepad tests, latency benchmarks
├── CLAUDE.md
├── QWEN.md
├── GEMINI-HYDROGEN.md
├── COPILOT-FUSION.md
└── AGENT_RULES.md
```

## Coding & Engineering Standards
- **Language & Typing:** Python 3.11+ with strict type annotations (`typing`, `dataclasses` or `pydantic` v2 for configs/schemas).
- **Zero-Copy & Low Latency:** Pass frames as contiguous `numpy.ndarray` (`uint8`, RGB) or pinned PyTorch tensors; avoid repeated PIL/base64 conversions in the hot loop.
- **Interface-First Development:** Implement abstract interfaces in `interfaces/` before concrete drivers so hardware/game backends can be mocked in CI/tests without a GPU or game window.
- **Structured Planner Output:** Enforce strict JSON schema validation on all VLM planner responses (`state`, `subgoal`, `confidence`, `override_action`).

## Current Implementation Workflow
1. Always check `AGENT_RULES.md` and the current roadmap phase before adding dependencies.
2. When adding a module, write a corresponding deterministic test in `tests/` using synthetic frames and a mock actuator.
3. Measure and log p50/p95/p99 loop latency whenever touching `core/capture/`, `core/reflex/`, or `core/actuation/`.
