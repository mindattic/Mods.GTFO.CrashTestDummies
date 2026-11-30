---
layer: release
status: living
---
# GTFO.CrashTestDummies — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A GTFO mod that keeps up to 100 sleeping Strikers around you, out of sight, as targets for testing other mods.

## 2. The milestone: CrashTestDummies v20 on Thunderstore {#milestone}
- **Milestone:** MS-68, "Mods.GTFO.CrashTestDummies v20 on Thunderstore"
- **Published means:** GtfoCrashTestDummies on Thunderstore
  (https://thunderstore.io/c/gtfo/p/MindAttic/GtfoCrashTestDummies/), live at 20.0.0.
- **The natural stopping point:** spawning, recycling and the performance guard are complete and published.
  It is done once the README sends players to the listing and the owner confirms dummies spawn on the current
  game build.

## 3. Done when (acceptance checks)
1. build — `src/GTFO.CrashTestDummies/GTFO.CrashTestDummies.csproj` builds clean with `build.ps1` on main.
2. exists — the Thunderstore listing MindAttic/GtfoCrashTestDummies.
3. signoff — installed from Thunderstore, dummies spawn on drop on the current game build.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | G.CTD-T55 Thunderstore listing current | Players install from the listing | G.CTD-T54 README points at listing (990): G.CTD-T56 |

The whole product, built and unbuilt, is in [`SPEC.md`](SPEC.md); this milestone is its last.

## 5. Out of scope (not before this milestone)
None: this milestone finishes the product. Ideas rejected for good are in `docs/SPEC.md` §2.2 "Never in the
product".

## 6. Current verified state
GtfoCrashTestDummies 20.0.0 is live on Thunderstore (API, 2026-11-27); v20 bump ef0380d, README audit 023b67c.

## 7. Decision record
- 2026-11-27 — charter drafted from README/git log/tickets; Legion vote: Approve, plurality quorum reached,
  5 of 9 voters answered, consensus 1.0, no dissent.
- Triage (G.EZ-T147): 3 open → done 2 (T48, T49), duplicate 0, wont-do 1 (T53), kept 0, new tasks 1 (T56).
- 2026-11-30 — MAT-T360 consolidation: 3 open → done 0, superseded 0, wont-do 0, kept 3 (README targets reworded
  to `docs/overview.md`); spec: built 9, active 1, next milestones 0 stories (MS-68 is the finished product).
