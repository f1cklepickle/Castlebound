# Castlebound architecture

Use this map to locate the current owner of a change and decide where new work belongs. [AGENTS.md](../AGENTS.md) governs workflow and approval. This document describes the game and its intended boundaries. It does not authorize a migration.

## How to use the map

1. Start with the feature in the ownership table. Follow the named entry point in the working tree to the code that actually changes state. Check the active scene, prefab overrides and assigned data.
2. Change an existing owner in place when the behavior belongs there. For new responsibilities use the preferred home. Create a subfolder only when it helps group real code. Leave unrelated files in place.
3. If the map and the live path disagree, verify the difference. Preserve experiments and local edits. Include any proposed change of ownership in the design snapshot.

## Project layout

Paths below are relative to [Assets/_Project](../Assets/_Project/). The ownership table uses paths relative to [Scripts/_Project.Gameplay](../Assets/_Project/Scripts/_Project.Gameplay/).

| Location | What belongs here |
|---|---|
| `Scripts/_Project.Gameplay/` | Runtime rules, state, Unity components and presentation, grouped by the feature that changes them. |
| `Scripts/_Project.Core/` | Minimal contracts shared across assemblies. The current example is `Interfaces/IDamageable.cs`. Keep feature rules with the feature. |
| `Scripts/_Project.Editor/` | Editor windows, diagnostics and authoring tools. Runtime builds must work without editor assemblies. |
| `_Tests/EditMode/` and `_Tests/PlayMode/` | Follow the existing feature suite, including `AI`, `Input` and `World/Placement` where present. Group new fixtures with the behavior under test. |
| `Scenes/` and `Prefabs/` | `Scenes/MainPrototype.unity` is the gameplay integration scene. Reusable actors, structures, pickups and UI belong in prefabs. Group new prefab families by feature, following `Prefabs/Pickups/` and `Prefabs/UI/`. |
| `Balance/`, `Barrier/`, `Tower/`, `Spawning/` | Balance tables, upgrade and build configs, schedules and loadouts. These folders contain authored data. Runtime code belongs under `Scripts/`. |
| `Items/` and `Placeables/` | Item definitions, combat profiles and loot tables under `Items/`. Placement definitions under `Placeables/Castle/` or `Placeables/Defense/`. |
| `Art/`, `Animations/`, `Audio/`, `Settings/` | Presentation assets and Unity settings. Edit `Settings/Input/PlayerControls.inputactions` for action changes and regenerate the C# wrapper. |

Project documentation lives in the repository's `Docs/`. Test history belongs in [Docs/TEST_LOG.md](TEST_LOG.md). The older root `TEST_LOG.md` is historical. Keep issue status and temporary test results out of this map.

## System ownership

**Current entry points** identify where to investigate. **Preferred homes** describe the intended layout for new work. Some subfolders do not exist yet. These are logical boundaries within the gameplay assembly.

### Actors, combat and navigation

| Responsibility | Current entry points | Preferred homes and boundaries |
|---|---|---|
| Player actions | `Player/PlayerController` coordinates input, movement, aim, repair, inventory and combat. `Player/Components/` contains many of the individual handlers. | `Player/Input/` converts device input to intent. `Player/Movement/` resolves travel and dash. Group actor-specific actions under `Player/Combat/` and `Player/Interaction/`. Keep the controller focused on coordination. |
| Enemy decisions | `AI/EnemyTargeting` selects attack and steering targets. `EnemyEngagement` owns range and release rules. `EnemyController2D` coordinates the tick. | `AI/Targeting/` selects targets. `AI/Behavior/` decides chase, hold and action eligibility. Combat and movement consume those decisions. |
| Navigation | `AI/EnemyNavigationChase` adapts a chase request. `EnemyStaticNavigation` manages routes and following. `StaticNavigationRuntime` provides shared world queries and scheduling. | `AI/Navigation/` owns route requests, traversability and progress along a route. Return a desired step or a reason to wait. Only movement execution writes the body. |
| Enemy execution and visuals | `AI/EnemyLocomotion` can move immediately or submit to `EnemySeparationCollider` for late application by `EnemySeparationCoordinator`. `EnemyFacing` and `EnemyAnimationPresenter` drive visuals. | `AI/Movement/` resolves ordinary motion, locks, impulses and clearance with one final writer per tick. `AI/Presentation/` consumes motion and combat state. Keep target selection out of both. |
| Attacks and damage | `Combat/EnemyAttack` uses timing and delivery contracts. `Health` receives damage. `Projectile/ProjectileRuntime` runs launched projectiles. | Keep shared rules in `Combat/`, timing in `Combat/Timing/`, equipment in `Combat/Equipment/`, weapons in `Combat/Weapons/`, effects in `Combat/Feedback/` and flight in `Projectile/`. Damage decisions stay independent of visual feedback. |

### Player melee timing and presentation

