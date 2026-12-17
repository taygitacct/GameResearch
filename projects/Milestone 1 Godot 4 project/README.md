# Milestone 1 Starter Kit — *Apex Compound* (Godot 4 + C#)

## Quick Setup Instructions
1. Create a new **Godot 4.3+ (.NET)** 3D project named `ApexCompound`.
2. Copy the `src/` and `data/` folders from this starter kit into your project root.
3. Attach `RaycastCarController.cs` to a `RigidBody3D` node with 4 `RayCast3D` children (`WheelFL`, `WheelFR`, `WheelRL`, `WheelRR`).
4. Run the headless math verification via `dotnet test` or call `PICalculator.CalculatePI(...)` and `AssemblySlotting.Assemble(...)` on startup.
