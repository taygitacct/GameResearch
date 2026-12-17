# AGENT_RULES.md — Universal Rules & Guardrails for All AI Agents

This rulebook applies equally to all coding assistants, autonomous agents, and runtime models operating on this project (`Claude`, `Qwen`, `Gemini Hydrogen`, `Copilot Fusion`, `Cline`, etc.).

---

## Rule 1: Safety, Scope & Compliance
1. **Single-Player & Sandbox Only:** Never build packet injectors, memory writers, or automation targeting competitive online multiplayer games or software protected by kernel anti-cheat.
2. **Mandatory Emergency Kill-Switch:** No actuator module or live-play script may be merged or executed without an active global kill-switch (`F12`) that immediately neutralizes all virtual inputs and stops the control loop.
3. **Local-First Execution:** Default all model inference, telemetry storage, and training pipelines to local hardware. Do not introduce paid cloud APIs as required dependencies.

## Rule 2: Real-Time Loop Isolation
1. **Reflex Loop Budget (`<= 33 ms` at 30 Hz / `<= 16 ms` at 60 Hz):**
   - Forbidden inside the reflex loop: synchronous HTTP/VLM calls, blocking file writes, `time.sleep()` with coarse intervals, unbatched dynamic memory allocations.
2. **Async Planner Isolation:**
   - The VLM planner (`0.5–2 Hz`) and trajectory disk writer MUST run on separate worker threads/processes consuming snapshots from non-blocking queues (`maxsize=1`, drop-oldest policy).

## Rule 3: Standardized Data Contracts
All agents must respect these core data structures across modules:
- **`FramePacket`:** `timestamp_ns: int`, `frame_id: int`, `rgb_small: np.ndarray` (`224x224x3 uint8`), `rgb_full: Optional[np.ndarray]`.
- **`ActionCommand`:** `timestamp_ns: int`, `lx: float`, `ly: float`, `rx: float`, `ry: float`, `lt: float`, `rt: float`, `buttons: dict[str, bool]`, `source: Literal["human", "reflex", "planner_override"]`.
- **`PlannerDirective`:** `timestamp_ns: int`, `game_state: str`, `subgoal: str`, `stuck_recovery: bool`, `override_action: Optional[ActionCommand]`.

## Rule 4: Iterative R&D & Verification Protocol
1. **Plan -> Scaffold -> Test -> Benchmark:**
   - Before writing complex logic, define interfaces in `interfaces/` and config keys in `configs/`.
   - Every PR or agent iteration must include unit tests (`pytest`) that pass without requiring a GPU or live game window.
2. **Telemetry-Driven Tuning:**
   - Log loop tick duration, inference latency, and dropped-frame counts on every run.
   - Any change that increases p95 reflex loop latency above `25 ms` must be flagged and optimized before moving to the next roadmap phase.
3. **Documentation Sync:**
   - Whenever directory structure, data contracts, or CLI entrypoints change, update `autonomous-3d-game-ai-framework-plan.md` and the affected agent instruction files (`CLAUDE.md`, `QWEN.md`, `GEMINI-HYDROGEN.md`, `COPILOT-FUSION.md`) in the same commit/iteration.