`PlayerController.FixedUpdate` passes held input to `Player/Components/PlayerAttackRuntime`. At swing start, `PlayerAttackLoop` captures the resolved attack rate in `Combat/Timing/AttackClock` and the runtime configures `Hitbox` with that swing's damage and weapon geometry. Holding carries unused time into the next swing. Release finishes the current swing. A successful dash clears held fire, cancels the clock and closes the trigger immediately.

Attack 01 uses six equal exposures. The loop's phase weights are 4 windup, 1 active and 1 recovery. Only the current active phase enables the trigger for the upcoming physics simulation. A step that ends in recovery cannot hit a new arrival. At the 20 ms fixed timestep, rates above 8⅓ swings per second can skip a one-frame window. Check this limit when adding faster weapons.

`PlayerAttackAnimationDriver` sends normalized clock progress to the attack state's Motion Time through recovery. The Player Animator uses Animate Physics. `Assets/_Project/Animations/Player/Player_Attack_01.anim` keys the body and `HandSocket` together. `WeaponHand` supplies the equipped sprite and handle offset. Idle restores the prefab defaults. Keep the body sprite and socket's local position and rotation identical to the clip at time zero. The first attack frame and idle share a pose, so use the attack loop to check whether a swing is running.

The Player root `SortingGroup` uses the body's Default layer and order 3 against the world. Inside the group the body stays at 3. `HandSocket/WeaponHandSprite` defaults to 2 and the clip steps it to 4 for frames 2–4, then back to 2 on frame 5.

### Castle, economy and building

| Responsibility | Current entry points | Preferred homes and boundaries |
|---|---|---|
| Region and gates | `Castle/Region/CastleRegionTracker` receives actor contacts from the trigger on `CastleFloorTilemap`. `AI/EnemyRegionState` caches membership for enemy consumers. `Castle/BarrierAssemblyBuilder` constructs gates. `Barrier/BarrierHealth` owns physical gate state and invalidates navigation when solidity changes. | `Castle/Region/` owns shared region facts, `Castle/Assembly/` owns layout, `Barrier/` owns individual gate health and upgrades. Navigation consumes geometry changes. |
| Towers | `Castle/TowerPlot` represents a site. `Tower/TowerBuildController`, `TowerUpgradeController` and `TowerTargetingController` manage tower operations. | Keep site layout with `Castle/`. Group tower construction, upgrades and targeting under `Tower/`. UI requests an action and displays its result. |
| Placement | In `MainPrototype`, `World/Placement/WorldPlaceablePlacementController` on `BearTrapPlacementPrototype` references the painted floor trigger. `WorldPlaceablePlacementRules` classifies footprint samples and checks the controller's `Castle/CastleOccupancyMap`. The controller checks blockers, creates controls and clears player actions. | `World/Placement/` owns placement eligibility and occupancy leases. Use the shared floor geometry described below. Player input owns action cancellation. `UI/Placement/` owns controls and preview presentation. |
| Equipment and storage | `Inventory/InventoryState` holds active weapon slots, potions, gold and XP. `BackpackInventoryState` and `CastleInventoryState` hold separate item counts. `BackpackVaultTransfer` coordinates transfers. | Group by `Inventory/Equipment/`, `Inventory/Backpack/`, `Inventory/Vault/` and `Inventory/Pickups/` as needed. Each store validates its own mutations. Transfers must preserve item totals. |
| Loot and shop | `Loot/LootDropper` produces drops. `Castle/CastleShopAccessPolicy` checks access. `CastleShopPurchaseService` handles purchases through inventory operations. | `Loot/` owns rolls and drop placement. `Castle/Shop/` owns offers, access and purchase rules. `UI/Shop/` renders offers and feedback. Inventory owns the resulting balances. |

### Castle footprint decision (A1)

**Shared geometry.** The painted `CastleFloorTilemap` defines the interior. Its single enabled trigger `TilemapCollider2D` supplies contacts to `CastleRegionTracker` and answers point queries. Assign that exact component to the placement controller's `castleRegionCollider` in the scene. Placement reads the collider directly and requires no tracker or detector lookup.

**Placement contract.** Preview and confirmation both use `CanPlaceSelectedAt`. `ResolveAvailableSurface` returns no surface for an invalid footprint or a missing, inactive, disabled or empty collider. Otherwise any sampled cell on the floor classifies the footprint as `CastleFloor`. The 1×1 Bear Trap requires `OutsideGround` at its snapped anchor. Walls, barriers and occupancy can independently reject that anchor. This sampling rule does not prove whole-footprint containment for future buildings.

**Confirmed responsibilities**

- **Geometry** owns the committed castle footprint and answers which locations lie inside it.
- **Construction validation** checks a proposed layout before accepting it. All flooring must connect, and walls and permitted entrances must enclose it.
- **Progression** owns the requirements a player must meet to change the layout.
- **Presentation** displays the committed layout, previews proposed changes and explains why a change was rejected.

See the [design brief](ChatGPT/CASTLEBOUND_BRIEF.md) for the combat-damage proposal and the [A1 review](SYSTEM_REVIEW_CHECKLIST.md) for evidence.

### Castle membership and access (A2)

