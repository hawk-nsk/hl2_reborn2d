# Design Document — Half-Life 2: New ReBorn 2D

A 2D adaptation of the Half-Life 2: New ReBorn concept (full story in the
3D prototype's `VERTICAL_SLICE_GDD.md`). Genre: beat-'em-up/platformer in
the spirit of **Battletoads & Double Dragon**, with the multiverse-shard
mechanics of New ReBorn as the core twist.

## 1. Why 2D

- Scenes are built in minutes (tilemaps vs. 3D blockouts)
- No character models/rigs needed: sprites + frames
- The shard mechanic reads even better in 2D (layer swaps)
- Fast iteration = the whole story is feasible

## 2. Core Mechanics (mapped from the 3D GDD)

| 3D prototype | 2D version |
|---|---|
| Reality shards A/B/C (T-switch) | TileMap **layers**: pressing T swaps collision+visual layers (like Titanfall 2's time-shift) |
| Portal Glove: two portals between shards | Two markers on walls/floors in different shard layers; touching one swaps your coordinates AND the shard layer. Momentum kept (2D velocity vector) |
| Grav-gun hold / carry (E) | Carry objects overhead (Battletoads-style), throw with attack |
| Entangled Twins (clone in other shard) | **Action recording**: your clone replays your previous run in the other shard, pressing the button you can't reach (Braid/Crowsworn style) |
| Infinite fall loop (portal above/below) | Two portals stacked across shards = freefall acceleration; launch pads |
| Energy cube + socket | Same, 2D physics object through portals |
| Crowbar/pistol combat | Beat-'em-up combos: light attack, launcher, drop-kick; headcrab swarm = classic brawler crowd |

## 3. Structure

- **Prologue: Borei** — cutscene-ish scripted level (Alyx frees Gordon)
- **Chapter 1: Awakening** — Black Mesa ruins; basic platforming, combat
  tutorial, HEV pickup, Portal Glove pickup
- **Chapter 2: The Seam** — introduce shard switching + first portal puzzles
- **Chapter 3: Nomads** — combat focus, new enemy types, chase set-piece
- **Chapter 4: Twinning** — the clone mechanic levels
- **Chapter 5: The Core** — finale mixing all mechanics; ending choice
  (three endings, same as the design doc)

Each chapter = one self-contained scene with tilemap layers:
`Base` (shared), `ShardA` (ruined), `ShardB` (intact), `FX`, `Enemies`.

## 4. Combat (Battletoads & DD flavor)

- Move / jump / attack (J or LMB), interact (E), shard switch (T)
- Combo: light → light → launcher (juggle enemies in the air)
- Weapons found on levels: crowbar (fast), pistol (ranged), portal glove
  (utility slot, replaces attack with portal placement)
- Enemies: headcrabs (jumpers), headcrab zombies (brawlers),
  Nomads (shielded, need the launcher), turrets (dodge set-pieces)
- Battletoads-style set-pieces: a rideable antlion chase, a collapsing
  bridge descent, the "infinite fall" vertical level using stacked portals

## 5. Art Direction

- Pixel-art, 32x32 tiles, dark desert palette (New Mexico dusk) with
  cyan/orange portal accents — same colors as the 3D prototype
- Placeholder art: colored rectangles (current state) → free pixel packs
  (Kenney, itch.io) → custom art pass last

## 6. Milestones

| M | Deliverable |
|---|---|
| M0 | Repo skeleton, player movement, test level (current) |
| M1 | Combat: attack, hitboxes, headcrab enemy, HP system |
| M2 | Shard layers (T-switch) + visual feedback |
| M3 | Portals between shards, cube + socket puzzle |
| M4 | Chapter 1 vertical slice (full level, 3 endings hooks) |
| M5 | Twin recording mechanic, set-pieces, polish |
