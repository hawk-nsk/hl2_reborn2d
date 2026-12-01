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

1. Install **Godot 4.x with .NET support** (the GREY icon in recent
   builds - the standard/blue one has no C#): https://godotengine.org
2. Install the **.NET SDK 8.x** (x64) BEFORE the first project open:
   https://dotnet.microsoft.com/download - the *SDK*, not just the
   Runtime. Without it the C# build fails with
   `FileNotFoundException: Microsoft.Build` from GodotTools.
   Verify in a terminal: `dotnet --version` prints 8.x.
3. `git clone https://github.com/hawk-nsk/hl2_reborn2d.git`
4. Open the project: Godot (the .NET build, restarted AFTER installing
   the SDK) → Import → select `project.godot`.
5. On first open the editor generates `*.csproj` / `*.sln` — commit them.
6. Press **Build** (top right), wait for "Build succeeded", then
   **Play** (F5).

## Testing M2 (current)

- Blue capsule player, HUD top-left, three purple headcrabs.
- **Reality shards (T key):** no weapon needed - the switch is global.
  The level geometry now exists in TWO variants:
  - **Shard A** (default): dark background, brown ruined platforms at
    (320,240) and (-320,160), warm floor.
  - **Shard B**: teal-green background, clean floor, **different route**:
    higher teal platforms at (320,120) and (-320,60), a wall at (640,300)
    and a pillar at (-640,300) that DON'T exist in A.
  - Pressing `T` swaps them: cyan flash, camera shake, console
    `reality shard switched to 'B'`. Colliders swap too - you can stand
    on A platforms, switch, and fall onto B geometry.
- M1 regression: 3-hit combo (J/LMB) with launcher, headcrab AI, HP HUD,
  death/respawn all still work. E prints the M3 stub.

## Notes for the agent (Godot 4 + C#)

- Scenes are `.tscn` text — editable by hand; keep `load_steps` counts right.
- C# classes must be `partial` and match the file name.
- If the editor complains about missing `uid://` references, let it
  re-import once and commit the regenerated files.
- Default 2D gravity: 980 px/s² (project setting).
