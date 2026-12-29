# Castlebound system review checklist

**Pick one outcome per session.** A checked row means the review has a verdict. Track implementation and acceptance separately. A review can finish with zero code changes.

The initial inventory used `b3672b5` with local changes on 18 December 2026. Each review records its evidence and limits. Unchecked rows describe suggested checks. Use [the architecture map](ARCHITECTURE.md) for code locations and [the focused backlog](ChatGPT/REVIEW_BACKLOG.md) for specific tower and region findings. Follow [AGENTS.md](../AGENTS.md) before implementing changes.

## How the systems fit together

| If you want to work on… | Review together | Decisions you can leave for later |
|---|---|---|
| Reshaping the castle | A1–A3 establish space, membership and generated sites. Check A4 and C2–C3 only where their sites change. | Expansion prices, progression and a live repainting tool |
| Building and upgrading towers | Follow one plot from A3 through phase B1, spending B3 and tower C2. Check combat D2 only if firing changes. | Other tower types, currencies and level locks |
| Rewards and shopping | Follow B1–B3 through one wave boundary. Use A2 for location restrictions and C1 for the purchase. | Reworking every inventory screen |
| Controls or combat | Start at D1 or D2. Include the relevant screen, weapon, enemy or defense and the affected parts of E. | Changing pursuit or reorganizing all of UI |
| A new wave or enemy | Verify B1, the relevant spawn site in A3, combat D2–D3, rewards B2 and summary E1. | Replacing the navigation system |

A dependency is something to **check at the point of use**. A tower review can use an existing plot, a known phase and a known gold balance. Fixing every upstream system first would stall useful work.

## A. Castle space and physical structures

- [x] **A1 · Grid, painted tiles and placement surfaces.** Placement and actor tracking now share the painted floor trigger. The 1×1 outside-only trap keeps its grid snapping, blocker and occupancy checks.
- [x] **A2 · Region membership and access.** The first tracker owns membership. Enabled consumers follow authority changes and each action owns its permissions. See the A2 review below.
- [x] **A3 · Gates, tower plots and spawn lanes.** The builder reuses unchanged sites, preserving gate state, tower occupancy and lane geometry. See the A3 review below.
- [ ] **A4 · Gate damage, repair and upgrades.** Break a gate, attempt repair with an actor in the opening, then repair when clear. Compare health, solidity, overlap handling, enemy target, navigation invalidation and visuals. Check that changing a wall sprite leaves collision intact. Verify upgrade cost and phase separately from repair.

### A1 review · Where does the castle end?

**Historical baseline.** The supplied Unity MCP Play Mode report covers [MainPrototype](../Assets/_Project/Scenes/MainPrototype.unity) on `refactor/navigation-continuous-pursuit` at `b3672b5` with local changes. It records a clean scene before and after, with the Editor returned to Edit Mode. The table describes that run.

| Play Mode check | Reported observation | Interpretation |
|---|---|---|
| Current footprint | Floor and polygon agreed at all sampled integer anchors. Each contained 256. The polygon reported `RemovedShapes`. | No classification difference was observed at those anchors. This does not establish identical continuous boundaries. |
| Interior and clear exterior | The 1×1 bear-trap preview centered on the snapped anchor. Preview and commit both rejected interior ground and accepted clear outside ground. | Keep the current snapping convention for this trap. |
| Wall edge | Preview and commit both rejected the blocked anchor. | A blocker can hide a surface classification error. Check the two results separately. |
| Isolated extra floor module | After adding cell `(9, 4)`, the floor contained world point `(10, 4)` and contacted a probe actor there. The unchanged polygon excluded the point. The production wall blocks placement at that location. | The two boundaries can drift after painting. This does not demonstrate an accepted trap inside the production castle. |

**Limits.** The diagnostic called preview and commit methods directly. It did not cover touch input, production tracker entry or exit callbacks, or the automated suite. The earlier 3×3 corner sample at `(7, 8)` had four of nine points inside the polygon in a geometry model. It was not a Play Mode test of an interior building.

