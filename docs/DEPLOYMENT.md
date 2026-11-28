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

## Testing M0 (current)

- Blue capsule player on a dark background, ground + two platforms.
- A/D move (acceleration + friction), Space jump (with coyote time),
  camera follows smoothly.
- Console prints stubs when pressing attack (J/LMB), interact (E),
  shard switch (T).
- Report anything that deviates (errors from the Godot console verbatim).

## Notes for the agent (Godot 4 + C#)

- Scenes are `.tscn` text — editable by hand; keep `load_steps` counts right.
- C# classes must be `partial` and match the file name.
- If the editor complains about missing `uid://` references, let it
  re-import once and commit the regenerated files.
- Default 2D gravity: 980 px/s² (project setting).
