# Deployment & Workflow

Same workflow as the 3D prototype:

```
[This machine] --git push--> [GitHub] --git pull--> [Worker (Godot)]
                                                             |
                                            run result / errors / video
                                                              v
                                                       [feedback to agent]
```

## Worker Setup (once)

1. Install **Godot 4.x (.NET edition)** — the version with C# support
   (blue icon, not the standard grey one): https://godotengine.org
   Also install the .NET SDK if not present.
2. `git clone https://github.com/hawk-nsk/hl2_reborn2d.git`
3. Open the project: Godot → Import → select `project.godot`.
4. On first open the editor generates `*.csproj` / `*.sln` — commit them.
5. Press **Play** (F5). The main scene must run.

## Testing M1 (current)

- Blue capsule player, dark level, ground + two platforms.
- **HUD** top-left: `HP: 100/100`.
- **Movement:** A/D (acceleration + friction), Space jump (coyote time),
  smooth camera.
- **Combat (J or LMB):** 3-hit combo - light, light, LAUNCHER. Each swing
  logs `swing N hit X target(s)`. The launcher knocks headcrabs flying.
  Combo: press attack again mid-swing (after the strike lands) to chain.
- **Headcrabs:** three purple ones (at x ~500, -480, 760). 20 HP each
  (two lights + launcher kills). They hop toward you and bite for 8:
  log `player took 8 damage`, knockback, red flash, i-frames 0.8s.
- **Death:** at 0 HP the player greys out and respawns at the level start
  with full HP after ~1.2s.
- E / T still print stubs (M2).

Console errors (from Godot's Output) verbatim if anything breaks.

## Notes for the agent (Godot 4 + C#)

- Scenes are `.tscn` text — editable by hand; keep `load_steps` counts right.
- C# classes must be `partial` and match the file name.
- If the editor complains about missing `uid://` references, let it
  re-import once and commit the regenerated files.
- Default 2D gravity: 980 px/s² (project setting).
