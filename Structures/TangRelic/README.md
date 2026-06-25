# Tang Relic StructureHelper Templates

This directory is reserved for StructureHelper exports for the Tang Relic palace.

Expected files:

```text
Structures/TangRelic/
  TangPalace_Main_A.shstruct
  TangPalace_Main_B_CollapsedRoof.shstruct
  TangPalace_Main_C_BuriedLeft.shstruct
```

Template contract:

- Size target: `64 x 40` tiles.
- Top-left anchor: the upper-left corner of the exported palace footprint.
- Seal core offset: `(+36, +26)` from the template top-left.
- The template should include the readable palace architecture: tiled roof, eaves, dougong band, column rhythm, stone base, and main hall walls.
- Do not place `TangSealCore` in the template yet. The generator places it after the structure so boss behavior stays centralized in code.
- Use placeholder tiles from `Content/Tiles` until dedicated roof/eave/dougong tiles are implemented.
- Keep terrain, ore, rubble, vines, and final collapse blending out of the template. Those remain worldgen post-processing.

Workflow:

1. Run `tools/structurehelper/install_structurehelper.ps1` if StructureHelper needs to be reinstalled.
2. Build the palace in-game using ZuwuLegacy tiles and StructureHelper tools.
3. Export each variant to this directory using the exact filenames above.
4. Update `Common/Worldgen/TangRelicStructureTemplates.cs` if size or core offset changes.
5. Run `tools/worldgen/run_structurehelper_smoke.ps1` and check `Tang Relic placed StructureHelper template`.

The project still compiles without StructureHelper installed. The bridge uses a runtime soft dependency: when StructureHelper and a matching `.shstruct`/`.shmstruct` file are present, it calls the StructureHelper 3.x generation API; until the template files are exported, worldgen intentionally falls back to the procedural generator.
