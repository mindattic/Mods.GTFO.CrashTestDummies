# Code ledger: Mods.GTFO.CrashTestDummies

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`powershell -File MindAttic.Agency/shared/buildup/code-ledger.ps1 -Repo Mods.GTFO.CrashTestDummies`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 20 of 20 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `build.ps1` | G.CTD-T71 | assigned | developer build and Thunderstore package (S1.3.3) |
| `src/GTFO.CrashTestDummies.Core/DummySelector.cs` | G.CTD-T61 | assigned | which enemy every trigger spawns (filter, weakest): serves all of F1.1 |
| `src/GTFO.CrashTestDummies.Core/SpawnGate.cs` | G.CTD-T62 | assigned | the drop scatter runs once per level, host only |
| `src/GTFO.CrashTestDummies.Core/SpawnPicker.cs` | G.CTD-T61 | assigned | distance band and spacing for every trigger: serves all of F1.1 |
| `src/GTFO.CrashTestDummies/AmbientSpawner.cs` | G.CTD-T74 | assigned | ambient trickle (S1.1.3); its loop rebuilt onto LevelLoop |
| `src/GTFO.CrashTestDummies/Config.cs` | G.CTD-T73 | assigned | the master switch only, since G.CTD-T76 moved every feature's settings to the feature |
| `src/GTFO.CrashTestDummies/CoroutineHost.cs` | G.CTD-T69 | assigned | the host object level routines run on |
| `src/GTFO.CrashTestDummies/CoroutineSafety.cs` | G.CTD-T69 | assigned | a level routine's exception stops only that routine |
| `src/GTFO.CrashTestDummies/DoorAmbush.cs` | G.CTD-T63 | assigned | alarm door ambush |
| `src/GTFO.CrashTestDummies/EnemyCleanup.cs` | G.CTD-T74 | assigned | population tracking and recycling (S1.2.1, S1.2.2); loop and recycle step rebuilt (LevelLoop, TryRecycle) |
| `src/GTFO.CrashTestDummies/EnemySpawner.cs` | G.CTD-T61 | assigned | the one scatter every trigger uses (F1.1); it asks the population for room (G.CTD-T76) |
| `src/GTFO.CrashTestDummies/LevelLoop.cs` | G.CTD-T74 | assigned | the one periodic level loop (rebuilt from three copies) |
| `src/GTFO.CrashTestDummies/LevelPatches.cs` | G.CTD-T75 | assigned | E1's membrane: starts every trigger and loop with the level and ends them with it |
| `src/GTFO.CrashTestDummies/LevelRoutines.cs` | G.CTD-T69 | assigned | level-scoped routines, all stopped when the level ends |
| `src/GTFO.CrashTestDummies/PerformanceGuard.cs` | G.CTD-T74 | assigned | framerate safety valve (S1.2.2); its loop rebuilt onto LevelLoop |
| `src/GTFO.CrashTestDummies/Plugin.cs` | G.CTD-T75 | assigned | E1's membrane: binds every feature and patches the game |
| `src/GTFO.CrashTestDummies/Visibility.cs` | G.CTD-T65 | assigned | never seen popping: the shared can-any-player-see check |
| `tests/GTFO.CrashTestDummies.Core.Tests/DummySelectorTests.cs` | G.CTD-T61 | assigned | tests of DummySelector |
| `tests/GTFO.CrashTestDummies.Core.Tests/SpawnGateTests.cs` | G.CTD-T62 | assigned | tests of SpawnGate |
| `tests/GTFO.CrashTestDummies.Core.Tests/SpawnPickerTests.cs` | G.CTD-T61 | assigned | tests of SpawnPicker |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `build.ps1` | accounted | G.CTD-T71 | assigned |  |
| `src/GTFO.CrashTestDummies.Core/DummySelector.cs` | accounted | G.CTD-T61 | assigned |  |
| `src/GTFO.CrashTestDummies.Core/SpawnGate.cs` | accounted | G.CTD-T62 | assigned |  |
| `src/GTFO.CrashTestDummies.Core/SpawnPicker.cs` | accounted | G.CTD-T61 | assigned |  |
| `src/GTFO.CrashTestDummies/AmbientSpawner.cs` | accounted | G.CTD-T74 | assigned |  |
| `src/GTFO.CrashTestDummies/Config.cs` | accounted | G.CTD-T73 | assigned |  |
| `src/GTFO.CrashTestDummies/CoroutineHost.cs` | accounted | G.CTD-T69 | assigned |  |
| `src/GTFO.CrashTestDummies/CoroutineSafety.cs` | accounted | G.CTD-T69 | assigned |  |
| `src/GTFO.CrashTestDummies/DoorAmbush.cs` | accounted | G.CTD-T63 | assigned |  |
| `src/GTFO.CrashTestDummies/EnemyCleanup.cs` | accounted | G.CTD-T74 | assigned |  |
| `src/GTFO.CrashTestDummies/EnemySpawner.cs` | accounted | G.CTD-T61 | assigned |  |
| `src/GTFO.CrashTestDummies/LevelLoop.cs` | accounted | G.CTD-T74 | assigned |  |
| `src/GTFO.CrashTestDummies/LevelPatches.cs` | accounted | G.CTD-T75 | assigned |  |
| `src/GTFO.CrashTestDummies/LevelRoutines.cs` | accounted | G.CTD-T69 | assigned |  |
| `src/GTFO.CrashTestDummies/PerformanceGuard.cs` | accounted | G.CTD-T74 | assigned |  |
| `src/GTFO.CrashTestDummies/Plugin.cs` | accounted | G.CTD-T75 | assigned |  |
| `src/GTFO.CrashTestDummies/Visibility.cs` | accounted | G.CTD-T65 | assigned |  |
| `tests/GTFO.CrashTestDummies.Core.Tests/DummySelectorTests.cs` | accounted | G.CTD-T61 | assigned |  |
| `tests/GTFO.CrashTestDummies.Core.Tests/SpawnGateTests.cs` | accounted | G.CTD-T62 | assigned |  |
| `tests/GTFO.CrashTestDummies.Core.Tests/SpawnPickerTests.cs` | accounted | G.CTD-T61 | assigned |  |