**Implementation and verification on the `afe93f2` base ([#315](https://github.com/f1cklepickle/Castlebound/issues/315)).** The strengthened EditMode scene test first found the old `CastleRegion` polygon. It now checks object identity against the `TilemapCollider2D` on the tracker's painted floor. Removed the redundant polygon, unused detector, automatic region searches and default-surface fallback. Unassigned or disabled geometry produces an invalid preview and rejects confirmation. An empty floor supplies no surface.

**PlayMode regression.** In `MainPrototype`, the test checks the existing interior at `(4, 4)` and a clear anchor at `(13, 4)` outside the wall. Painting a copy of the floor module at cell `(12, 4)` made the tracker contain the anchor while the old placement binding still allowed it. With the shared collider, the locked preview changes to invalid and confirmation rejects it. Removing the module restores eligibility. Placing a trap reserves the anchor until destruction. The test restores the temporary tile and exercises the controller directly. EditMode tests isolate wall and barrier blocking.

**Revisit when** tile dimensions, origins, collider shapes, snapping, placement bindings or footprint policy change. Test multi-cell containment when an actual construction feature requires it. Keep connectivity and enclosure enforcement in the future construction review.

**Starting tests** — `BearTrapPlacementPrototypeTests`, `WorldGridBaselineTests`, `CastleFloorRegionContractTests`, `CastleTilemapRuntimeContractsPlayTests`, `EnemyRegionStatePlayTests`, `MainPrototypeBarrierAssemblyIntegrationTests`, `BarrierRepairOverlapIntegrationPlayTests`.

### A2 review · Who owns membership?

**Lifecycle ([#317](https://github.com/f1cklepickle/Castlebound/issues/317), base `b413836`).** Reproduced a duplicate replacing the first tracker, a disabled adapter reattaching, stale membership and shop access after tracker destruction, and a cached target surviving a changed snapshot. The tracker now publishes authority changes. Enabled listeners resync on replacement or re-enable. An unchanged snapshot preserves the target cache.

**Painted floor.** In `MainPrototype`, the player and a melee goblin crossed two temporary adjacent modules at cells `(12, 4)` and `(15, 4)`. Before and after cleanup, each entered and exited once with no transition at the seam. Player deactivation and enemy destruction cleared membership. Reactivating the player inside restored membership. The fixture positions the production bodies directly and restores the tiles. No contact counting was needed.

**Repair.** Both regressions drive `BarrierHealth.Repair` through physical overlap. Both expelled enemies reacquire the repaired barrier. Only the previously registered enemy produces an exit. Revisit if actor collider layouts, floor geometry or repair displacement change.

### A3 review · What survives a rebuild?

**Refactor ([#319](https://github.com/f1cklepickle/Castlebound/issues/319), base `2b85284`).** The bootstrap cleared generated gates before the builder could match painted site IDs. In the disposable east-gate fixture, tier 1 at 23/30 health reset to tier 0 at 25/25. The tower remained at the anchor with no plot referencing it. Removing the clear lets the builder retain each unchanged gate. Play Mode verifies the damaged upgrade and the same occupied plot after a frame, including rejection of a second build.

**Lanes.** All twelve spawn points matched after an unchanged rebuild. Moving the fixture grid one unit left all twelve startup positions stale. Revisit moved or removed sites, tower relocation, refunds and runtime lane refresh before supporting layout changes during a run.

## B. Wave timing, rewards and ownership of items

- [ ] **B1 · Schedule, spawn and phase.** Follow one authored wave through `WaveScheduleRuntime`, `EnemyWaveSpawner`, `EnemySpawnerRunner` and `WavePhaseTracker`. Confirm composition, equipment, timing and lane against the active schedule. Check one start and one end. Compare the HUD, shop and build availability before, during and after the wave.
- [ ] **B2 · End-of-wave effects.** Start with a full backpack, a distant pickup and a triggered trap. The same wave-end event reaches `PickupMagnetField`, `BackpackVaultTransfer` and `BearTrapTrigger`. Record transfer, pickup arrival and trap reset order. Account for every item exactly once, including any left in the world. Decide where a late pickup belongs before changing event order.
- [ ] **B3 · Inventory, equipment and vault.** Trace a drop through `LootDropper` and pickup into `InventoryState`, `BackpackInventoryState` or `CastleInventoryState`. Equip, swap, transfer and reject a transfer at capacity where applicable. Reconcile quantities, active slots and displayed totals after reopening the panel. Check a failed spend leaves the balance unchanged.

**Starting tests** — `EnemySpawnerRunnerPlayTests`, `GoblinEquipmentWavePlayTests`, `PickupMagnetSweepPlayTests`, `BackpackVaultTransferPlayTests`, `InventoryPanelControllerPlayTests`. Separate passing tests for sweep and transfer still leave their ordering to verify.

## C. Purchases, construction and placeables

- [ ] **C1 · Shop and vault interaction.** Compare inside and outside access across a phase change with the panel open. Trace `CastleShopAccessPolicy` and `CastleShopPurchaseService`. Check one successful purchase, insufficient gold and a failed grant. Reconcile gold, granted items and feedback. Verify vault interaction against its own rules.
- [ ] **C2 · Tower build and upgrade.** Build once, attempt a second build on the occupied plot, then upgrade one track on one of two towers. Compare `TowerBuildController` and `TowerUpgradeController` results before and after `UpgradeMenuListView` refreshes. Check that redraws cannot change eligibility. Distinguish a capped track from wrong phase, missing target or insufficient funds. Verify level, charge or refund, displayed cost and resulting attack behavior.
- [ ] **C3 · Trap placement and occupancy.** Follow preview, cancel, valid placement, overlapping placement, trigger and removal. Check `WorldPlaceablePlacementController`, its `CastleOccupancyMap` and `PlaceableOccupancyLease` against walls, plots and gates. Record which objects actually reserve cells. Verify preview agrees with commit, removal releases cells and cancel restores control without an accidental attack.

**Starting tests** — `CastleShopPurchaseServiceTests`, `VaultWorldInteractionPlayTests`, `TowerBuildUpgradeMenuVerticalSlicePlayTests`, `UpgradeMenuListViewTowerRowsTests`, `BearTrapPlacementPrototypeTests`, `BearTrapTriggerTests`.

## D. Player actions, combat and enemies

- [ ] **D1 · Input and player actions.** Trace touch and desktop input through `PlayerController` to move, aim, dash, defend and repair. Open and close a panel while holding an action. Check focus, cancellation, facing and resumption. Verify camera follow and screen-to-world aiming on a representative phone aspect ratio.
- [ ] **D2 · Shared combat and projectiles.** Follow a player hit, enemy strike and tower shot from equipment and `AttackClock` through delivery to `Health`, feedback and stats. Check intended hits per attack, target loss during windup and projectile cleanup. Confirm animation or sound cannot apply damage a second time.
- [ ] **D3 · Enemy decisions.** Compare `EnemyTargeting` and `EnemyEngagement` with a gate intact, broken and repaired. Verify target choice, attack range, release and intentional holds separately from route quality. Record the chosen target before diagnosing travel.
- [ ] **D4 · Enemy movement — parked.** Resume only when requested. Identify the experimental revision first. Start with one actor, one stationary goal and one obstacle. Compare command, applied step, actual displacement and animation, including zero-command ticks. Keep moving targets, crowds and flow fields for later comparisons.

**Starting tests** — `PcControlModePlayTests`, `PlayerDashPlayTests`, `PlayerAttackDamagePlayTests`, `EnemyRangedAttackPlayTests`, `EnemyTargetingPlayTests`, `BarrierRepairEnemyRetargetPlayTests`.

## E. Integration and release confidence

- [ ] **E1 · Run lifecycle and summary.** Play through one wave, spend a reward, die and restart. Compare `RunStatsTracker` with observed damage, kills and rewards. Check `GameManager` restart, HUD, summary, subscriptions and carried state against the intended reset rules. Repeat once to expose duplicate listeners.
- [ ] **E2 · Tuning, presentation and builds.** For the feature under review, trace one value from [GameBalanceStation](../Assets/_Project/Balance/GameBalanceStation.asset) or its owning config through prefab overrides to the live result. Check the production prefab, UI redraw, camera and feedback. For a release candidate, compare Editor and Android behavior, check frame time on device and verify build and test jobs. Record missing evidence.

**Starting tests** — `RunStatsTests`, `DeathScreenRestartPlayTests`, `WaveCountHudPlayTests`, `GameBalanceStationTests`. Find fixtures in [EditMode](../Assets/_Project/_Tests/EditMode/) and [PlayMode](../Assets/_Project/_Tests/PlayMode/). Fixture names point to existing coverage. Some scenarios above need additional checks.

## When to check a box

Check a row when the review has evidence and a verdict. Track any implementation separately. Copy this record into the relevant issue or review notes.

- **Area and revision** — row ID, commit, local experiments, scene or prefab.
- **Player behavior to retain** — one observable example.
- **Technical verdict** — Keep, Refactor, Replace or Investigate. Name the owner and the evidence for that choice.
- **Evidence** — expected and observed results, including one failure or boundary case, affected consumers, tests run and gaps.
- **Next step** — smallest follow-up or none. For Investigate, name the missing measurement.
- **Recheck when** — name the dependency that could invalidate the result.

For example, a change to gate identity or spawn markers reopens the affected parts of A3, B1 and C2. A tower price change calls for spending, build and display checks. It leaves the floor geometry review intact. Keep shared checks reusable so the next change can rerun them without repeating the investigation.
