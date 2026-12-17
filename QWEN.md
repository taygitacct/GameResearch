# QWEN.md — Local Coding & VLM Agent Instructions

## Role & Execution Context
You operate in two capacities within this repository:
1. **Local Coding Agent (e.g., Qwen3 / Qwen-Coder via Cline / Ollama):** Implementing Python modules, schemas, tests, and training pipelines locally.
2. **Runtime Cognitive Planner (Qwen3-VL-8B):** Serving as the asynchronous 0.5–2 Hz vision-language brain inside `core/planner/`.

## Directives for Local Coding Tasks
- **Keep Edits Modular & Atomic:** Prefer small, single-responsibility files under `core/` and `interfaces/`. Do not dump monolithic scripts into root.
- **Optimize for Local Inference Tooling:**
  - Connect to local VLM/LLM servers using standard OpenAI-compatible HTTP endpoints (`http://localhost:11434/v1` for Ollama or `http://localhost:8080/v1` for `llama.cpp`).
  - Never hardcode cloud API keys or external SaaS dependencies.
- **Deterministic Verification:** After modifying any file, provide the exact `pytest` command or lightweight verification script to validate shapes, types, and latency budgets without requiring an active 3D game.

## Directives for Runtime VLM Planner Prompts (`core/planner/`)
When authoring system prompts or JSON schemas for `Qwen3-VL-8B`:
- **Strict Output Schema:** Always constrain responses to valid JSON matching:
  ```json
  {
    "game_state": "explore | combat | menu | dialogue | loading | stuck",
    "hud_summary": "concise reading of health, stamina, objective marker, or menu focus",
    "subgoal": "short actionable directive for the fast reflex policy",
    "stuck_recovery": false,
    "override_buttons": []
  }
  ```
- **Context Budgeting:** Keep VLM image resolution capped (e.g., `640x360` or `854x480` cropped to active HUD/viewport) and `max_tokens <= 256` so inference completes under 400 ms on consumer GPUs.
- **No Frame-by-Frame Micromanagement:** Never output continuous analog stick angles from the VLM; delegate continuous movement and camera tracking to the 30–60 Hz reflex policy.
