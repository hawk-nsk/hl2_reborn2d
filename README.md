# Half-Life 2: New ReBorn 2D

A 2D beat-'em-up/platformer adaptation of the Half-Life 2: New ReBorn
concept (see the 3D prototype repo `hl2-new-reborn`). Non-commercial fan
project.

## Stack

- Godot 4.x (.NET build) + C#
- Everything is text-based (scenes are `.tscn`), so development runs
  over git exactly like the 3D prototype: agent writes code/scenes →
  GitHub → worker pulls → runs in the Godot editor → feedback back.

## Documentation

- [Design Document](./docs/DESIGN.md) — the 2D adaptation of the story
  and mechanics
- [Deployment & Workflow](./docs/DEPLOYMENT.md) — worker setup, testing
  checklist

## Repo Layout

- `scenes/` — Godot scenes (`.tscn`)
- `scripts/` — C# sources
- `docs/` — documentation (English only)
