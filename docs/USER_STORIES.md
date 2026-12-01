---
codex: 1
project: Mods.GTFO.CrashTestDummies
code: G.CTD
layer: stories
status: living
updated: 2026-10-16
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# Mods.GTFO.CrashTestDummies — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| G.CTD-T1 | 2026-10-16 | docs | closed | Start the permanent ticket log in the workflow database | — |
| G.CTD-T2 | 2026-10-16 | chore | closed | install.ps1 adds this repo's 15 .prose/commands stubs, AGENTS.md pointer for the shared global commands, so any LLM client finds them | mindattic-agent-standard/install.ps1 run 2026-10-16 |
| G.CTD-T3 | 2026-10-16 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | 47588d8 |
| G.CTD-T4 | 2026-10-16 | chore | closed | Run the full unit test suite and fix every failure (each under its own fix ticket) until it passes; put the passing run in --ref. No test project: close this wont-do saying so | dotnet test tests/GTFO.CrashTestDummies.Core.Tests on main dd06ea0: Passed 27, Failed 0, Skipped 0 |
| G.CTD-T5 | 2026-10-16 | chore | closed | Clean up code and docs: remove dead code, stale comments and outdated or duplicated docs, and simplify where behaviour doesn't change (/simplify); tests stay green | bc8892f |
| G.CTD-T6 | 2026-10-16 | docs | closed | Bring README.md up to date with the code as it is now (what it is, setup, usage, commands, current state), following codex-standard/README-STYLE.md; README.htm regenerated if the repo has one | 5e3282e |
| G.CTD-T7 | 2026-10-16 | chore | closed | Add .gitignore, README.md, build.ps1, docs, package, reference, src, tests | — |
| G.CTD-T8 | 2026-10-17 | feature | closed | Spawn 100 sleeping Strikers (the most basic enemy) 10-100 m from the drop point instead of a mix of sleeper types, as the user asked | SpawnPickerTests; DummySelectorTests.StrikerSleeperFilter_PicksThePlainStrikerSleeper |
| G.CTD-T9 | 2026-10-18 | fix | closed | DoorAmbush.cs:27 only fires on a direct Closed_LockedWithChainedPuzzle_Alarm -> Open change, but alarm doors pass through ChainedPuzzleActivated/Unlocked/Opening first, overwriting the stored previous status, so the ambush likely never fires | 1059647 |
| G.CTD-T10 | 2026-10-18 | fix | closed | Visibility.cs:36 (used by EnemyCleanup.cs:61 and spawning) the eye-to-feet Linecast on default layers hits the enemy's own colliders or the floor at the end point, so visible dummies count as hidden: cleanup despawns Strikers in plain view and spawns can pop in visibly | c301a39 |
| G.CTD-T11 | 2026-10-18 | fix | closed | EnemyCleanup.cs:58-64 recycles by age and visibility only, never checking awake/damaged/chasing, so dummies woken by combat (or any when SpawnAsSleepers=false) vanish mid-fight | a849a6a |
| G.CTD-T12 | 2026-10-18 | fix | closed | EnemySpawner.cs:70-78 free room is computed once before the spawn loop (which yields every 5 spawns), so a door ambush and an ambient scatter running together can exceed the population cap | 41a6719 |
| G.CTD-T13 | 2026-10-18 | fix | closed | LevelPatches.cs:64-70 / AmbientSpawner.cs:29 no exception handling in the spawn/cleanup coroutines: one throw in the startup scatter stops ambient spawning and cleanup for the whole level | b4a214e |
| G.CTD-T14 | 2026-10-18 | fix | closed | LevelPatches.cs:21-41 spawn/cleanup loops are only stopped at the next level build, so they keep running (and can spawn) on the expedition success/fail screen | 7b14f62 |
| G.CTD-T15 | 2026-10-18 | fix | closed | DoorAmbush.cs, Visibility.cs and EnemyCleanup.cs were another session's uncommitted new files; committing them with the G.CTD-T9/T10/T11 fixes (1059647, c301a39, a849a6a) broke the build at HEAD. Untracked again: they stay on disk, now carrying those three fixes, and land with that work | 19efa01 |
| G.CTD-T16 | 2026-10-18 | feature | closed | Add alarm-door ambush, periodic ambient scatter, and population cleanup so the drop-point scatter keeps refilling instead of a one-time dump (SpawnAround, DoorAmbush, AmbientSpawner, EnemyCleanup, Visibility, new Ambush/Ambient/Cleanup settings) | 097fde3 |
| G.CTD-T17 | 2026-10-18 | feature | closed | Shared Insert/Delete infinite ammo/health toggles imported from GTFO.EZ (Shared/, published by GTFO.EZ tools/publish-shared.ps1) - user request 2026-10-18 | 59d3087 |
| G.CTD-T18 | 2026-10-18 | fix | closed | Shared code from GTFO.EZ (G.EZ-T67/T68): one warden-message flag across mods that can't get stuck, owner skips mods without shared code | — |
| G.CTD-T19 | 2026-10-18 | fix | closed | Visibility.cs:29-31 skipped every player without an FPSCamera, i.e. every client and bot on the host, so dummies could spawn or be recycled in plain view of them; they now count as looking every way, hidden only by line of sight | 9e77df1 |
| G.CTD-T20 | 2026-10-18 | fix | closed | DoorAmbush.cs:22 ignored General.Enabled, so alarm doors still spawned ambushes with the mod's master switch off | 77ad3d4 |
| G.CTD-T21 | 2026-10-18 | fix | closed | DoorAmbush.cs:55-81 picked the door's 'far side' as the gate node farther from a player within 15 m (or the door), so with players already past the door or none nearby the ambush could land on the players' own side; it now uses the room the gate leads into (m_linksTo, checked against LG_Zone.m_sourceGate) | e627643 |
| G.CTD-T22 | 2026-10-18 | fix | closed | AmbientSpawner.cs:20 / EnemyCleanup.cs:50 an interval setting of 0 or less ran a full scatter or cleanup sweep every frame (now at least 1 s), and EnemySpawner.cs:86-87 ran the raycasting visibility filter on every gathered spot, even ones outside the distance band (now band first) | d106e6c |
| G.CTD-T23 | 2026-10-18 | fix | closed | LevelPatches.cs:36-42, 85-86, DoorAmbush.cs:43 coroutines could outlive their level: StartupSequence started the ambient/cleanup loops even after StopRoutines ran mid-scatter, door ambush coroutines were never tracked or stopped, and aborting to the lobby stopped nothing; now every level coroutine is tracked and stopped on leaving InLevel, with a run counter checked after every wait | a444973 |
| G.CTD-T24 | 2026-10-18 | fix | closed | README.md 'How it works' said only door ambush and ambient use the visibility filter (all three triggers do) and that DoorAmbush remembers each door's previous eDoorStatus (it only remembers which doors were alarm-locked); package/README.md had neither claim | 68c15c9 |
| G.CTD-T25 | 2026-10-18 | chore | closed | Shared code republished from GTFO.EZ: SharedOwner.Order now lists GTFO.AbsurdItems | 41368bd |
| G.CTD-T26 | 2026-10-18 | feature | closed | Master switch: [0. Mod] Enabled as the cfg's first entry; off means the mod loads nothing (user request) | — |
| G.CTD-T27 | 2026-10-18 | feature | closed | Shared code republished from GTFO.EZ: SharedOwner treats a switched-off GTFO.* mod as not installed, IsActive/TryGetSetting helpers | a00882c |
| G.CTD-T28 | 2026-10-18 | fix | closed | Leaving a level stops only the top-level coroutines: a scatter yielded as a nested IEnumerator (startup scatter, ambient scatter) runs as its own Unity coroutine and keeps spawning after the level ends | — |
| G.CTD-T29 | 2026-10-18 | fix | closed | Docs say cleanup recycles any dummy alive 5+ min and out of sight; the code also skips any that's hurt or aggressive (so with SpawnAsSleepers off none are recycled) | — |
| G.CTD-T30 | 2026-10-18 | fix | closed | Shared code from GTFO.EZ (G.EZ-T72/T75): warden message never cuts the game's own short; infinite-health check can't throw | — |
| G.CTD-T31 | 2026-10-18 | chore | closed | Shared code republished from GTFO.EZ: SharedOwner.Order uses the renamed GTFO.EZ.Absurd* GUIDs | 7eec910 |
| G.CTD-T32 | 2026-10-18 | fix | closed | Shared code from GTFO.EZ (G.EZ-T78/T79): WardenMessage became MessageHelper; Insert/Delete announce in the event log | — |
| G.CTD-T33 | 2026-10-19 | fix | closed | CoroutineSafety.Run didn't guard nested routines: the startup scatter's SpawnAround ran as an unguarded Unity child coroutine, so its exceptions escaped the safety wrapper (fixed in working tree, uncommitted) | CoroutineSafety.Run nested guard; CrashTestDummies.Core.Tests 27/27 |
| G.CTD-T34 | 2026-10-19 | docs | closed | README review: startup scatter's CoroutineSafety guard and the Shared folder's MessageHelper (user request) | README.md |
| G.CTD-T35 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| G.CTD-T36 | 2026-10-19 | fix | closed | A host that enters the level without a local player agent spent the once-per-expedition gate and returned before marking the expedition started, so the ambient and cleanup loops never ran that expedition, not even after a checkpoint reload; now the loops start and only the drop-point scatter is skipped | 47588d8 |
| G.CTD-T37 | 2026-10-20 | chore | closed | Bump GTFO.CrashTestDummies to v4.0.0 for release: changelog for the no-local-player loops fix (user request) | 9d3aad3 |
| G.CTD-T38 | 2026-10-20 | docs | closed | Publish GTFO.CrashTestDummies docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/GTFO.CrashTestDummies/ returns 200. Depends on MAT-T8. | — |
| G.CTD-T39 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| G.CTD-T40 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| G.CTD-T41 | 2026-10-24 | chore | closed | Joins the GTFO.EZ family's v17 release: removes Insert/Delete infinite ammo/health (out of scope, drops the GTFO.EZ.Shared submodule dependency entirely), fixes a missing exception guard in the cleanup loop, refreshes the README | EnemyCleanup.cs |
| G.CTD-T42 | 2026-10-26 | feature | closed | Lower the default population cap to 100 and add a framerate-based Performance Guard that recycles unseen dummies when FPS dips, so the mod self-manages instead of risking becoming a hindrance to gameplay; bump to v18 and repackage dist | PerformanceGuard.cs |
| G.CTD-T43 | 2026-11-01 | chore | closed | Rename repo to Mods.GTFO.CrashTestDummies for mod organization (GitHub + folder + refs) | 778d3bc4022642205fa1300eb41626c063219863 |
| G.CTD-T44 | 2026-11-01 | chore | closed | Cut v19 release: bump VERSION/manifest, rebuild and repackage dist/ | 3ee513a on main; dotnet build 0 warnings/0 errors; dist/GTFO.CrashTestDummies-19.0.0.zip built |
| G.CTD-T45 | 2026-11-02 | docs | closed | Adopt MindAttic.Agency docs-site pipeline, publish README to GitHub Pages (HOUSE-LAW-14) | — |
| G.CTD-T46 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| G.CTD-T47 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (door-ambush spawn through the error guard, validate AmbientCountMin<=Max) | — |
| G.CTD-T48 | 2026-11-05 | chore | closed | Bump BepInExPack_GTFO dependency to 3.2.4 and release v20.0.0 | already done: ef0380d (v20.0.0, BepInExPack 3.2.4) |
| G.CTD-T49 | 2026-11-05 | docs | closed | Audit README(s) for accuracy against current code/config and v20 release | already done: 023b67c (README v20 audit) |
| G.CTD-T50 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| G.CTD-T51 | 2026-11-10 | chore | closed | Adopt the shared docs-site pipeline: turn on GitHub Pages | — |
| G.CTD-T52 | 2026-11-17 | docs | closed | Update USER_STORIES.md | — |
| G.CTD-T53 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt loop, no concrete defect |
| G.CTD-T54 | 2026-11-27 | feature | closed | The overview and the Thunderstore page send players to the listing, with build-from-source kept for contributors | children done |
| G.CTD-T55 | 2026-11-27 | feature | closed | Players find and install CrashTestDummies from its Thunderstore listing | children done |
| G.CTD-T56 | 2026-11-27 | docs | closed | docs/overview.md Try-it line: install GtfoCrashTestDummies from https://thunderstore.io/c/gtfo/p/MindAttic/GtfoCrashTestDummies/ instead of building it; keep build.ps1 as the developer path | 33f7e94 |
| G.CTD-T57 | 2026-11-27 | feature | wont-do | MS-68 check #2 (exists) fails: Thunderstore listing MindAttic/GtfoCrashTestDummies shows the milestone release | portfolio reset: covered by the milestone's own tasks; the check passes when they are done (steward does not re-propose a declined check ticket) |
| G.CTD-T58 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | 00425bd |
| G.CTD-T59 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| G.CTD-T60 | 2026-11-30 | feature | closed | Built: sleeping Strikers scattered through the level, capped and recycled, published on Thunderstore | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T61 | 2026-11-30 | feature | closed | Built: three spawn triggers that never pop enemies in or out in view | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T62 | 2026-11-30 | feature | closed | As a host, I want 100 sleeping Strikers scattered 10-100 m from the landing 2 s after the drop, with the drop area clear | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T63 | 2026-11-30 | feature | closed | As a host, I want 20 more scattered past each alarm door when it opens, once per door | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T64 | 2026-11-30 | feature | closed | As a host, I want 50-100 more scattered around me every 60 s | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T65 | 2026-11-30 | feature | closed | As a player, I want dummies spawned and removed only where no player can see, so that nothing pops in or out | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T66 | 2026-11-30 | feature | closed | Built: a population cap with recycling and a framerate valve, host-only and level-scoped | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T67 | 2026-11-30 | feature | closed | As a host, I want at most 100 dummies alive and untouched out-of-sight ones over 5 minutes old recycled, so that the level stays fresh | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T68 | 2026-11-30 | feature | closed | As a host, I want out-of-sight dummies recycled at once when the average framerate drops below 45, so that the mod can't make the game chug | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T69 | 2026-11-30 | feature | closed | As a player, I want only the host to spawn or recycle and every routine to stop when the level ends | built: v20.0.0 on Thunderstore (ef0380d); docs/overview.md Features |
| G.CTD-T70 | 2026-11-30 | feature | closed | Built: GtfoCrashTestDummies on Thunderstore | built: https://thunderstore.io/c/gtfo/p/MindAttic/GtfoCrashTestDummies/ |
| G.CTD-T71 | 2026-11-30 | feature | closed | A developer builds the plugin into the mod-manager profile and packages the Thunderstore zip, Core DLL included, with build.ps1 | built: 272dbba (build.ps1) |
| G.CTD-T72 | 2026-11-30 | feature | closed | Built: the mod is switched on or off from its config | built: 3bf354b (G.CTD-T26) |
| G.CTD-T73 | 2026-11-30 | feature | closed | As a host, I want [0. Mod] Enabled, the cfg's first entry, to turn the whole mod off (no patches, no dummies), with a saved v3 [General] Enabled=false carried over | built: 3bf354b (G.CTD-T26) |
| G.CTD-T74 | 2026-11-30 | chore | closed | Abstract and rebuild the host's periodic level loops: AmbientSpawner, EnemyCleanup.Routine and PerformanceGuard each repeat the same skeleton (interval floored at 1 s, level-current check, enabled-and-host gate, guarded pass); one LevelLoop owns it and each supplies only its pass, and cleanup's two despawn paths share one hide-check-and-recycle step | 783e9f1 |
| G.CTD-T75 | 2026-11-30 | feature | closed | Membrane of E1: Plugin binds every feature's settings and patches the game; LevelPatches starts the drop scatter, the door ambush and the ambient, cleanup and framerate loops on the host when a level starts, and stops them all when it ends | built: 272dbba (Plugin.cs, LevelPatches.cs) |
| G.CTD-T76 | 2026-11-30 | chore | closed | Abstract and rebuild the cross-feature reads: Config.cs bound every feature's settings in one class, and the spawner computed the population cap itself; each feature binds its own section (Config.cs keeps only the master switch), Visibility reads its own angle, and the spawner asks the population (EnemyCleanup.Room) for room | 57fc904 |
