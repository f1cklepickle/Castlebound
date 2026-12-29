# Castlebound | Review backlog

**18 December 2026 · Read-only source review** — Working tree at `b3672b5` with local changes. Paths below are relative to `Assets/_Project/Scripts/_Project.Gameplay/` unless stated otherwise. These are suggested investigations. No runtime failures have been verified in this review, and no implementation is authorized.

## 1. Tower upgrade feedback | Refactor after reproduction

**Player goal.** Know why an upgrade cannot be bought and what to do next. Keep independent levels on each tower and the existing pre-wave build and upgrade loop.

**Evidence.** `Tower/TowerUpgradeController.CanUpgrade` combines phase, configuration, track eligibility and the required target component. `UI/UpgradeMenuListView.GetTrackButtonText` maps any false result to MAX. Gold is checked later in `TryUpgrade`. A false result alone cannot prove that the level cap was reached. Determine which states the menu can actually display.

**First check.** In a focused fixture, compare an eligible track, a capped track and an uncapped track outside the allowed phase. Check the button label and interactability, then confirm which cases are reachable in MainPrototype. Check insufficient gold separately.

**Acceptance.** Only a genuinely capped track can say MAX. Denials spend no gold and change no level. Success charges once and updates only the selected tower and track. Keep rules in the tower system and display their result in UI. Defer new currencies and level locks.

## 2. Tower initialization | Investigate before expanding progression

**Evidence.** `UI/UpgradeMenuListView.CreateTowerPlotRows` and `CreateTowerUpgradeRow` assign inventory, feedback and sometimes phase dependencies. `Assets/_Project/Prefabs/Tower.prefab` has unassigned inventory, wave runner and feedback references on the upgrade component. Runtime setup and fallbacks may supply them.

**First check.** Compare a newly built tower before and after an upgrade menu refresh, with identical inventory and phase. Trace the source of each dependency. If behavior differs, propose binding dependencies at creation or initialization. Avoid adding a second owner.

**Acceptance.** Opening or refreshing a menu cannot change purchase eligibility, spend resources or reset levels. A second purchase on an occupied plot must fail without an extra charge. Verify the production build and upgrade paths with the existing tower and UI tests.

**Keep provisionally.** `TowerUpgradeState` holds per-instance levels and `TowerUpgradeConfig` resolves track tuning. `TowerBuildController.TryBuild` validates the plot and refunds gold on failed occupant assignment. Preserve these outcomes while assessing future costs.

## 3. Castle membership and access | Addressed

**Merged A1 ([#315](https://github.com/f1cklepickle/Castlebound/issues/315)).** Placement now checks footprint samples against the same painted floor trigger that supplies actor contacts. The separate polygon and detector lookups are gone.

**Local A2 ([#317](https://github.com/f1cklepickle/Castlebound/issues/317)).** Tests confirmed the first tracker retains authority and disabled listeners stay detached. Losing the tracker clears cached membership and closes an open shop. The enemy adapter and inventory panel resync on replacement or re-enable. Unchanged membership preserves the cached target.

**PlayMode verification.** In `MainPrototype`, the player and a melee goblin each entered and exited once, with no transition at the seam between painted modules. Disabling the player and destroying the goblin cleared membership. Re-enabling the player inside restored it. In both repair tests, the expelled enemy reacquired the barrier. The tracker published an exit only when the enemy had been registered inside.

**Revisit if** actor colliders, floor geometry or repair displacement change.

## Deferred

- **Movement redesign** — Resume only at the developer’s request. Preserve evidence of what was tested. Do not assume the experimental working tree is the baseline.
- **Additional tower costs and unlocks** — Revisit after a concrete player choice is defined. A future resource idea alone does not justify a new progression framework.

Reclassify each item after evidence as **Keep**, **Refactor**, **Replace** or **Investigate**. Record the check that changed the verdict. Do not promote an item to Replace solely because a file is large or in an unexpected folder.