The first registered `CastleRegionTracker` owns actor membership. A duplicate cannot publish contacts or inherit authority. `InstanceChanged` announces the active tracker, or `null` when it is destroyed. The script retains its `Castlebound.Gameplay.AI` namespace. Point containment and placement continue to use the painted floor geometry independently of actor events.

`AI/EnemyRegionState` and `UI/InventoryPanelController` subscribe while enabled and read the current snapshot when binding. Losing the tracker resets both cached enemy and player flags to outside, revokes shop access and clears the inventory menu's location context. A newly registered tracker supplies the next snapshot. Changed membership requests a target refresh. Shop, inventory, tower, combat and navigation code each own their eligibility rules.

When a gate expels an enemy, `BarrierHealth.ResolveActiveOverlaps` asks the tracker to reconcile membership. A real exit refreshes targeting through the enemy adapter. If the enemy had already committed to the broken gate but never entered, the gate requests a refresh directly. A later physics exit cannot repeat the transition.

### Gate assembly and unchanged sites (A3)

`BarrierTilemapLayoutSource` derives a site ID from the painted cell coordinates and a side from the tile name. `BarrierAssemblyBootstrap` resolves the tilemap, prefab and generated parent, then delegates through `BarrierAssemblyRunner`. `BarrierAssemblyBuilder` alone reconciles the generated children. It matches child names to site IDs, sets `GateIdProvider` and applies the side through `BarrierVisualBinder`.

An unchanged site keeps its gate instance, health, upgrade tier and two `TowerPlot` references. `TowerBuildController` creates the tower separately, so the plot must retain its occupant. `EnemySpawnerRunner.Start` snapshots the three spawn markers per gate. Rebuilding does not refresh those positions.

### Waves, run state and presentation

| Responsibility | Current entry points | Preferred homes and boundaries |
|---|---|---|
| Wave progression | `Spawning/WaveScheduleRuntime` composes waves. `EnemyWaveSpawner` schedules requests. `EnemySpawnerRunner` instantiates and initializes actors. `WavePhaseTracker` exposes phase. | `Spawning/Schedules/` owns composition, `Spawning/Execution/` owns timing and spawning, `Spawning/Loadouts/` owns equipment selection. Other systems consume the phase. |
| Run lifecycle | `Managers/GameManager` handles death, restart, loot random source and stats setup. `Stats/RunStatsTracker` records the run. | Keep lifecycle coordination with the existing entry point, statistics in `Stats/` and summary display in `UI/`. Give new feature logic a specific home. |
| Screens and camera | `UI/InventoryPanelController` and `VaultPanelController` build rows and handle screen state. `UpgradeMenuListView` also assigns gameplay dependencies during refresh. `Camera/CameraFollow` follows the player. | Group screens in `UI/Inventory/`, `UI/Upgrades/` and `UI/HUD/`. Prefer reusable prefab rows for authored layouts. Bind gameplay dependencies during initialization. A redraw should only change presentation. See [camera setup](CAMERA_SETUP.md). |

## Tuning and communication

- **Authored data.** Start at `Balance/GameBalanceStation.asset` and inspect the assigned table, the consumer and any prefab or scene override. `EnemyBalanceApplier` and `PlayerBalanceApplier` apply actor data. `TowerBuildConfig`, `TowerUpgradeConfig`, `BarrierUpgradeConfig` and `InventoryStateComponent` read their respective tables. Preserve intentional fallbacks when a table is absent.
- **Wave precedence.** `EnemySpawnScheduleAsset` resolves a supplied station's wave table first, then its own station. Check the authored wave and generation settings before changing defaults.
- **Runtime state.** Ask the owning object to change state and use its result. For example, a shop button calls the purchase operation, which asks inventory to spend gold and grant the item. The panel observes the result. It must not deduct gold independently.
- **Wiring.** Prefer serialized references for authored relationships and explicit initialization for spawned objects. Use a direct call for one known recipient and an event for independent listeners. Pair subscription and cleanup. Avoid adding global lookups or forwarding layers for convenience.
- **Physical contracts.** Check prefab shape, scale, body type, collision filters and scene settings together. Derive shared values from the owner when possible. Where Unity serialization requires copies, validate their agreement with a contract test.

## Known differences to verify

- The `Player/Components/` and `UI/` folders mix responsibilities. Follow the behavior before choosing where to extend it. A layout change should leave purchasing, spawning and input policy untouched.
- Enemy movement experiments are parked on a separate branch and in local checkpoints. If resumed, check the working diff, each prefab and the live caller. Melee and ranged actors can take different paths. A predictive helper, separation-related name or editor toggle alone does not establish active behavior. Trace command, guard, applied step, measured Rigidbody2D displacement and rendered motion separately.

## Keeping this map current

When an approved change transfers ownership, introduces a durable feature boundary, changes a shared contract or replaces a tuning source, update the affected row and any relevant example in the same change. Identify the new owner, its consumers and any remaining transition. Remove a discrepancy once resolved. Routine fixes within an existing boundary need no map edit. Keep workflow and approvals in [AGENTS.md](../AGENTS.md).
