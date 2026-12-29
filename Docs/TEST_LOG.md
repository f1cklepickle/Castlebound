# Castlebound - Test Log

> Purpose: Track what tests exist, what changed, failures, known flakiness, and next steps.

---

## 2026-12-29 - Idle and Attack 01 final pose

### Summary
- Reproduced the outdated idle sprite expectation in one EditMode and four PlayMode tests.
- Confirmed that spawn, frame 1 and the return after release rendered identically for both weapons.
- Passed all 1,287 EditMode and 190 PlayMode tests with no failures or skips.

### New or Updated Tests
**EditMode**
- PlayerAttackAnimationSpeedContractsTests — sample the saved clip at zero in an isolated instance and compare the prefab sprite and local HandSocket pose.

**PlayMode**
- PlayerAttack01PlayTests — check idle after spawn, release and dash cancellation, the matching first pose, and constant group order throughout each swing.

### Notes
- MainPrototype captures confirmed weapon order 4 only on frames 2–4 and group order 3 beside the gate and goblin. Both weapons hit once on frame 5. A target entering recovery stayed at 30 health.

## 2026-12-29 - Player Attack 01 weapon sorting

### Summary
- Reproduced the missing Player sorting group and weapon order curve before changing the assets.
- Verified the weapon draws in front on frames 2–4 and behind on idle, frame 1 and frames 5–6.
- All 1,287 EditMode and 190 PlayMode tests passed with no skips.

### New or Updated Tests
**EditMode**
- PlayerAttackAnimationSpeedContractsTests — check group and renderer defaults, three sorting keys and stepped values.

**PlayMode**
- PlayerAttack01PlayTests — check both weapons through release and confirm a frame 3 dash restores idle order 2.

### Notes
- Checked staged overlaps with the north gate and melee goblin in MainPrototype. The saved HandSocket curves are unchanged.

## 2026-12-29 - feat/player-attack-01

### Summary
- Reproduced a Rusty Dagger hit on a new contact during recovery. The target fell from 30 to 26 health.
- Synchronized the six Attack 01 poses and HandSocket with the swing clock. Only frame 5 enables the trigger.
- Verified all 1,285 EditMode and 189 PlayMode tests passed with no skips.

### New or Updated Tests
**EditMode**
- PlayerAttackWindowTests — assert frame 5 boundaries at Iron Club and Rusty Dagger rates.
- PlayerAttackAnimationSpeedContractsTests — verify sprite imports, static prefab pose, Motion Time and six matching clip keys.
- AnimatorAttackTransitionContractTests — load the relocated controller and check the exit condition.
- PlayerAttackAnimatorLoopContractsTests — check the moved controller and replacement clip for independent timing or hit events.

**PlayMode**
- PlayerAttack01PlayTests — verify MainPrototype sprite order, grip and tip contact, damage once per swing, recovery entry at 30 health, release, held swap and dash cancellation.

### Notes
- [#321](https://github.com/f1cklepickle/Castlebound/issues/321) uses 20 ms physics steps. The two strike windows last 117.0 ms and 61.7 ms. Faster rates above 8⅓ swings per second can skip frame 5.

## 2026-12-29 - fix/castle-unchanged-site-rebuild

### Summary
- Reproduced gate replacement in EditMode and a tier 1 upgrade resetting to tier 0 in PlayMode on `2b85284`.
- Removed the bootstrap clear so the builder can reuse gates at unchanged painted sites.
- Verified all 1,282 EditMode and 185 PlayMode tests passed with no skips.

### New or Updated Tests
**EditMode**
- MainPrototypeBarrierAssemblyIntegrationTests — compare painted site IDs, gate instances and spawn lane values across bootstrap rebuilds.

**PlayMode**
- CastleTilemapRuntimeContractsPlayTests — upgrade and damage a gate, build a tower, then verify health, tier, plot and tower after a rebuild and reject a duplicate build.

### Notes
- [#319](https://github.com/f1cklepickle/Castlebound/issues/319) covers unchanged sites only. Moved sites, relocation, refunds and runtime lane refresh remain open.

## 2026-12-28 - refactor/castle-region-membership

### Summary
- Reproduced duplicate contact events in EditMode and six PlayMode failures involving authority, listener lifecycle, cached targets, shop access and repair.
- Kept the first tracker authoritative, paired subscriptions with enabled lifetimes and separated repair retargeting from membership exits.
- Verified the player and melee goblin crossed adjacent painted modules without extra transitions before and after the change.

### New or Updated Tests
**EditMode**
- CastleRegionTrackerTests — consolidate state and event assertions for both actors, repeated callbacks and late exits after repair.
- EnemyRegionStateTests — check membership updates and missing-tracker defaults without destroying scene trackers or resetting private static fields.
- InventoryPanelControllerTests — bind the registered tracker once per fixture.

**PlayMode**
- EnemyRegionStatePlayTests — check rejected duplicates, disabled listeners, tracker loss and replacement, target refresh and cache retention.
- InventoryPanelControllerPlayTests — verify shop and deposit access after tracker loss, replacement and panel re-enable.
- BarrierRepairEnemyRetargetPlayTests — drive both expulsions through gate repair and verify displacement, retargeting and exit counts.
- CastleTilemapRuntimeContractsPlayTests — cross a painted seam, leave and re-enter, disable and reactivate the player and destroy the enemy.

### Notes
- Unity 2022.3.62f2 via native MCP on base `b413836` for [#317](https://github.com/f1cklepickle/Castlebound/issues/317). EditMode 1,283/1,283 and PlayMode 184/184 passed with zero skips. No checks blocked.
- The floor test positions production bodies directly. Device input and autonomous pursuit were outside scope.

## 2026-12-28 - refactor/placement-painted-floor-boundary

### Summary
- Reproduced the polygon binding, a valid preview with no floor assigned and an allowed trap on newly painted floor before the fix.
- Bound placement to the tracker's painted floor trigger and retired the separate polygon, detector, region searches and default surface.
- Verified the outside-only trap, snapping, blockers, occupancy and release on the updated branch.

### New or Updated Tests
**EditMode**
- BearTrapPlacementPrototypeTests — require exact scene collider identity, reject missing or disabled geometry in preview and confirmation, check empty geometry and consolidate occupancy and replacement coverage.
- CastleFloorRegionContractTests — consolidate the floor and tracker checks into one scene-scoped trigger contract.

**PlayMode**
- CastleTilemapRuntimeContractsPlayTests — paint and remove a floor module away from blockers, then verify the locked preview, confirmation, occupancy and release after trap destruction.

### Notes
- Unity 2022.3.62f2 via native MCP on base `afe93f2`. Full EditMode 1,284/1,284 and PlayMode 178/178 passed with zero skips. Controller-driven checks did not exercise device touch input.

## 2026-12-07 - refactor/ai-movement-decision-slice3

### Summary
- Record accepted ordinary submissions and final coordinated ordinary commands at their respective fixed times.
- Preserve the last navigation guard query and result across coordinated application.
- Report missing samples explicitly and check the recovery speed bound against the final ordinary command.

### New or Updated Tests
**EditMode**
- EnemySeparationWorldGuardTests — verify separate submission and application samples, exclusion of external displacement, and absence of a guard sample.

**PlayMode**
- EnemyStaticNavigationPlayTests — verify repeated guard queries, a different final command, and a rooted tick with no new query or submission.

### Notes
- User confirmed all EditMode and PlayMode tests passed and MainPrototype behavior appeared unchanged.

## 2026-12-07 - codex/ai-consolidation-slice2-main (headless camera smoke test)

### Summary
- PR #308 PlayMode CI run 47737254334 passed 175 of 176 tests; the camera smoke test alone expected adaptive projection with a Null graphics device.
- Pixel Perfect Camera 5.1.0 calculates projection in LateUpdate but applies it in OnPreCull; headless execution retains the authored orthographic size.
- Assert the authored 8.4375 size for GraphicsDeviceType.Null and preserve adaptive projection assertions for graphics-enabled execution, with all scene, camera, configuration and player checks retained.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- ScaleBaselineSmokePlayTests — validate the authored headless projection and the existing resolution-aware rendered projection using the actual graphics device type.

### Notes
- Validation pending after this correction; Codex has not run local Unity tests. Full GitHub EditMode and PlayMode reruns are required before merging PR #308.

## 2026-12-01 - codex/ai-consolidation-slice1-main (adaptive camera smoke test)

### Summary
- Replace the fixed runtime orthographic-size expectation with the installed UnityEngine.U2D Pixel Perfect Camera 5.1.0 projection rule for the active Screen dimensions.
- Assert the existing 32 PPU, 960x540, upscale-render-texture and uncropped/unstretched configuration; account for integer zoom and even intermediate texture height above 1x.
- Preserve scene-load, camera and player checks; authored camera/scene settings and pending AI fixture corrections are unchanged.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- ScaleBaselineSmokePlayTests — validate adaptive pixel-perfect projection instead of requiring reference-size framing at every Game view resolution.

### Notes
- User confirmed all Unity EditMode and PlayMode tests pass after the focused corrections (reported 2026-12-04); Codex did not run Unity tests. Static expected sizes: 960x540 and 1920x1080 = 8.4375; 985x718 = 11.21875.

## 2026-12-01 - codex/ai-consolidation-slice1-main (navigation test isolation)

### Summary
- Pair the unavailable-runtime test's manual Awake with managed OnDestroy cleanup on its own runtime before GameObject destruction, preserving the singleton's strict managed-null contract.
- Retain all fallback-vector, guard, recovery and null assertions; do not clear unrelated singleton instances or change production navigation.
- Add an uninitialized-then-missing runtime sequence to detect stale singleton wrappers across test cases.

### New or Updated Tests
**EditMode**
- StaticNavigationRuntimeTests — test-owned singleton cleanup and sequential unavailable-runtime isolation.

**PlayMode**
- N/A

### Notes
- User confirmed all Unity EditMode and PlayMode tests pass after the focused corrections (reported 2026-12-04); Codex did not run Unity tests.

## 2026-12-01 - codex/ai-consolidation-slice1-main (EditMode approach reference)

### Summary
- Fix the legacy-bypass fixture failure caused by an uninitialized controller approachSpread reference returning zero approach range in EditMode.
- Assign the existing spread component through the established test-only reflection pattern and require a matching, positive approach radius before exercising movement.
- Preserve existing scenarios, geometry, movement values, assertions and production code; retain the earlier owned-registry correction.

### New or Updated Tests
**EditMode**
- EnemyMovementDecisionTests — initialize the runtime-cached approach reference and check fixture preconditions for legacy bypass.

**PlayMode**
- N/A

### Notes
- User confirmed all Unity EditMode and PlayMode tests pass after the focused corrections (reported 2026-12-04); Codex did not run Unity tests.

## 2026-12-01 - codex/ai-consolidation-slice1-main (EditMode fixture correction)

### Summary
- Fix manual lifecycle SendMessage calls that produced native ShouldRunBehaviour assertions during EditMode setup and teardown.
- Register fixture-owned controllers explicitly and remove only those entries; guarantee object cleanup after partial setup without invoking runtime lifecycle callbacks.
- Preserve the five CHASE, HOLD, explicit-chase, predictive-chase and legacy-bypass scenarios, inputs and assertions; production movement is unchanged.

### New or Updated Tests
**EditMode**
- EnemyMovementDecisionTests — correct fixture registration/cleanup for all five previously reported setup failures.

**PlayMode**
- N/A

### Notes
- User confirmed all Unity EditMode and PlayMode tests pass after the focused corrections (reported 2026-12-04); Codex did not run Unity tests.

## 2026-11-30 - ai-movement-decision-ownership (Slice 2)

### Summary
- Centralize predictive fallback eligibility and application policy in EnemyMovementDecision, preserving all three logical eligibility evaluation points and existing reset/vector ordering.
- Retain the existing locomotion-owned predictive solver and add internal velocity computation; public locomotion eligibility/application APIs delegate to the decision owner.
- Implement from clean e9deb5c in an isolated detached worktree; exclude all uncommitted #305 research and leave navigation, bypass algorithms, state storage, execution and assets unchanged.

### New or Updated Tests
**EditMode**
- EnemyMovementDecisionTests — direct/compatibility eligible velocity and tangent, lost eligibility preserving vectors, eligible-only legacy approach/turn reset, explicit chase after base HOLD and target-facing output.

**PlayMode**
- EnemyPredictiveChasePlayTests — direct/compatibility fallback matches the existing solver against a same-group threat and clears tangent; existing assertions retained.

### Notes
- Unity tests and manual validation not run by agent; user must validate behavioral equivalence. No red/green execution or passing-test claim.
- No commit, staging or PR. Only the two approved production files, two existing test files and this entry changed.

## 2026-11-28 - refactor/ai-movement-decision-ownership

### Summary
- Extract the existing controller movement-composition sequence into stateless EnemyMovementDecision.Compute with the original order, conditions, resets and outputs.
- Retain targeting, status handling, facing, execution/submission, animation and lifecycle handling in EnemyController2D; existing components retain all state and tuning.
- Preserve the exact research baseline in a separate archive/worktree; no navigation, avoidance, separation, recovery, timing, prefab or scene changes in this slice.

### New or Updated Tests
**EditMode**
- EnemyMovementDecisionTests — normal CHASE, settled HOLD, explicit chase override, predictive chase, legacy bypass/facing output, unchanged target and no movement application.

**PlayMode**
- EnemyMovementDecisionPlayTests — clear-space navigation, missing/uninitialized navigation fallback, one coordinated application, forward displacement and target-facing handoff.

### Notes
- Unity tests and manual acceptance not run by agent; execution and behavioral equivalence remain pending user validation. No red/green pass claimed.
- Existing assertions and research diagnostics remain unchanged. No commit or PR; known movement defects are part of the comparison baseline.

## 2026-10-01 - fix-first-contact-separation P1 overlap chains

### Summary
- Fixed the P1 blocker where later pair recovery replaced earlier corrections and final component constraining repeatedly stopped an overlapping chain.
- Recovery now builds one component plan in stable ID order over discovered local pairs; guarded candidates must preserve every active overlap constraint and previously achieved clearance.
- Recovery remains bounded by each body's existing budget, locks and world guard, with no persistent separation debt, direct position writes or crowd-flow changes.

### New or Updated Tests
**EditMode**
- EnemyOverlapChainRecoveryTests — exact stacks, overlap chains, reversed pair/body ordering, locked middle, legal wall sides and blocked-then-released recovery; monotonic separation and per-body budgets.

**PlayMode**
- EnemyOverlapChainRecoveryPlayTests — three real-prefab actors recovering from coincidence in open space, beside a wall and with a rooted middle actor; world clearance and bounded owned steps.

### Notes
- Existing #306 tests are unchanged. Local Unity/tests were not run by the agent; EditMode and PlayMode CI are required before merge.

## 2026-09-29 - codex/fix-first-contact-separation (issue #306, validation corrections)

### Summary
- Address user-reported wall-adjacent recovery penetration by additionally bounding inward movement against the current signed collider gap, including contact-offset clearance; retain the cast bound.
- Restrict coordinator animation reporting to submitted movement, actual recovery movement, and one settling update after owned movement. Idle registered sensors no longer continually overwrite independently driven presentation.
- Preserve the failed wall and animation assertions; add initial wall-clearance preconditions to distinguish fixture penetration from recovery-induced penetration.

### New or Updated Tests
**EditMode**
- EnemySeparationWorldGuardTests — inward recovery cannot consume the signed contact gap; outward escape remains available, at origin and large coordinates.

**PlayMode**
- EnemyFirstContactSeparationPlayTests.WallAdjacentCoincidence_UsesLegalSide_WithoutWorldPenetration — initial signed-clearance preconditions; existing movement/world/final separation assertions unchanged.
- EnemyGoblinAnimationPlayTests.SustainedMovementRequests_AllowWalkAnimationToAdvance — unchanged regression supplied by user; idle separation sensors must not reset Walk playback.

### Notes
- Unity, compilation, EditMode and PlayMode not run by agent. Source/diff checks only; rerun both reported failures and the separation regression suites.
- World guard now reads signed Distance and ClosestPoint for each cast hit (at most 16), within the existing guard-evaluation cap. No new discovery queries or movement-budget exceptions.
- No #305 changes or assertion relaxations; both corrections remain within the approved #306 scope.

## 2026-09-29 - codex/fix-first-contact-separation (issue #306, coordinated movement and recovery)

### Summary
- Wire registered separation sensors to a fixed-step coordinator after controller intent submission and before physics; freeze poses, discover local pairs, constrain closing motion, guard world movement, revalidate swept pairs, and apply one MovePosition per body.
- Remove trigger-owned Rigidbody2D position correction and order-dependent scheduled-neighbor clamping. Exceptional initial/teleport/forced overlap recovery uses the same authored allowance and world guards; residual overlap waits for subsequent ticks.
- Preserve hard radii, prefab/layer contracts, predictive groups, navigation and target policies. Controller changes only defer movement presentation until the actual resolved step.

### New or Updated Tests
**EditMode**
- EnemySeparationDiscoveryTests — add 50-actor sparse locality and duplicate-cell coverage.
- EnemySeparationSolverTests — preserve shared tangential motion while removing convergence; retain swept crossing, asymmetry, ordering, simultaneous neighbors, guard cancellation, speed/lock/recovery and saturation contracts.

**PlayMode**
- EnemyFirstContactSeparationPlayTests — production mixed first contact, one owned application, speed limits, bounded multi-tick recovery, wall-adjacent coincidence, HOLD/root/stagger, once-consumed knockback without impulse transfer, and explicit teleport recovery.
- EnemySeparationPlayTests — route the two ordinary direct-MovePosition fixtures through production locomotion; assertions unchanged. Existing coincidence, locks, knockback, hitbox/projectile/trap and world-contact coverage retained.
- EnemyMeleeHoldPlayTests — observe the actual coordinated #277 output instead of calling the removed standalone clamp; assertions unchanged.

### Notes
- Unity, compilation, EditMode and PlayMode were NOT run by agent. Source/diff review only; all execution and performance validation remain with user.
- Runtime owner auto-registers sensors with no scene/prefab changes; controller-disabled actors still support exceptional recovery. Root/stagger remain fixed. Settled HOLD receives no autonomous recovery allowance, while explicit HOLD-policy requests retain their own bounded movement.
- ExecuteMovement returns submitted intent for coordinated actors. Controllers defer animation movement reporting; the final application reports the resolved result. Sensor-less actors retain immediate movement.
- No post-contact position writer remains in separation. Legacy DebugFallbackCorrectionCount stays zero for compatibility; sensor debug fields expose requested/applied ordinary displacement, application count and discovery saturation. Navigation applied-displacement diagnostics are updated after coordination.
- Knockback is consumed once per pending application and retains its separate displacement/decay. Its envelope participates in discovery but external displacement is neither speed-clamped nor transferred. Swept guarantees apply to ordinary movement; forced knockback can create exceptional overlap, resolved on later legal steps.
- Capacity: 256 bodies, 4096 hash buckets, 16384 bucket entries, 8192 pairs, at most 64 cells per body. Overflow stops ordinary movement for all registered actors, including actors beyond capacity. No discovery physics queries or steady-state buffer allocations; local pairs are sorted by stable IDs.
- Up to four preventive/recovery passes; unresolved components share the earliest safe time fraction after guards. All-body scans are linear snapshots/applications, not global all-pairs discovery. Dense local populations can still reach the explicit pair limit.
- Primary-body sweeps add bounded world-safety queries; repeated identical guard requests are cached, with at most 256 guard evaluations per fixed step and 16 cast hits per evaluation. Saturated casts/refused guard evaluations return zero. Existing navigation query budget remains authoritative for its own queries. Editor coordinator diagnostics expose pair count, saturated steps and guard-budget refusals.
- Guard cancellation is revalidated against actual surviving steps; final common scaling uses prefixes of guarded sweeps. Existing navigation contact recovery retains its specialized guard. Enclosed/locked or mutually conflicting recovery may wait rather than deepen overlap or violate the world.
- User validation: run EnemySeparationDiscoveryTests, EnemySeparationSolverTests, EnemyFirstContactSeparationPlayTests, existing #277 suites, EnemyMeleeHoldPlayTests, EnemyApproachSpreadPlayTests and #301/#304 navigation/recovery suites. Profile 50+ enemies for allocations, query pressure, saturation, and unexpected stalls.
- #305 stays paused on its preserved branch. After this repair is validated and merged, integrate updated main there and rerun all seven bottleneck reproductions with unchanged assertions; no PR or push performed in this task.

## 2026-09-29 - codex/fix-first-contact-separation (issue #306, bounded solver)

### Summary
- Add pure swept relative-motion resolution with stable local components and a conservative common time fraction; no body position writes or speed allocation beyond each body's allowance.
- Revalidate pairs after world-guard cancellation, keeping shared translation while stopping before first contact.
- Bound exceptional recovery to authored allowance; exact coincidence uses a stable axis, locked sides cannot move, and blocked-side recovery can transfer remaining legal recovery to the available side.

### New or Updated Tests
**EditMode**
- EnemySeparationSolverTests — head-on/crossing, asymmetric speed, reversed ordering, simultaneous neighbors, guard cancellation, shared translation, multi-tick overlap/coincidence recovery, wall/lock limits, saturation, and external-displacement ownership.

**PlayMode**
- N/A

### Notes
- Tests authored before implementation, not run. Unity/EditMode/PlayMode execution remains with user.
- Solver is not yet wired into live movement. Forced external displacement remains separate and can create exceptional overlap; no impulse is allocated to neighbors.

## 2026-09-29 - codex/fix-first-contact-separation (issue #306, discovery)

### Summary
- Preserve #305 fixture/log corrections separately in 115ddf7; create independent #306 repair branch from verified main a197ebb.
- Add fixed-capacity spatial buckets over frozen body movement envelopes, including external movement; output stable unique local pairs without trigger timing, group filtering, or physics discovery queries.
- Capacity saturation is explicit; runtime integration must stop ordinary movement on an incomplete discovery result.

### New or Updated Tests
**EditMode**
- EnemySeparationDiscoveryTests — untouched asymmetric pairs, crossing envelopes, reversed submission, deterministic ID ordering, external trajectories, distant exclusion, and saturation/reset.

**PlayMode**
- N/A

### Notes
- Tests authored before implementation; Unity/EditMode/PlayMode not run by agent at user request. Red/green execution remains with user.
- No movement behavior is connected to discovery in this checkpoint; hard radii and prefabs are unchanged.

## 2026-09-27 - navigation-fallback-editmode-fixture

### Summary
- User reported both unavailable-runtime EditMode cases failed with Unity's ShouldRunBehaviour assertion from SendMessage.
- Replace SendMessage setup with direct reflection invocation of the intended component's Awake method, following existing EditMode fixture conventions.
- Gameplay fallback behavior and regression assertions are unchanged; no assertion suppression was added.

### New or Updated Tests
**EditMode**
- StaticNavigationRuntimeTests.UnavailableRuntime_DeclinesChaseWithoutChangingFallbackMovement — correct setup for both missing and uninitialized runtime cases.

**PlayMode**
- N/A

### Notes
- Local Unity/tests not run. Fresh EditMode and PlayMode CI are required before merge; prior fixture failures are not claimed resolved by execution.

## 2026-09-27 - static-navigation-unavailable-fallback

### Summary
- Addressed the valid PR #304 review finding: a melee navigation adapter consumed CHASE with zero movement when its optional runtime was unavailable.
- Unavailable runtime/service or unusable body prerequisites now suspend/dispose adapter navigation, release the movement guard, and preserve movement vectors for existing chase fallback.
- Existing combat-lock ownership, active navigation safety, attacks/HOLD, and downstream #277 remain unchanged.

### New or Updated Tests
**EditMode**
- StaticNavigationRuntimeTests.UnavailableRuntime_DeclinesChaseWithoutChangingFallbackMovement — missing and uninitialized runtime preserve movement vectors and decline ownership without a movement guard.

**PlayMode**
- EnemyStaticNavigationPlayTests.MissingRuntime_UsesExistingChaseMovement and UninitializedRuntime_UsesExistingChaseMovement — controller chase progresses with the adapter present and unavailable navigation, within authored speed.

### Notes
- Static inspection only; local Unity, EditMode, and PlayMode tests were not run. EditMode and PlayMode CI must pass before merge.
- No scene/prefab changes, ranged navigation, crowd polish, or APK/PC builds requested. Refs #302.

## 2026-09-24 - melee-static-navigation-validated-local-checkpoint

### Summary
- User confirmed all current EditMode and PlayMode tests pass; melee static navigation around walls and the Vault and predictive avoidance integration work in MainPrototype.
- User confirmed penetration recovery works and enemies no longer remain trapped in the validated scenarios; preserve authored-speed movement, existing attacks/HOLD, and downstream #277.
- Prepared melee runtime navigation/recovery as a local-only commit dependent on foundation PR A; PR B publication waits until PR A merges.

### New or Updated Tests
**EditMode**
- EnemyNavigationGoalTests, EnemyStaticNavigationTests, StaticNavigationRecoveryTests, StaticNavigationRuntimeTests — passed, user-confirmed, with StaticNavigationTestWorld fixture support and the current foundation/regression suite.

**PlayMode**
- EnemyStaticNavigationPlayTests and the current regression suite — passed, user-confirmed, including Vault detours, direct recovery, barrier approach/invalidation, penetration recovery, speed limits, and movement safety.

### Notes
- Supersedes earlier pending-validation notes for the current combined implementation. No Unity or test execution was performed during this Git split.
- Ranged static navigation remains deferred. Route polish, preferred wall clearance, higher turn responsiveness, and smoother cornering remain deferred; current routes can look clumsy or brush walls.
- Tower placement/removal invalidation and mobile/crowd profiling remain deferred; no performance approval is claimed.
- Recovery remains local and bounded: supported initial box/circle/capsule penetrations can escape; unsupported shapes or no safe local candidate wait conservatively.
- Refs #302. Runtime branch remains unpushed; no PR B has been created.

## 2026-09-24 - static-navigation-foundation-publication

### Summary
- Prepared the reusable WorldGrid-aligned 0.25-unit lattice, collider/body-clearance sampling, deterministic incremental A*, shared lazy cache, scheduler budgets, local invalidation, and start/contact connector for foundation PR A.
- Included the swept-capsule corner-clearance correction, reusable sight query, optional connector query accounting, and scheduler sampling allowance without enemy runtime integration.
- Foundation checkpoint contains no prefab, scene, enemy movement, barrier integration, or recovery-policy changes.

### New or Updated Tests
**EditMode**
- StaticNavigationWorld2DTests — captured corner paths reject blocked interior clearance despite clear endpoints; retain clear alternatives and one-query edge accounting.
- StaticNavigationGridTests, StaticNavigationInvalidationTests, StaticNavigationPathfinderTests, StaticNavigationSchedulerTests, StaticNavigationSearchTests, StaticNavigationStartConnectorTests, StaticNavigationWorldCacheTests — retained focused foundation validation.

**PlayMode**
- N/A

### Notes
- User confirmed all current tests pass in the combined navigation workspace, including foundation tests. This records supplied validation; Unity and tests were not rerun during the split.
- Standard EditMode and PlayMode CI will validate the isolated foundation PR. No APK or PC build is requested.
- Refs #302; enemy runtime behavior is reserved for the subsequent melee integration PR.

## 2026-09-21 - static-navigation-local-penetration-recovery

### Summary
- Added bounded local recovery for a primary circular body penetrating static boxes, circles, or capsules, without moving actors directly or changing navigation walkability.
- Recovery checks the whole escape sweep, rejects inward/deeper overlap and other actors/obstacles, moves at authored speed through the existing #277 pipeline, and validates the resulting displacement again.
- Discards route/request state on recovery entry and exit; normal navigation resumes only after normal clearance. No escape, unsupported initial shapes, or exhausted budgets wait safely.

### New or Updated Tests
**EditMode**
- StaticNavigationRecoveryTests — shallow contact, penetration, embedded center, offset bodies, deterministic nearest sampled candidates, tangential alternatives, corners, separate walls, opposite-face rejection, actors, bounded retries, saturation/budgets, unsupported shapes, knockback pause, speed, and final-step revalidation.
- EnemyStaticNavigationTests.RecoveryReset_DiscardsRouteAndRequestsFreshNavigation — recovery invalidates the prior route and permits a fresh request.

**PlayMode**
- EnemyStaticNavigationPlayTests.PenetrationRecovery_VaultExitResetsRouteAndResumesAuthoredSpeed — production-radius body at a Vault-like box, route reset, non-deepening escape, movement limits, and resumed pursuit to engagement.

### Notes
- User confirmed the preceding navigation slice passes EditMode/PlayMode tests and MainPrototype is functionally correct overall, apart from occasional trapping. Those results predate this recovery change.
- Unity, EditMode tests, and PlayMode tests were not run by the agent. Standalone C# compilation passed for gameplay and both test assemblies; recovery validation is pending user execution.
- Contact tolerance is 0.001 units; full-sweep comparison allows 0.0001 numerical slack. Candidates use sixteen 0.0625-unit rings, sixteen directions, a 1-unit radius, four candidates per physics step, and a 0.5-second retry delay under the existing shared 256 live-query budget.
- Initial penetrations in polygon/composite/tilemap/edge colliders fail closed; those shapes still block escape paths. Escapes exceeding 1 unit wait. Recovery respects existing CHASE/root/stagger/HOLD gates and pauses its own motion during knockback.
- Verified predictive avoidance/chase, #277 separation, EnemyLocomotion, and EnemyController2D are byte-for-byte unchanged by this recovery slice. No prefab/scene edits, commit, push, or publication were performed in this slice.

## 2026-09-20 - static-navigation-corner-sweep-consistency

### Summary
- User diagnostics isolate both remaining PlayMode stalls to the final displacement guard: preferred and avoidance velocities agree, but a short step is Blocked despite a Clear longer steering segment; there are no physical contacts or exhausted budgets.
- Replaced ordinary segment circle casts with swept-capsule overlap queries so full-segment clearance uses overlap semantics consistent with point clearance near wall corners.
- Preserved body radius, margin, actor/trigger filtering, reusable buffers, one query per nonzero edge, and Unknown on saturation; final movement rejection remains in place.

### New or Updated Tests
**EditMode**
- StaticNavigationWorld2DTests — two captured corner paths with clear endpoints and blocked interior steps must reject the whole segment in both directions; verifies one-query cost and a clear offset alternative.

**PlayMode**
- N/A

### Notes
- Standalone C# compilation passed for gameplay, EditMode, and PlayMode assemblies. Unity and tests were not run by the agent.
- Rerun all StaticNavigation foundation EditMode fixtures and the two remaining VaultDetour/BarrierApproach PlayMode tests. This shared-sampler correction is not yet validated in Unity; no passing gameplay result is claimed.

## 2026-09-20 - static-navigation-movement-stall-diagnostics

### Summary
- User rerun leaves two PlayMode failures: barrier approach and Vault detour do not reach engagement range; the recovery and reacquisition failures no longer reproduce in that run.
- Both failures report clear current positions and steering segments with query budgets available; barrier approach is Direct and Vault detour is Following.
- Added editor-only movement-stage records and failure-only physics-contact details to identify where progress stops. The root cause remains unresolved; movement decisions are unchanged.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- EnemyStaticNavigationPlayTests — failure output now includes preferred/avoidance velocity, requested/allowed displacement, guard result/time, fresh step clearance, body velocity, and contacts.

### Notes
- Standalone C# compilation passed for gameplay and both test assemblies. Unity and tests were not run by the agent.
- Rerun the two remaining failures and inspect the movement-stage output before changing safety or steering behavior. No passing PlayMode suite or MainPrototype validation is claimed.

## 2026-09-20 - static-navigation-runtime-playmode-follow-up

### Summary
- User confirmed all EditMode tests pass and reported four PlayMode failures in detour, barrier approach, reopened-line recovery, and attack reacquisition.
- Replaced rendered-frame waits in recovery/reacquisition with bounded game-time waits that yield physics steps; recovery allows the wider-region retry after its backoff.
- Added failure-only navigation diagnostics without relaxing arrival, clearance, speed, or scheduler assertions; the two arrival failures remain unresolved pending diagnostic results.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- EnemyStaticNavigationPlayTests — physics-step waits and failure details for position, route/request state, clearance, engagement gap, query counts, revision, and expansions.

### Notes
- Standalone C# compilation passed for gameplay, EditMode, and PlayMode assemblies after this update. Unity and tests were not run by the agent.
- Rerun the four reported PlayMode failures; no passing PlayMode or MainPrototype validation is claimed. Runtime code is unchanged by this follow-up.

## 2026-09-20 - static-navigation-runtime-stall-fixture

### Summary
- Corrected the route-following fixture to preserve clear zero-length goal connections while blocking direct pursuit.
- Strengthened stationary-following coverage for the grace period before and after knockback and eventual replanning.
- Runtime behavior is unchanged by this correction.

### New or Updated Tests
**EditMode**
- EnemyStaticNavigationTests — corrected shared segment setup for waypoint skipping and stationary replanning; added grace-period and goal-connection assertions.

**PlayMode**
- N/A

### Notes
- User reported StationaryFollowing_ReplansAfterGraceButNotWhileKnockbackActive failed with one submission instead of two; the fixture blocked the goal connector on resubmission.
- Unity and EditMode/PlayMode tests were not run for this correction; rerun of the corrected fixture is pending.

## 2026-09-19 - codex/feat-static-navigation-runtime

### Summary
- Added per-enemy Player/Barrier CHASE routing with a shared scene service, progressive planning bounds, safe waiting, route reuse, direct recovery, and lifecycle resets.
- Composed navigation preferred velocity with existing predictive groups and a static-feasibility callback; final locomotion is checked after #277, with knockback still separately owned.
- Wired Goblin melee, Lurker, MainPrototype WorldGrid, and local barrier invalidation; no route hints, ranged rollout, or targeting/attack-threshold changes.

### New or Updated Tests
**EditMode**
- EnemyStaticNavigationTests — direct/blocked/Unknown paths, approach fallback, pending deduplication, stale results, waypoint skipping, cooldown/progressive retries, target changes, suspension, knockback accounting, stalls, and deviation.
- EnemyNavigationGoalTests — deterministic Player/Barrier approach bands, authored side preference, broken-barrier passage, and separating-wall rejection.
- StaticNavigationRuntimeTests — bounded planning growth, static avoidance guard, shared live-query cap, separation projection safety, and melee prefab/group contracts.
- StaticNavigationTestWorld — deterministic injected fixture support for route lifecycle tests.

**PlayMode**
- EnemyStaticNavigationPlayTests — Vault detour, direct recovery, exterior barrier approach/shared service, break/repair invalidation, predictive groups across targets, root/stagger/HOLD/knockback, attack CHASE, and final movement guard.

### Notes
- Unity and EditMode/PlayMode tests were not run. Standalone C# compiler checks passed for gameplay and both test assemblies; this is not Unity import or runtime validation.
- MainPrototype manual validation is pending. Run the new fixtures plus all StaticNavigation foundation fixtures, EnemyPredictiveAvoidanceTests, EnemyPredictiveChasePlayTests, EnemyMeleeHoldPlayTests, EnemySeparationPlayTests, and existing engagement/stagger/knockback/barrier regressions before approval.
- Planning uses 1-unit then 3-unit padded endpoint envelopes, then the largest grown envelope within 96 cells per axis and 4096 cells; oversized endpoints remain a bounded-region failure.
- Lattice sampling stays at 128 queries total per rendered frame (including pre-request sampling); A* remains 256 expansions per tick and 4096 per request. Live safety queries have a separate shared 256-call frame cap and fail closed when exhausted.
- Tower placement/removal has no clean existing notification hook and remains a follow-up; static tower edits are not yet supported by cache invalidation. Barrier collider changes are observed locally.
- Dense crowds may wait on the live-query cap; profile fairness/latency, goal geometry enumeration, and the existing neighbor scan before route-hint optimization. No performance or passing gameplay result is claimed.

## 2026-09-19 - static-navigation-foundation-checkpoint

### Summary
- User confirmed all current static-navigation foundation EditMode tests pass, including the final contact-connector corrections.
- Checkpoint preserves WorldGrid-aligned 0.25-unit navigation, collider clearance, deterministic incremental A*, shared lazy cache, budgeted scheduler, local invalidation, and wall-contact start connector.
- No enemy runtime navigation integration has started; the foundation is ready for runtime integration in a later PR/slice.

### New or Updated Tests
**EditMode**
- StaticNavigationGridTests — WorldGrid alignment, resolution, occupancy independence, bounds, and diagonal corner protection; user-confirmed passing.
- StaticNavigationPathfinderTests — deterministic routes, clearance, endpoint/result semantics, and expansion budgets; user-confirmed passing.
- StaticNavigationWorld2DTests — body-radius-plus-margin clearance, collider filtering, reusable query buffers, and saturation; user-confirmed passing.
- StaticNavigationWorldCacheTests — shared lazy cell/edge reuse, Unknown handling, and sampling limits; user-confirmed passing.
- StaticNavigationSearchTests — resumable search equivalence and per-step/total expansion caps; user-confirmed passing.
- StaticNavigationSchedulerTests — FIFO service, frame/query/expansion limits, bounded requests, and cache reuse; user-confirmed passing.
- StaticNavigationInvalidationTests — local invalidation, pending work, stale results, and retained request budgets; user-confirmed passing.
- StaticNavigationStartConnectorTests — deterministic wall-contact escape, polygon contact skin, penetration/corner rejection, and unchanged walkability; user-confirmed passing.

**PlayMode**
- N/A

### Notes
- Passing validation is the user's reported result for the current foundation; Unity and EditMode/PlayMode tests were not run during checkpoint preparation.
- Earlier pending/failing entries below describe historical iterations and are superseded by this validation record.
- MainPrototype navigation validation has not been performed; no movement, predictive avoidance, prefab, scene, or ProjectSettings changes are included.

## 2026-09-19 - navigation-test-attribute-compatibility

### Summary
- Removed the NonParallelizable attribute unavailable in the project's NUnit version.
- Retained the contact-offset regression cases and their try/finally restoration of the physics setting.

### New or Updated Tests
**EditMode**
- StaticNavigationStartConnectorTests — removed the unsupported attribute causing CS0246.

**PlayMode**
- N/A

### Notes
- Unity, compilation, and tests not run as requested. No runtime code or package changes.

## 2026-09-19 - normalize-polygon-contact-skin

### Summary
- Confirmed from user-supplied diagnostics that exact box contact was rejected at the initial clearance check with startGap -0.0100008845 and contactOffset 0.01.
- Normalize both ClosestPoint start clearance and collider sweep distance by the implicit skin of standard unrounded polygon obstacles.
- Preserve body radius, numerical penetration tolerance, embedded-center rejection, authored edge radii, and circle/capsule geometry.

### New or Updated Tests
**EditMode**
- StaticNavigationStartConnectorTests — configured contact offsets, shallow true penetration, circular-obstacle penetration, authored box edge radius, and polygon-wall contact; original escape and corner regressions retained.

**PlayMode**
- N/A

### Notes
- Unity/tests not run as requested. Awaiting the user's fixture rerun; no passing result claimed.
- Replaced the ineffective witness-point correction. Diagnostics remain opt-in and editor-only.
- Contact settings must remain stable while the sampled world is in use; rounded/unsupported geometry remains conservative.

## 2026-09-19 - navigation-contact-failure-diagnostics

### Summary
- Recorded that the same four contact escape/determinism cases still fail after the distance correction.
- Added opt-in editor diagnostics for each connector rejection, including destination clearance, starting separation, inward motion, and swept distances.
- Included diagnostic details in the failing test assertions without runtime logging or altered safety thresholds.

### New or Updated Tests
**EditMode**
- StaticNavigationStartConnectorTests — failure messages now identify the rejection stage and measured clearance values for the reported cases.

**PlayMode**
- N/A

### Notes
- The previous correction is not validated. Awaiting the diagnostic output from the user's exact-contact test run before changing collision handling again.
- Unity/tests not run. Diagnostics are disabled by default and excluded from player builds; no gameplay integration.

## 2026-09-19 - navigation-contact-distance-correction

### Summary
- Addressed the contact sweep comparison between geometric body clearance and polygon-skin-inclusive collider distance.
- Normalize the swept distance using the obstacle witness point, capped by the contact offset; retain physical body radius and penetration tolerance.
- Added shallow-penetration, shallow-corner-clip, and circular-obstacle regression coverage.

### New or Updated Tests
**EditMode**
- StaticNavigationStartConnectorTests — preserves the four reported escape/determinism cases and adds penetration below contact-offset depth, shallow corner clipping, and circle contact.

**PlayMode**
- N/A

### Notes
- User reported four failing contact-connector cases before this change. The correction remains unverified in Unity; no Unity/tests run as requested.
- No scheduler, cache, movement, prefab, scene, or project physics-setting changes.

## 2026-09-18 - local-navigation-invalidation-and-contact

### Summary
- Added local old/new world-bounds invalidation of cached cells, edges, and pending samples with body-clearance-plus-cell padding.
- Prevented stale searches/results after geometry changes while retaining request expansion budgets and FIFO ordering.
- Added a short contact-only start connector with physical-radius swept-volume checks and deterministic normally-clear destinations.

### New or Updated Tests
**EditMode**
- StaticNavigationInvalidationTests — collider toggles, old/new and overlapping bounds, unaffected reuse, boundary/diagonal edges, pending work, in-flight budget retention, and stale completed results.
- StaticNavigationStartConnectorTests — numerical contact, tangential escape, inward rejection, penetration, normal-margin destinations, concave/corner sweep safety, distance cap, deterministic candidates, saturation, actor filtering, and unchanged global walkability.

**PlayMode**
- N/A

### Notes
- User reports prior navigation foundation EditMode fixtures passing. New tests were not run; Unity was not started as requested.
- Scheduler limits remain 128 sampling queries and 256 expansions per tick, one completion per tick, and 4096 total request expansions.
- No runtime wiring or obstacle events. Callers must synchronize collider edits, supply old/new bounds, and dispose the shared connector. Contact probes remain disabled outside synchronous queries.

## 2026-09-18 - shared-static-navigation-foundation

### Summary
- Extracted shared WorldGrid mapping and added a lazy cell/undirected-edge cache for one clearance profile.
- Replaced allocating physics queries with reusable buffers; saturated results remain Unknown and retry under budget.
- Added resumable deterministic A* and a FIFO scheduler capped at 128 sampling queries, 256 expansions, and one completion per frame.

### New or Updated Tests
**EditMode**
- StaticNavigationWorld2DTests — reusable overlap/sweep buffers, saturation safety, retries, and no duplicate endpoint queries.
- StaticNavigationWorldCacheTests — cold/warm cells, undirected edges, overlapping data reuse, unknown states, diagonals, and sampling caps.
- StaticNavigationSearchTests — eager/lazy equivalence, deterministic paths, pause/resume, 256-node steps, and the 4096 total budget.
- StaticNavigationSchedulerTests — FIFO ordering, frame deduplication, query/expansion caps, overlapping requests, cold/warm physics-query counts, and oversized request rejection.
- StaticNavigationGridTests and StaticNavigationPathfinderTests — existing alignment, clearance, path, and result contracts retained for manual regression execution.

**PlayMode**
- N/A

### Notes
- Unity and tests not run as requested. Fixtures include editor-only counters and test output for cold/warm comparisons; no passing or measured performance result is claimed.
- No invalidation, eviction, wall-contact escape, per-enemy lifecycle, or gameplay wiring. Geometry must remain unchanged during cache lifetime; persistent saturation can keep a FIFO request waiting.

## 2026-09-17 - codex/feat-static-navigation-grid

### Summary
- Added collider-clearance sampling and navigation walkability over aligned WorldGrid subdivisions.
- Selected four subdivisions per axis (0.25 units on MainPrototype WorldGrid); half-unit centers miss the specified 2.2-unit passage.
- Added deterministic bounded A* without enemy movement, scene, or prefab integration.

### New or Updated Tests
**EditMode**
- StaticNavigationWorld2DTests — solid filtering, triggers, disabled barriers, primary body clearance, transformed colliders, and actor exclusion.
- StaticNavigationGridTests — WorldGrid alignment, negative coordinates, rotation/scale, occupancy independence, bounds, neighbors, and corner safety.
- StaticNavigationPathfinderTests — direct/detour/concave routes, resolution comparison, narrow passages, deterministic selection, endpoint validation, budgets, and reconstructed edges.

**PlayMode**
- N/A

### Notes
- Unity and tests not run, as requested; all new coverage awaits user execution. No passing or Red/Green execution result is claimed.
- Sampling is synchronous and allocates physics-query results; the expansion budget bounds A* only. Grid/geometry changes require a new snapshot.

## 2026-09-15 - validated-predictive-surround-groups

### Summary
- User confirmed all requested EditMode and PlayMode tests pass for the eligibility/group fix.
- MainPrototype confirmed SmallMelee-to-SmallMelee and Lurker-to-Lurker avoidance, no mixed-group predictive influence, and unchanged mixed-group #277 physical separation.
- Predictive surround remains manually approved; ranged behavior is unchanged.

### New or Updated Tests
**EditMode**
- EnemySurroundEligibilityTests, EnemySurroundPrefabContractTests and requested predictive/separation regressions — passed, user-confirmed.

**PlayMode**
- EnemyPredictiveChasePlayTests, EnemySeparationPlayTests and requested predictive crowd/HOLD regressions — passed, user-confirmed.

### Notes
- Supersedes pending validation notes for the eligibility/group changes below. No local Unity/test execution by Codex.
- Publication scope excludes the separate PC mouse-isolation fixture change and ProjectSettings noise.

## 2026-09-15 - predictive-avoidance-shared-groups

### Summary
- Added explicit None, SmallMelee and Lurker predictive avoidance groups on EnemySurroundEligibility; its existing IsEligibleFor contract remains unchanged.
- Goblin melee uses SmallMelee and Lurker uses Lurker. Predictive neighbors must share the owner's non-None group; ranged prefab and global physics remain unchanged.
- Preserved solver tuning, speed, HOLD, attacks, targeting, crowd thresholds and downstream #277. Existing predictive fixtures now explicitly opt into SmallMelee.

### New or Updated Tests
**EditMode**
- EnemySurroundEligibilityTests — None rejects predictive CHASE without changing surround eligibility; enabled/disabled/missing contract coverage retained.
- EnemySurroundPrefabContractTests.EnemyPrefab_DefinesPredictiveAvoidanceGroup — verifies Goblin melee, Lurker and unchanged ranged assignments.

**PlayMode**
- EnemyPredictiveChasePlayTests.PredictiveNeighbors_UseSharedGroupInsteadOfEnemyIdentity — same-group and future-variant inclusion, mixed-group exclusion in both directions, and None exclusion before hard contact.
- EnemyPredictiveChasePlayTests.NonExperimentalPaths_AreExcluded — None preserves existing non-predictive movement input.
- EnemySeparationPlayTests.MixedAvoidanceGroups_RetainHardSeparation — Goblin melee and Lurker retain #277 separation under inward locomotion.
- EnemyApproachSpreadPlayTests, EnemyChaseApproachTargetPlayTests, EnemyMeleeHoldPlayTests, EnemyPredictiveChasePlayTests and EnemySoftApproachSpacingPlayTests — explicitly assign SmallMelee to preserve existing predictive regression coverage.

### Notes
- No Unity or tests run by Codex. Both this group change and the preceding eligibility review fix await manual validation.
- No staging, commit, push, PR update or CI trigger; waiting for user-confirmed passing tests.

## 2026-09-15 - predictive-chase-surround-eligibility-review-fix

### Summary
- Predictive CHASE now consumes EnemySurroundEligibility.IsEligibleFor(player), matching the existing surround contract.
- Disabled or missing eligibility rejects predictive CHASE and retains the existing non-predictive path; all prior eligibility guards remain intact.
- No avoidance tuning, neighbor selection, HOLD, hard separation, attack, targeting, speed or crowd-threshold changes.

### New or Updated Tests
**EditMode**
- EnemySurroundEligibilityTests.PredictiveChase_RequiresAuthoritativeSurroundEligibility — enabled, disabled and missing component regression cases.

**PlayMode**
- EnemyPredictiveChasePlayTests.NonExperimentalPaths_AreExcluded — added disabled/missing surround cases, preserving legacy movement vectors and existing ranged/barrier guards.
- EnemyPredictiveChasePlayTests.DisabledSurroundEligibility_ContinuesLegacyChase_AndCanReenablePrediction — verifies forward fallback movement while opted out and predictive re-entry when enabled.

### Notes
- Unity, EditMode and PlayMode were not run by Codex. This review fix awaits user validation; prior checkpoint results remain recorded below.
- PR update, review-thread resolution and normal EditMode/PlayMode CI await the user's passing results.

## 2026-09-15 - predictive-local-avoidance-final-validation

### Summary
- User confirmed all requested EditMode and PlayMode validation is green for the final checkpoint, including the production-geometry fixture and its 1e-4 physics tolerance.
- MainPrototype validation confirmed pre-contact curving, multi-sided surround, stable stationary melee HOLD, and no severe jitter, repeated side thrashing, abnormal outward launches or apparent speed boosts.
- Dense crowds can compress; occasional squeeze-in instead of a perfect wrap is accepted fallback behavior. The complete movement change preserves downstream #277 safety and existing ranged/barrier paths.

### New or Updated Tests
**EditMode**
- EnemyPredictiveAvoidanceTests and requested movement regression suites — passed, user-confirmed.

**PlayMode**
- EnemyApproachSpreadPlayTests, EnemyPredictiveChasePlayTests and requested movement regression suites — passed, user-confirmed; expected hard footprint remains 0.4 with tolerance 0.0001.

### Notes
- Final automated and MainPrototype validation supersedes the earlier pending cleanup-fixture status.
- No local Unity/test rerun during publication; normal PR EditMode and PlayMode CI will run separately.

## 2026-09-15 - predictive-local-avoidance-validated-checkpoint-cleanup

### Summary
- Recorded successful user validation: all requested tests passed before this cleanup, and MainPrototype produced the first movement closely matching the intended surround behavior.
- Melee enemies curve around one another before contact and occupy multiple sides of the Player; stationary melee HOLD remains stable, with no severe jitter, repeated left/right thrashing, abnormal outward launches or obvious speed boosts observed.
- Dense crowds still compress; occasional squeeze-in instead of a clean wrap is accepted fallback behavior for this checkpoint. This cleanup changes only tests, comments and documentation, not gameplay.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- EnemyApproachSpreadPlayTests.ProductionGeometry_TrailingEnemyAvoidsHoldingFrontBeforeHardContact — normal-speed trailing melee predicts a front enemy naturally in HOLD, using a 0.87684506 body radius, separate 0.2 separation sensor and 0.5 Player collider; checks lateral response before hard contact without physical recovery, stable front HOLD, speed cap and forward progress.
- EnemyApproachSpreadPlayTests.PredictiveMeleeChase_IgnoresAlternatingLegacySpacingInput — renamed and clarified messages; retained the existing direction-change and forward-progress assertions.

### Notes
- All requested tests and MainPrototype behavior passed before this cleanup, as reported by the user. The user subsequently confirmed final validation is green, including the upgraded fixture and 1e-4 tolerance; no local rerun was performed during publication.
- Removed the unused SetField helper and reflection import. Clarified that #299 composition belongs to retained legacy/non-predictive CHASE.
- No changes to predictive logic, thresholds, speed, HOLD, #277, attacks or targeting; no commit, push or PR.

## 2026-09-14 - predictive-approach-fixture-correction

### Summary
- Corrected two legacy approach fixtures that had no separation colliders and therefore could not exercise predictive avoidance.
- Replaced coincident spawns and proximity-only lane assertions with distinct sensor-backed enemies closing on a slower front enemy.
- Kept runtime tuning unchanged; retained checks for pre-contact curvature, forward progress, hard separation and absence of legacy bypass.

### New or Updated Tests
**EditMode**
- EnemyPredictiveAvoidanceTests.EqualVelocityNeighbors_DoNotRequireArtificialLaneFormation — equal velocities without predicted closing preserve preferred pursuit.

**PlayMode**
- EnemyApproachSpreadPlayTests.ClusteredMeleeGroup_AvoidsSlowerFrontEnemyBeforeContact — five sensor-backed enemies, pre-contact turning, speed cap and forward progress.
- EnemyApproachSpreadPlayTests.LongitudinalGroup_PredictsClosingMotionWithoutLegacySpacing — faster followers predict a slower front enemy while preserving progress and hard separation.

### Notes
- User reported both original lane assertions failing with zero lateral spread. The fixtures omitted EnemySeparationCollider, causing the predictor to return straight pursuit.
- The user subsequently confirmed all requested tests passed and MainPrototype validation succeeded before the 2026-09-15 cleanup.

## 2026-09-14 - codex/exp-predictive-local-avoidance

### Summary
- Replaced eligible melee Player CHASE soft-spacing and waypoint bypass with a local predictive velocity sampler; preserved the existing implementations for other paths.
- Added a 0.6-second horizon, 4.5-unit neighborhood, 15-degree samples bounded to 75 degrees, and full-speed preference with slower safe fallbacks.
- Kept stationary HOLD, #277, targeting, attacks, engagement, root/stagger/knockback, prefabs and project settings at checkpoint cc1965444cbc634edfe6b93dd6cb5cb19b43c940.

### New or Updated Tests
**EditMode**
- EnemyPredictiveAvoidanceTests — head-on prediction, off-path exclusions, deterministic ties, radius compression, speed/direction bounds, crossing prediction and low/dense-crowd forward progress.

**PlayMode**
- EnemyPredictiveChasePlayTests — five/eight same-side arrivals including rear-enemy arrival, stationary HOLD, hard footprints, speed caps and HOLD/ranged/barrier/root/steer-target exclusions.
- EnemyChaseApproachTargetPlayTests — updated controller expectations to predictive movement without legacy bypass; retained approach, separation, reacquisition and stationary-HOLD checks.
- EnemySoftApproachSpacingPlayTests — updated melee off-path expectation to bypass soft spacing; retained ranged spacing and dense arrival coverage.

### Notes
- The user confirmed all requested tests passed before the 2026-09-15 cleanup. MainPrototype validation was successful; the runtime checkpoint is manually accepted, including occasional squeeze-in fallback.
- Prediction uses observed Rigidbody2D velocities, with HOLD/root/stagger neighbors treated as stationary; relevant active living melee allies target the same Player, within 4.5 units of the mover. Count includes self.
- Preferred per-enemy radius is 2.5 times the #277 sensor radius below eight participants (0.5 units on current prefabs); eight or more uses 1 times (0.2 units).
- If no safe sample exists below eight, the radius multiplier relaxes through 2.5, 1.75, 1. At each radius, sample full speed first, then 75% and 50%. If every moving sample is unsafe, request zero and retain #277 recovery.
- Near-equal velocity costs retain the previous turn side; reset defaults deterministically to positive rotation. No outward candidates, waypoint assignments, collider enlargement or HOLD orbit.
- Active experiment bypasses EnemyApproachSpread.Compute (including #299/soft and angular contributions), EnemyChaseApproachTarget and EnemyBypassDirectionTransition. EnemyRingManager feeds remain available for unchanged ranged/HOLD paths.
- Prior uncommitted personal-space experiment and settings are preserved in the stash named "preserve failed personal-space experiment and local settings before predictive experiment"; no commit, push, PR or new worktree.

## 2026-09-14 - codex/fix-296-clean-restart-lookahead-4.5

### Summary
- Increased only BypassLookaheadDistance from 3f to 4.5f.
- Kept waypoint length, Player gate, engagement cutoff, filtering and all movement policies unchanged.

### New or Updated Tests
**EditMode**
- EnemyChaseApproachTargetTests — updated extended-range corridor expectations; added 4.5-unit center-boundary coverage using a large footprint and distant off-route/rear/endpoint exclusions.

**PlayMode**
- N/A

### Notes
- Unity and tests were not run, as requested.
- The unchanged Player gate still caps direct travel at 3 units; farther centers qualify only when their expanded footprints intersect that segment.
- No commit, push, publication or wider-gap tuning.

## 2026-09-14 - codex/fix-296-clean-restart-earlier-bypass

### Summary
- Extended bypass-only candidate collection and direct-corridor detection to 3 units while retaining the authored 1.5-unit waypoint and 3.5-unit Player surface-distance gate.
- Restricted extra distant allies to expanded-footprint corridor obstructions before activation, waypoint revalidation or tangent construction; retained local constraints and release hysteresis.
- Preserved side commitment, 100-degree guard, 225-degree/second smoothing, authored-speed cap, stationary melee HOLD, #277, #299/soft spacing and ranged/barrier policies.

### New or Updated Tests
**EditMode**
- EnemyChaseApproachTargetTests — added 16 cases across five methods covering early detection/range boundary, corridor and engagement exclusions, waypoint length, side/tangent isolation, release hysteresis and runtime blocker eligibility.

**PlayMode**
- EnemyChaseApproachTargetPlayTests.SameDirectionArrivals_SplitBeforeOldNeighborRange — added observed divergence of two arrivals while the front blocker remains beyond 1.5 units, with speed and footprint guards.

### Notes
- Unity, EditMode and PlayMode were not run, as requested. Tests were authored before the implementation; red/green execution and MainPrototype validation remain with the user.
- Existing smoothing, outward-guard, HOLD, #277/#299 and ranged/barrier regression tests are unchanged and must be rerun for this slice.
- Moving blockers can still cause unnecessary early detours; smoothing initially retains inward travel. No prediction, formation tuning or movement-system changes were added.
- Checkpoint ac1c7fd remains HEAD; no commit, push or PR. Both excluded ProjectSettings files were left untouched.

## 2026-09-08 - codex/fix-296-clean-restart-movement-checkpoint

### Summary
- Kept stationary melee HOLD, local CHASE bypass with stable side/target selection, 225-degree/second entry/replacement/exit smoothing, the 100-degree outward waypoint guard and authored-speed cap.
- Kept the 2-unit soft influence radius and melee-only 1.5 strength multiplier; preserved #277 hard separation, #299 steering limits, ranged policies, attack/engagement rules and authored speed.
- Removed preferred-position steering with explicit user approval, all arrival recording/export infrastructure and hooks, and superseded experiment documentation/tests. Cramped surround formation remains future work.

### New or Updated Tests
**EditMode**
- EnemyLocomotionTests and Castlebound.Tests.AI.EnemyControllerOrbitVsBarrierTests — stationary melee HOLD, entry/reseat/release, and ranged/barrier policy preservation.
- EnemyChaseApproachTargetTests — activation/clearing, stable side/target, outward guard, replacement transition, authored-speed/waypoint-step caps, ordinary spacing restoration and excluded states.
- EnemyBypassDirectionTransitionTests — entry/replacement/exit angular limits, magnitude preservation, convergence and lifecycle reset.
- EnemySoftApproachSpacingTests — soft feed boundaries/cancellation, authored speed, dense cap, melee strength, and ranged/HOLD exclusions; removed redundant distance sweeps.

**PlayMode**
- EnemyChaseApproachTargetPlayTests.OccupiedApproach_BypassesThenClearsAndHolds — observed body movement, smooth entry, attack reacquisition, route clearing, #277 footprints and stationary HOLD.
- EnemyMeleeHoldPlayTests — sustained stationary HOLD under alternating gaps plus the retained real-prefab #277 execution guard.
- EnemySoftApproachSpacingPlayTests — actual far melee/ranged movement consumes the appropriate spacing request; dense pairs compress below the soft radius and settle.

### Notes
- Unity, EditMode and PlayMode were not run. Post-prune user validation is required; no commit, push or PR was made.
- Removing preferred-position steering intentionally changes ordinary approach/facing and some bypass entry/exit trajectories. The user explicitly approved that change.
- No recorder or new diagnostic hook remains. Retained tests use movement outputs, existing state accessors, Rigidbody positions and fixture-local assertions.
- ProjectSettings/Physics2DSettings.asset and ProjectSettings/ShaderGraphSettings.asset remain excluded from this checkpoint because their differences are line-ending-only.
- Run EditMode: EnemyLocomotionTests, Castlebound.Tests.AI.EnemyControllerOrbitVsBarrierTests, EnemyChaseApproachTargetTests, EnemyBypassDirectionTransitionTests, EnemySoftApproachSpacingTests, EnemyApproachSpreadTests, EnemySeparationMathTests, EnemySeparationPrefabContractTests, EnemyEngagementTests.
- Run PlayMode: EnemyMeleeHoldPlayTests, EnemyChaseApproachTargetPlayTests, EnemySoftApproachSpacingPlayTests, EnemyApproachSpreadPlayTests, EnemySeparationPlayTests, EnemyAttackTargetLockPlayTests, EnemyEngagementPlayTests, EnemyRangedAttackPlayTests.

## 2026-08-31 - fix-ai-soft-spacing-and-walk-validation

### Summary
- Preserved raw summed soft-spacing magnitude so near-cancelled neighbor pressure cannot become full-strength CHASE lateral steering.
- Made repeated moving presentation requests idempotent while already walking so melee and ranged goblin Walk clips advance normally.
- Preserved forward progress, #277 separation, surround behavior, attack presentation, animation assets, and prefab structure.

### New or Updated Tests
**EditMode**
- EnemyApproachSpreadTests, EnemyAnimationPresenterTests, and EnemyGoblinVisualContractTests — cancellation-sensitive steering, Walk state contracts, and non-restarting goblin presentation.

**PlayMode**
- EnemyApproachSpreadPlayTests and EnemyGoblinAnimationPlayTests — stable far-CHASE progress and sustained runtime Walk animation advancement.

### Notes
- User confirmed the full EditMode suite and full PlayMode suite passed.
- MainPrototype CHASE was visibly smoother and less jittery; melee and ranged goblin Walk animation visibly advanced correctly.
- Residual CHASE-to-surround transition jitter remains intentionally tracked by #296.

## 2026-08-30 - fix-ai-soft-spacing-cancellation

### Summary
- Verified that normalizing near-cancelled distance-weighted neighbor sums amplified small geometry changes into full-strength CHASE lateral direction changes.
- Preserved raw summed separation magnitude when computing CHASE lateral preference while retaining exact-coincidence bias, forward progress, lateral limits, and surround-arrival behavior.
- Kept the neighbor feed, #277 non-impulse hard separation, HOLD behavior, prefabs, and movement-lock contracts unchanged.

### New or Updated Tests
**EditMode**
- EnemyApproachSpreadTests — near-cancelled neighbor sums produce bounded direction changes without losing direction sign or movement-speed limits.

**PlayMode**
- EnemyApproachSpreadPlayTests — alternating cancellation-sensitive spacing inputs remain stable and preserve forward progress during far CHASE outside surround arrival.

### Notes
- Full EditMode suite: 989 passed; full PlayMode suite: 120 passed in the already-open Unity Editor.
- MainPrototype dense-crowd manual validation remains pending.

## 2026-08-24 - fix-enemy-direct-stacking-final-validation

### Summary
- User validation confirmed the full EditMode and PlayMode suites pass with the final non-impulse separation, preventive locomotion clamp, and chase-lane behavior.
- MainPrototype validation confirmed direct stacking is substantially prevented, dense sprite overlap remains, chase movement is substantially smoother, and no unacceptable knockback chain reaction was observed.
- Wall, Barrier, Vault, combat, root/stagger, and related interaction contracts were acceptable in user validation.

### New or Updated Tests
**EditMode**
- Full EditMode suite — user-confirmed passing, including separation prefab/math and approach-spread contracts.

**PlayMode**
- Full PlayMode suite — user-confirmed passing, including separation, world stability, interaction routing, knockback isolation, and chase-lane coverage.

### Notes
- MainPrototype direct-stacking, dense-overlap, crowd-chase, knockback, and world/combat validation passed according to the user.
- CHASE → surround transition can still briefly clump/jitter before the final circle forms; intentionally deferred from #277 to follow-up #296 as separate movement polish.

## 2026-08-24 - fix-enemy-direct-stacking-chase-lanes

### Summary
- Verified that distance-weighted neighbor separation became laterally blind when crowd pressure aligned ahead/behind the Player pursuit direction, leaving dense CHASE groups on common paths until hard separation intervened.
- Extended existing approach spread with deterministic compression-scaled lane bias for longitudinal crowd pressure while retaining the authored forward floor and lateral cap.
- Faded the added lane influence as near-Player angular surround arrival takes over; hard separation, HOLD, Barrier targeting, and movement-lock contracts remain unchanged.

### New or Updated Tests
**EditMode**
- EnemyApproachSpreadTests — longitudinal lane creation, compression-to-arrival fade, preserved lateral authority, forward progress, and speed cap.

**PlayMode**
- EnemyApproachSpreadPlayTests — a longitudinally compressed group develops multiple lanes before near-Player surround behavior while continuing forward.

### Notes
- Focused EditMode, focused PlayMode, full EditMode, full PlayMode, and MainPrototype crowd validation remain pending user execution; no passing result is claimed.
- Codex did not run Unity, EditMode, or PlayMode tests.

## 2026-08-23 - fix-enemy-direct-stacking-clamp-tolerance

### Summary
- Traced repeated fallback counts during stable preventive convergence to float-sized residual penetrations at the exact sensor-radius boundary rather than meaningful overlap.
- Aligned preventive and fallback geometry with one tolerance equal to one percent of Physics2D.defaultContactOffset.
- Kept the non-impulse sensor, footprint size, scheduled-target prediction, deterministic fallback ownership, and movement behavior unchanged.

### New or Updated Tests
**EditMode**
- N/A — existing separation math and prefab contracts remain unchanged.

**PlayMode**
- EnemySeparationPlayTests — existing sustained-inward regression remains the acceptance test for stable preventive convergence without repeated fallback correction.

### Notes
- Focused EnemySeparationPlayTests and the full PlayMode suite remain pending user execution; no passing result is claimed.
- Codex did not run Unity, EditMode, or PlayMode tests.

## 2026-08-23 - fix-enemy-direct-stacking-preventive-clamp

### Summary
- Verified that ordinary inward MovePosition requests repeatedly re-entered the hard footprint after post-physics correction, producing visible interpolation jitter.
- Added a pair-aware preventive locomotion clamp that removes only footprint-violating inward displacement while preserving tangential, outward, soft-spacing, and knockback movement.
- Retained bounded post-physics depenetration as an exceptional fallback for coincident spawn and external overlap states.

### New or Updated Tests
**EditMode**
- EnemySeparationMathTests — inward minimum-footprint clipping with tangential and outward movement preservation.

**PlayMode**
- EnemySeparationPlayTests — sustained opposing production locomotion settles at the minimum without repeated fallback corrections while retaining tangential movement and dense visual overlap.

### Notes
- Focused EditMode, focused PlayMode, full EditMode, full PlayMode, and MainPrototype validation remain pending user execution; no passing result is claimed.
- Codex did not run Unity, EditMode, or PlayMode tests.

## 2026-08-20 - fix-enemy-direct-stacking-opposing-movement-follow-up

### Summary
- User validation confirmed the prior #277 failures pass individually; full PlayMode isolated one remaining opposing-MovePosition timing regression.
- Verified that pre-physics depenetration reached the 0.40 sensor footprint before the final two 0.04 inward MovePosition requests reduced the observed separation to 0.32.
- Reconciled the same bounded, deterministic pair correction from Enemy trigger callbacks after scheduled movement is applied, without changing sensor size or architecture.

### New or Updated Tests
**EditMode**
- EnemySeparationMathTests — opposing 0.08 penetration is fully split into two 0.04 bounded corrections.

**PlayMode**
- EnemySeparationPlayTests — existing opposing-MovePosition minimum-footprint regression remains the behavioral acceptance test.

### Notes
- The focused opposing test, full EnemySeparationPlayTests, and full PlayMode suite require user rerun; no passing result is claimed for this correction.
- Codex did not run Unity, EditMode, or PlayMode tests.

## 2026-08-20 - fix-enemy-direct-stacking-non-impulse-replacement

### Summary
- Removed the rejected solid Dynamic-Rigidbody Enemy separation response and its obsolete physics material after validation proved knockback transferred through neighboring bodies.
- Reused the small child footprint as an Enemy-only trigger sensor with one deterministic pair owner and capped, allocation-conscious depenetration.
- Preserved root/stagger locks, isolated knockback momentum, and clamped corrections with the primary collider against Player and authored world-solid geometry.

### New or Updated Tests
**EditMode**
- EnemySeparationPrefabContractTests and EnemySeparationMathTests — non-impulse sensor contracts, deterministic coincidence axis, blocked-side redistribution, and both-locked behavior.

**PlayMode**
- EnemySeparationPlayTests — coincident and ordinary separation, mixed crowd progress, world-contact tolerance/isolation, root/stagger locks, knockback isolation, both-locked deferral, and unchanged hit routing.

### Notes
- Full EditMode and the three focused PlayMode failures require user rerun against the replacement implementation; no passing result is claimed.
- Codex did not run Unity, EditMode, PlayMode, or MainPrototype validation.

## 2026-08-20 - fix-enemy-direct-stacking-architecture-reassessment

### Summary
- Full EditMode remained green, while exact coincident recovery, Barrier tolerance, and knockback isolation remained failing diagnostics in PlayMode.
- Verified that coincidence callbacks never execute because the separation colliders capture no contact layers, even though Enemy callback layers are enabled.
- Rejected solid Dynamic-Rigidbody Enemy separation because its mutual Enemy force masks transmit knockback impulses into neighboring enemies; replacement design remains pending approval.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- N/A

### Notes
- The Barrier diagnostic measures the primary body at -0.005053639 signed distance, within the authored Physics2D default contact offset of 0.01; the separation child excludes Barrier/world contact.
- Recommended replacement: an allocation-conscious, bounded Enemy-only overlap/depenetration owner that does not use physical Enemy-to-Enemy impulse response and clamps corrections against primary world geometry.
- Codex did not run Unity or tests; the three PlayMode diagnostics remain failing pending replacement-design approval and implementation.

## 2026-08-20 - fix-enemy-direct-stacking-validation-follow-up

### Summary
- User validation passed full EditMode and found three focused PlayMode failures: exact coincident recovery, primary-body Barrier settling, and root contact displacement.
- Added an Enemy-only callback and deterministic sub-radius tie-break for the exact identical-circle degeneracy while leaving ordinary separation to Physics2D.
- Kept Barrier/world isolation unchanged, allowed the forced-movement fixture to settle before asserting primary-body clearance, and bounded root/stagger displacement by initial contact penetration instead of an arbitrary distance.

### New or Updated Tests
**EditMode**
- EnemySeparationPrefabContractTests — separation callbacks remain restricted to the Enemies layer.

**PlayMode**
- EnemySeparationPlayTests — exact coincident recovery, settled primary-body world clearance, separation-child world isolation, and penetration-relative root/stagger locks.

### Notes
- Full EditMode passed before this follow-up; the three corrected PlayMode tests and both full suites require user rerun.
- Codex did not run Unity, EditMode, PlayMode, or MainPrototype validation.

## 2026-08-20 - fix-enemy-direct-stacking

### Summary
- Verified that active enemies use one large primary combat/body collider while the Enemies layer globally ignores itself, leaving soft steering unable to guarantee minimum center separation.
- Added a small child-only Enemy separation footprint with isolated per-collider layer overrides and a neutral zero-friction, zero-bounce material.
- Preserved the primary collider as the authoritative engagement, combat, Player, Barrier, projectile, trap, and world-contact footprint.

### New or Updated Tests
**EditMode**
- EnemySeparationPrefabContractTests — melee, ranged, and Lurker Rigidbody2D, primary-body, child-footprint, layer-override, material, tag, and unchanged global-matrix contracts.

**PlayMode**
- EnemySeparationPlayTests — opposing and coincident convergence, mixed-crowd progress, wall/Barrier/Vault stability, root/stagger/knockback behavior, combat/projectile/trap routing, and Player primary-body contact.

### Notes
- Unity, EditMode, PlayMode, and MainPrototype validation were not run; validation remains pending from the user.
- Barrier repair overlap handling and Tower targeting explicitly ignore the separation-only child so existing primary-collider routing remains authoritative.

## 2026-08-20 - fix-player-barrier-repair-overlap

### Summary
- Restored the long-standing pre-#294 Barrier resolver as the authoritative repair-time Player relocation path.
- Preserved #294 full-vector sweep-and-slide for ordinary movement without a second recovery or navigation system.
- Added a minimal mover handoff for queued MovePosition cancellation and collider-center cache synchronization after external relocation.
- Added a bounded inward-only signed-distance correction for residual penetration after the historical repair target.

### New or Updated Tests
**EditMode**
- BarrierRepairOverlapAnchorTests and BarrierRepairOverlapPushTests — historical inward Player relocation, rotated offset-circle residual correction, already-clear target behavior, and unchanged enemy separation behavior.

**PlayMode**
- BarrierRepairOverlapIntegrationPlayTests and BarrierRepairPlayerRecoveryPlayTests — inward repair relocation with representative rotated offset-circle geometry, full clearance, active-movement synchronization, pending MovePosition cancellation, next-step stability, and immediate movement recovery.

### Notes
- The #294 mover can retain a queued MovePosition and cached collider-center offset after another system directly sets Rigidbody2D.position; without reconciliation, the next physics step can restore stale movement or interpret the old center state.
- Existing #294 movement/dash and enemy repair expulsion/retarget suites remain the regression authority for those unchanged behaviors.
- MainPrototype diagnostics verified that the historical resolver selected the correct inward direction, but the actual post-reposition ColliderDistance2D remained overlapped at approximately -0.0255 signed distance for a rotated offset Player circle.
- The residual came from assigning the bounds-based historical target to the Rigidbody root while the rotated collider offset displaced the actual world-space circle center; follow-up correction now uses the measured signed penetration plus the existing skin along the same inward direction.
- The active-movement regression drives PlayerController's production movement-input contract while retaining direct mover invocation only to stage the pre-repair MovePosition under test.
- All EditMode and PlayMode tests passed — user-confirmed; Codex did not run Unity or tests.
- MainPrototype validation passed — user confirmed no sticking against walls, corners, the Vault, or repaired Barriers; inward repair relocation and ordinary #294 movement remained correct.
- Enemy repair behavior remained acceptable during user validation.

## 2026-08-14 - fix-player-solid-collider-sticking

### Summary
- Replaced independent-axis Player collision with bounded full-vector CircleCast sweep-and-slide.
- Added deterministic contact-normal clipping and preventive collider-offset rotation sweeping.
- Added focused Player collision, dash regression, collider geometry, and allocation coverage.

### New or Updated Tests
**EditMode**
- PlayerSweepSlideMathTests — collider offset/radius derivation, tangential clipping, deterministic corner constraints, and repeated allocation-free math.

**PlayMode**
- PlayerCollisionMove2DPlayTests and PlayerDashPlayTests — Barrier/Vault edges and corners, seams, sustained sliding, rotated blockers, rapid facing rotation, dash blocking, and post-contact recovery.

### Notes
- Focused EditMode and PlayMode tests passed — user-confirmed.
- MainPrototype Barrier, wall, and Vault validation passed during rapid facing rotation and dash contact — user-confirmed.

## 2026-08-14 - fix-pr-293-dynamic-input-state

### Summary
- Applied synthetic mouse state directly to the Dynamic input state so Editor updates cannot consume fixture events first.
- Preserved the real InputAction, PlayerInput SendMessages, and production Fire/Defend callback integration path.
- Removed temporary timing diagnostics and discarded InputTestFixture, pairing, and lifecycle experiments.

### New or Updated Tests
**EditMode**
- N/A — N/A

**PlayMode**
- PcControlModePlayTests — deterministic synthetic mouse attack/defense input through Dynamic action processing.

### Notes
- Full local PlayMode suite passed — user-confirmed.

## 2026-08-13 - fix-pr-293-headless-input-fixture

### Summary
- Made synthetic PC input independent of application focus during headless PlayMode execution.
- Explicitly paired keyboard and mouse devices with the fixture PlayerInput and verified its Player action map.
- Processed queued mouse events deterministically through the Input System action/callback path.

### New or Updated Tests
**EditMode**
- N/A — N/A

**PlayMode**
- PcControlModePlayTests — deterministic PlayerInput mouse attack/defense callbacks in interactive and headless execution.

### Notes
- Full PlayMode suite passed and MainPrototype behavior remained correct — user-confirmed.

## 2026-08-13 - fix-pr-293-mouse-combat-and-pointer-facing

### Summary
- Repaired PC mouse attack and defense delivery after gameplay/pointer-mode transitions without adding parallel combat polling.
- Centralized transition-gate release once mouse buttons are physically released and kept UI pointer suppression authoritative.
- Restricted immediate facing presentation to locked relative-mouse gameplay so pointer-mode WASD fallback uses existing smooth rotation.
- Removed the upgrade menu's legacy global player pause and excluded mobile-only touch surfaces from desktop UI pointer ownership.
- Made visible inventory and vault panel surfaces consume pointer clicks while leaving off-panel combat input available.

### New or Updated Tests
**EditMode**
- PcControlModeTests and UI panel controller tests — direct gameplay presentation, pointer-mode smooth presentation, desktop hit-test filtering, and visible panel click ownership.

**PlayMode**
- PcControlModePlayTests — action-driven mouse combat, real upgrade-menu off-UI combat, desktop-versus-mobile UI raycasts, transition click-through prevention, and smooth pointer-mode WASD fallback.

### Notes
- Full suite and MainPrototype validation results pending.

## 2026-08-13 - feat-pc-relative-mouse-ui-pointer-modes

### Summary
- Promoted horizontal relative-mouse facing and locked gameplay cursor behavior into the production PC control path.
- Added one control-mode owner for gameplay, pointer UI, cursor state, input suppression, and safe transitions.
- Integrated backpack, vault, upgrade/start-wave, and Bear Trap placement while preserving world-relative movement, combat, dash, mobile, and gamepad contracts.

### New or Updated Tests
**EditMode**
- PcControlModeTests and PlayerFacingOrchestratorTests — relative accumulation, persistent facing, vertical rejection, pointer priority, UI suppression policy, movement fallback, device isolation, cursor policy, transition contracts, prefab wiring, world-relative movement, and immediate presentation alignment.

**PlayMode**
- PcControlModePlayTests — independent world-relative movement and facing, dash regression, defense alignment, cursor lifecycle, and stale-delta transition prevention.

### Notes
- EditMode and PlayMode suites were not run at the user's request; the user will execute both suites and the MainPrototype behavior matrix manually.

## 2026-08-10 - feat-player-directional-combat-dash

### Summary
- Added a focused directional dash owner with normalized snapshot direction, broad rear-hemisphere duration reduction, cooldown, and independently timed invulnerability.
- Routed desktop, gamepad, and mobile release input through the shared Dash action while preserving movement, facing, defense, attack-reset, and collision ownership.
- Integrated collision-clamped dash velocity and action restrictions without adding enemy displacement, progression, floating-control presentation, or general collider redesign.

### New or Updated Tests
**EditMode**
- PlayerDashControllerTests, PlayerDashCombatIntegrationTests, DashInputContractsTests, TouchMovementZoneTests, and PotionUseControllerTests — direction, speed/duration/distance, lifecycle, i-frames, combat restrictions, generated input, mobile release semantics, prefab tuning, repair, potion, and damage regression coverage.

**PlayMode**
- PlayerDashPlayTests — desktop/gamepad bindings, full/rear movement, facing independence, no steering, Wall/Barrier/Vault clamping and recovery, independent i-frames, combat cancellation, mobile virtual-gamepad release, and zero enemy damage/displacement.

### Notes
- Full isolated-project suites pass: EditMode 950/950 and PlayMode 88/88; MainPrototype manual validation was not run because Windows app control could not access the existing Unity editor session.

## 2026-07-29 - feat-60-pixel-perfect-camera

### Summary
- Configured the MainPrototype camera for PPU32 pixel-perfect rendering with a tunable 960x540 reference resolution.
- Applied a strict size-8.4375 view while preserving scene-authored camera ownership and the existing follow behavior.
- Filled adaptive landscape displays with additional world visibility instead of borders or fractional stretching.

### New or Updated Tests
**EditMode**
- CameraScaleBaselineTests — verifies the scene-authored PixelPerfectCamera component, PPU, reference resolution, framing, and scaling options.
- CameraFollowTests — verifies automatic Player resolution and authored-offset following.
- MobilePresentationSettingsTests — verifies landscape-only autorotation on mobile.

**PlayMode**
- ScaleBaselineSmokePlayTests — verifies the pixel-perfect camera contract and strict 540-pixel framing in MainPrototype.

### Notes
- EditMode and PlayMode tests pass; manual validation confirmed uniform pixels, adaptive full-screen framing, acceptable zoom, and landscape presentation.

## 2026-07-29 - fix-102-targeted-feedback-routing

### Summary
- Routed targeted enemy-hit and barrier-hit cues directly to their registered listener instead of broadcasting to every active target.
- Preserved the existing untargeted player red-screen flash behavior and all authored visual tuning.
- Restored flash visuals to their baseline when listeners are disabled mid-effect.

### New or Updated Tests
**EditMode**
- FeedbackEventChannelContractTests — covers matching-target delivery, non-target exclusion, listener removal, and untargeted broadcasts.

**PlayMode**
- FeedbackRoutingPlayTests — verifies enemy-specific flash routing, unchanged player screen feedback, and disable-time visual restoration.
- BarrierHitShakeVisualSegmentPlayTests — retains targeted barrier shake and authored-baseline regression coverage.

### Notes
- EditMode and PlayMode tests pass; manual validation confirmed feedback behavior is unchanged.

## 2026-07-28 - perf-241-barrier-registry-targeting

### Summary
- Changed home-barrier selection to consume the live BarrierHealth registry without building temporary Transform arrays.
- Preserved nearest-anchor selection, deterministic tie-breaking, retained homes, and targeting fallback behavior.
- Removed the unused allocating active-gate transform helper.

### New or Updated Tests
**EditMode**
- CastleTargetSelectorHomeBarrierTests — covers direct registry consumption, nearest selection, tie-breaking, retained homes, and broken-barrier behavior.

**PlayMode**
- EnemyTargetingPlayTests — verifies disabled and destroyed barriers leave the live registry and targeting safely reassigns.

### Notes
- EditMode and PlayMode tests pass; manual validation confirmed targeting behavior remains unchanged.

## 2026-07-28 - feat-256-expanded-barrier-spawn-formations

### Summary
- Replaced the single barrier spawn marker with prefab-authored center, left, and right lanes.
- Positioned every lane 21 units outward with six-unit flank offsets and converging inward directions.
- Preserved runtime spawning, targeting, wave timing, balance, and engagement behavior.

### New or Updated Tests
**EditMode**
- BarrierPrefabVisualContractTests — covers exact lane count, identities, unique positions, 21-unit distance, flank offsets, SystemsRoot ownership, and inward direction.

**PlayMode**
- CastleTilemapRuntimeContractsPlayTests — verifies every cardinal barrier produces three correctly rotated inward-facing lanes.

### Notes
- EditMode and PlayMode tests pass; manual validation confirmed the three-lane formation behaves correctly.

## 2026-07-28 - feat-255-directional-grouped-spawn-markers

### Summary
- Added prefab-authored spawn lane and inward-direction data through the runtime spawn contract.
- Changed marker ordering to select barriers before lanes with round-robin and seeded lane coverage.
- Assigned unique runtime gate IDs to generated barriers and initialized enemy facing without coupling spawn groups to targeting.

### New or Updated Tests
**EditMode**
- BarrierAssemblyBuilderTests, SpawnMarkerOrderBuilderTests, EnemySpawnerTests, and EnemyFacingTests — cover unique gate identity, marker ownership, grouped fairness, seeded lane determinism, request propagation, and facing initialization.

**PlayMode**
- EnemySpawnerRunnerPlayTests — covers cardinal initial facing and preserves spawn-count, position, and mixed-wave behavior.

### Notes
- EditMode and PlayMode tests pass; manual validation confirmed existing gameplay behavior remains unchanged.

## 2026-07-27 - refactor-253-melee-engagement

### Summary
- Added one collider-aware EnemyEngagement contract for melee HOLD, release, and attack reach.
- Removed duplicated engagement tuning from enemy controllers, attacks, and barrier approach geometry.
- Migrated both melee prefabs to a 0.5-unit surface gap with a 0.25-unit release margin.

### New or Updated Tests
**EditMode**
- EnemyEngagementTests, EnemyLocomotionTests, EnemyControllerOrbitVsBarrierTests, EnemySurroundPrefabContractTests, EnemyApproachSpreadTests, and EnemyBarrierApproachAnchorTests — cover surface distance, hysteresis, trigger exclusion, shared tuning ownership, locomotion, approach spreading, and prefab migration.

**PlayMode**
- EnemyEngagementPlayTests — verifies the shared surface gap completes barrier attacks from all four cardinal directions.

### Notes
- EditMode and PlayMode passed; manual validation confirmed normal player and barrier engagement behavior.

## 2026-07-27 - feat-239-directional-facing

### Summary
- Added tunable 2D enemy turning with south as the authored sprite-forward direction.
- Required melee attacks against players and barriers to satisfy the configured facing cone before and after windup.
- Migrated both melee prefabs and added regression coverage for exact opposite-direction turns and attack alignment.

### New or Updated Tests
**EditMode**
- EnemyFacingTests, EnemyAttackAlignmentTests, and EnemySurroundPrefabContractTests — cover bounded 2D turning, south-facing sprite orientation, shared attack eligibility, and prefab-facing contracts.

**PlayMode**
- EnemyAttackTargetLockPlayTests — verifies a misaligned enemy turns before attacking while preserving target-lock, cancellation, and cooldown behavior.

### Notes
- EditMode and PlayMode passed; manual validation confirmed enemies face and damage all four barriers, including the south barrier at round start.

## 2026-07-25 - refactor-242-prefab-migration

### Summary
- Added EnemyTargeting and EnemyLocomotion to both serialized melee prefabs.
- Migrated the authored barrier pass-through radius to EnemyTargeting.
- Added prefab contract coverage for extracted component references and tuning.

### New or Updated Tests
**EditMode**
- EnemySurroundPrefabContractTests — verifies both melee prefabs serialize targeting, locomotion, controller references, and pass-through tuning.

**PlayMode**
- N/A — existing enemy behavior regression coverage remains unchanged.

### Notes
- EditMode and PlayMode passed; manual validation confirmed enemy behavior and player controls function correctly after restarting Unity.

## 2026-07-23 - refactor-242-enemy-responsibilities

### Summary
- Extracted target selection and target state into EnemyTargeting.
- Extracted CHASE/HOLD state, root handling, knockback, and body movement into EnemyLocomotion.
- Reduced EnemyController2D to orchestration while preserving existing melee behavior.
- Restored home-barrier targeting when a repaired barrier pushes a committed enemy outside.

### New or Updated Tests
**EditMode**
- EnemyTargetingTests and EnemyLocomotionTests — cover unified target decisions, ingress commitment reset after repair, CHASE/HOLD state, root handling, and movement ownership.

**PlayMode**
- EnemyTargetingPlayTests, EnemyApproachSpreadPlayTests, and EnemyRingEligibilityPlayTests — cover repaired-barrier retargeting and preserve approach spreading and surround eligibility.

### Notes
- EditMode 741/741 and PlayMode 60/60 passed; manual validation confirmed repaired-barrier retargeting and outside-enemy knockback.

## 2026-07-18 - feat-246-approach-spreading

### Summary
- Added local separation plus bounded open-angle arrival steering for eligible melee enemies during player pursuit.
- Preserved direct lone-enemy, barrier, HOLD, and forced attack-reacquisition movement.
- Added stable overlap symmetry breaking, gradual surround-arrival tuning, and forward-motion limits to both melee prefabs.

### New or Updated Tests
**EditMode**
- `EnemyApproachSpreadTests` and `EnemySurroundPrefabContractTests` — cover local separation, overlap fallback, cleared non-local gaps, world-direction open-gap steering, distant direct pursuit, forward progress, speed caps, and melee prefab contracts.

**PlayMode**
- `EnemyApproachSpreadPlayTests` — covers early multi-path separation, direct spaced and lone pursuit, and direct #245 forced reacquisition.

### Notes
- EditMode 732/732 and PlayMode 59/59 passed; manual validation confirmed open-gap steering still behaves as intended.

## 2026-07-17 - fix-247-surround-eligibility

### Summary
- Restricted player-ring calculations to active, living, unrooted melee enemies targeting the player.
- Cleared stale angular gaps when enemies become ineligible or their controller is disabled.
- Added explicit melee-surround eligibility to both current enemy prefabs.

### New or Updated Tests
**EditMode**
- `EnemySurroundEligibilityTests`, `EnemyRingEligibilityTests`, and `EnemySurroundPrefabContractTests` — cover the eligibility matrix, filtered ring inputs, stale-gap cleanup, ranged-safe exclusion, and melee prefab contracts.

**PlayMode**
- `EnemyRingEligibilityPlayTests` — verifies mixed-target rings assign gaps only to eligible player-targeting melee enemies.

### Notes
- EditMode 724/724 and PlayMode 55/55 passed; manual validation confirmed existing eligible-enemy behavior remains unchanged.

## 2026-07-17 - fix-245-lock-melee-target

### Summary
- Locked each melee windup to the enemy's selected target.
- Cancelled escaped or deselected targets without damage or completed-attack cooldown.
- Resumed pursuit until collider-aware attack reach is reacquired.

### New or Updated Tests
**EditMode**
- `EnemyAttackTargetLockTests` — covers target identity, hit-time reach validation, and cancellation cooldown decisions.

**PlayMode**
- `EnemyAttackTargetLockPlayTests` — covers target-only damage, windup escape cancellation, pursuit resume, and fresh windup behavior.

### Notes
- EditMode 712/712 and PlayMode 54/54 passed in an isolated Unity project because the primary project was open in another editor instance.

## 2026-07-16 - fix-42-inside-barrier-damage-gate

### Summary
- Blocked protected barrier recipients at the final enemy damage boundary.
- Prevented player-targeted swings from damaging overlapping gates when both actors are inside.
- Preserved damage to non-barrier recipients and legitimate outside barrier attacks.

### New or Updated Tests
**EditMode**
- `EnemyAttackTargetTypeTests` — verifies a player-targeted attack blocks an inside barrier recipient without blocking non-barrier damage.

**PlayMode**
- N/A — N/A

### Notes
- EditMode and PlayMode test suites passed; manual validation confirmed enemies inside the castle do not damage barriers.

## 2026-07-16 - chore-44-remove-barrier-release-margin

### Summary
- Removed the unused barrier-specific release-margin configuration.
- Narrowed barrier hold decisions to barrier state, distance, and hold radius.
- Preserved controller release-margin hysteresis for non-barrier targets.

### New or Updated Tests
**EditMode**
- `EnemyBarrierHoldBehaviorTests` — covers broken, inside-radius, and outside-radius barrier hold decisions using the narrowed contract.

**PlayMode**
- N/A — N/A

### Notes
- EditMode and PlayMode test suites passed; manual validation confirmed enemy behavior is unchanged.

## 2026-07-16 - codex-ui-p5-meaningful-failure-closeout

### Summary
- Replaced duplicate Rise Again summary copy with the approved philosophical failure line.
- Preserved the Rise Again button as the single restart call to action.
- Strengthened fast-restart validation by exercising the actual failure-screen button.

### New or Updated Tests
**EditMode**
- `RunSummaryFormatterTests` — validates the approved philosophical line and guards against duplicate Rise Again copy.

**PlayMode**
- `DeathScreenRestartPlayTests` — validates the Rise Again button reloads MainPrototype with a fresh GameManager.

### Notes
- N/A

## 2026-07-15 - codex-ui-failure-run-summary

### Summary
- Added a complete run summary to the failure screen for issues #96 and #99.
- Added actual player damage-taken tracking, including lethal overkill clamping.
- Preserved the existing Rise Again restart flow while rendering the summary only on failure.

### New or Updated Tests
**EditMode**
- `RunStatsTests` — covers damage-taken initialization, accumulation, validation, and runtime relay tracking.
- `DamageTakenRunStatsRegressionTests` — validates lethal damage records only actual player health lost.
- `RunSummaryFormatterTests` — validates every run statistic maps to the failure summary.

**PlayMode**
- `DeathScreenRestartPlayTests` — validates the death screen displays populated run summary values and retains its tappable restart button.

### Notes
- N/A

## 2026-07-15 - codex-stats-run-stats-tracking-service

### Summary
- Added run counters for waves survived, enemies killed, damage dealt, repairs, health restored, and gold flow.
- Connected counters to confirmed gameplay outcomes through a lightweight runtime event relay.
- Excluded overheal and starting currency from earned run totals.

### New or Updated Tests
**EditMode**
- `RunStatsTests` — validates zero initialization, accumulation, wave survival, invalid amounts, and starting currency semantics.
- `HealthRunStatsRegressionTests` — validates health-restored stats count actual recovery without overheal.

**PlayMode**
- N/A — runtime wiring is installed by the existing `GameManager` without scene changes.

### Notes
- N/A

## 2026-07-14 - codex-spawning-lurker-enemy-type

### Summary
- Added the Lurker enemy type with a 2-frame sprite-sheet loop and dedicated prefab.
- Added Lurker balance at 35 health with slower movement than the current grunt enemy.
- Updated generated wave ramp scheduling to support multiple enemy type sequences in one wave, including explicit per-tier counts.
- Tuned the BasicSpawnSchedule Lurker ramp to start with 1 Lurker on wave 3 and add 1 every other wave.

### New or Updated Tests
**EditMode**
- `EnemySpriteSheetLoopTests` — validates runtime sheet slicing and looping.
- `WaveScheduleRampTests` — validates generated ramp waves split counts across multiple unlocked enemy types and honor explicit Lurker count ramps.
- `EnemySpawnerTests` — validates mixed wave sequences emit the correct enemy type requests.
- `EnemyBalanceTableTests` — validates Lurker balance and authored asset wiring.
- `PrefabSmokeTests` — validates the Lurker prefab runtime components and sprite-sheet loop wiring.
- `EnemySpawnScheduleAssetBalanceTests` — validates MainPrototype Lurker prefab mapping and BasicSpawnSchedule Lurker unlock.
- `PpuImportBaselineTests` — includes Lurker art in pixel import baseline coverage.

**PlayMode**
- `EnemySpawnerRunnerPlayTests` — validates the runtime spawner can emit both grunt and Lurker prefabs from one authored wave.

### Notes
- N/A

## 2026-07-14 - codex-backpack-move-to-vault

### Summary
- Added Backpack context menu transfer into the Castle Vault with the short `Vault` button label.
- Renamed the Vault-to-Backpack context action to `Backpack`.
- Gated Backpack-to-Vault transfer to inside-castle PreWave access while preserving Drop, Equip, and Vault panel actions.

### New or Updated Tests
**EditMode**
- `InventoryContextMenuControllerTests` — validates Backpack-to-Vault transfer, short action labels, menu close/retain behavior, and outside-castle / in-wave blocking.
- `InventoryPanelControllerTests` — validates Backpack row context menus expose the `Vault` action beside existing Drop and Equip actions.

**PlayMode**
- `InventoryPanelControllerPlayTests` — validates runtime Backpack context menu can move one item into the Vault when inside the castle during PreWave.

### Notes
- N/A

## 2026-07-11 - codex-vault-world-toggle

### Summary
- Added Vault world interaction toggling so the same input can open or close the dedicated Vault panel.
- Routed keyboard and touch-hold Vault input through the toggle path while preserving open-only `TryOpenVault` behavior.
- Kept the existing Vault close button, Backpack side-by-side behavior, and between-wave open gate intact.
- Fixed Vault context menus to use a Vault-scoped menu instance and clamp menu placement inside the owning panel.

### New or Updated Tests
**EditMode**
- `VaultWorldInteractionTests` - validates toggle open, toggle close, blocked open attempts, out-of-range close blocking, open-only compatibility, and touch fallback routing.
- `InventoryContextMenuControllerTests` - validates context menu placement clamps inside its parent panel.
- `VaultPanelControllerTests` - validates Vault menus do not steal Backpack menu ownership when both panels share a root.

**PlayMode**
- `VaultWorldInteractionPlayTests` - validates runtime toggle close/reopen while Backpack remains visible and the close button still closes the Vault.

### Notes
- Local EditMode runner could not execute because `ci/run-editmode.ps1` currently parse-fails in this shell.
- Local PlayMode runner could not execute because the configured Unity editor path was not found in this shell.

## 2026-07-10 - codex-vault-dedicated-panel

### Summary
- Added a dedicated Vault panel separate from the Inventory panel with a close button.
- Routed world Vault interaction to open the dedicated Vault panel while allowing Backpack to remain visible.
- Kept Shop and Backpack behavior unchanged, with club/dagger art metadata cleanup carried into the branch.

### New or Updated Tests
**EditMode**
- `VaultPanelControllerTests` — validates dedicated Vault rendering, close button behavior, blocked state, refresh, Vault context menu actions, and Vault weapon equip behavior.
- `VaultWorldInteractionTests` — validates world Vault interaction opens the dedicated panel and preserves Backpack visibility.
- `InventoryPanelControllerTests` — validates Inventory no longer owns the world Vault view.

**PlayMode**
- `VaultWorldInteractionPlayTests` — validates runtime Vault opening shows the dedicated Vault panel while Backpack remains visible and the close button closes it.
- `InventoryPanelControllerPlayTests` — validates Inventory panel no longer owns the world Vault view.

### Notes
- EditMode, PlayMode, and manual validation passed.
- Manual validation confirmed the dedicated Vault panel, Backpack side-by-side visibility, and X close button work in game.

## 2026-07-10 - codex-shop-purchasing

### Summary
- Added fixed-price Shop purchasing for Sword, Iron Club, and Health Potion.
- Routed weapon purchases to Backpack and Health Potion purchases to the active potion inventory.
- Wired Shop Buy buttons to existing gold spending with success and failure feedback.

### New or Updated Tests
**EditMode**
- `CastleShopCatalogTests` — validates fixed Shop prices for Sword, Iron Club, and Health Potion.
- `CastleShopPurchaseServiceTests` — validates purchase success, access denial, insufficient gold, invalid offers, full inventory, and item routing.
- `InventoryPanelControllerTests` — validates Buy affordance rendering, successful purchase feedback, and insufficient-gold feedback.

**PlayMode**
- `InventoryPanelControllerPlayTests` — validates runtime Shop offer price rendering, wave-start close behavior, and a buy flow that spends gold and adds a Backpack item.

### Notes
- EditMode, PlayMode, and manual validation passed.
- Manual validation confirmed purchasing works in game.

## 2026-07-10 - feat-p4-static-shop-catalog

### Summary
- Added a static castle shop catalog.
- Limited the initial Shop offers to Sword, Iron Club, and Health Potion.
- Updated the Shop tab to render catalog offers instead of placeholder supply rows.

### New or Updated Tests
**EditMode**
- `CastleShopCatalogTests` — validates the default catalog contains only Sword, Iron Club, and Health Potion.
- `InventoryPanelControllerTests` — validates the allowed Shop tab renders the approved catalog offers and excludes old placeholder rows.

**PlayMode**
- `InventoryPanelControllerPlayTests` — validates the runtime Shop smoke renders the approved catalog offers.

### Notes
- EditMode, PlayMode, and manual validation passed.
- Manual validation confirmed Shop renders Sword, Iron Club, and Health Potion only.

## 2026-07-10 - feat-p4-castle-shop-foundation

### Summary
- Added castle shop access policy for castle-region plus pre-wave gating.
- Made the Inventory panel Shop tab render blocked or prototype static shop rows based on access.
- Auto-closes an active Shop panel when the player exits the castle region or the wave phase changes to active.
- Stabilized Shop EditMode tests by using an editor-only castle-region test hook instead of private trigger message dispatch.

### New or Updated Tests
**EditMode**
- `CastleShopAccessPolicyTests` — validates shop access requires an available castle tracker, player inside castle, and pre-wave phase.
- `InventoryPanelControllerTests` — validates blocked Shop state, prototype Shop rows, and Shop auto-close on castle exit or wave start.

**PlayMode**
- `InventoryPanelControllerPlayTests` — smoke-validates Shop rows inside the castle and panel close on wave start.

### Notes
- EditMode, PlayMode, and manual validation passed.
- Manual validation confirmed Shop opens between waves only and shows a blocked message when unavailable.

## 2026-07-07 - feat-p4-castle-vault-world-interaction

### Summary
- Added world-gated Castle Vault interaction policy for range plus between-wave access.
- Added Vault outline state handling and a Vault prefab contract using the provided sprites.
- Replaced the Inventory panel Vault tab with an inert Shop tab and moved Vault viewing behind world interaction.
- Replaced Vault art with the larger 192px sprites and expanded the solid/interaction hitboxes to match the visible body.
- Added a top-center Start Wave HUD button and removed next-wave behavior from the upgrade menu close button.
- Changed Vault outlining from a scaled duplicate sprite to thin offset edge renderers.
- Moved mobile Vault hold targeting to the larger interaction trigger with explicit camera hit testing.
- Reduced the Vault solid blocker to the central body with rounded corners to prevent movement snagging while approaching it.
- Added overlap polling for Vault range detection so outline and interaction do not depend only on trigger callbacks.
- Synced the Vault interaction phase tracker into the inventory panel on open attempts so between-wave access cannot be denied by stale panel phase state.
- Restored full-opacity white/red Vault outline edge colors for clearer accessible/blocked feedback.
- Hardened Vault runtime reference discovery so scene instances can recover the active wave runner phase and sibling outline presenter.
- Increased the Vault outline offset to two pixels so the accessible white outline remains visible against the pale Vault sprite.
- Replaced shifted duplicate Vault outline rendering with a border-only sprite so accessible/blocked states render as a clean white/red rim.
- Added pointer fallback for Vault hold interaction so mobile/remote input paths that do not expose `Touchscreen.current` can still open the Vault.
- Stopped Vault open attempts from re-polling range during the input frame, preventing a visibly interactive Vault from being denied by a transient physics overlap miss.
- Wired the MainPrototype Vault instance directly to the scene InventoryPanelController and EnemySpawnerRunner so open attempts do not depend on runtime object search.
- Preserved explicitly assigned Vault phase trackers so tests and scene wiring cannot be overwritten by an ambient discovered runner in a different phase.
- Raised the Vault foundation sorting order above floor tilemaps while keeping it below player, enemies, and items.
- Added source-aware inventory context menus so Backpack and Vault actions can refresh without closing while the selected item still exists.
- Added Vault item actions for moving items to Backpack and equipping Vault weapons into active slots, returning displaced weapons to the Vault.
- Reduced the Vault solid blocker to avoid trapping the player against the Vault body while keeping the interaction trigger large.

### New or Updated Tests
**EditMode**
- `VaultInteractionPolicyTests` - validates range and wave-phase Vault access plus outline state selection.
- `VaultOutlinePresenterTests` - validates white/red/hidden outline rendering states and single border-sprite presentation.
- `VaultWorldInteractionTests` - validates world interaction opens Vault only in range and between waves, including overlap-polled range detection, current range-state opening, panel phase sync, discovered runner phase, explicit phase preservation, sibling outline lookup, and pointer fallback source contract.
- `VaultPrefabContractTests` - validates Vault prefab tag/layer, rounded blocking collider, foundation sorting above floor and below actors/items, trigger, outline components, mobile touch target, MainPrototype scene references, and 192px sprite import settings including the border-only outline sprite.
- `BackpackDropDirectionResolverTests` - guards the existing visual-forward drop convention.
- `InventoryContextMenuControllerTests` - validates source-aware Backpack/Vault menu actions, Vault-to-Backpack moves, and Vault weapon equip displacement.
- `InventoryPanelControllerTests` - validates world-open Vault rows, Vault context actions, context menu persistence across refresh while an item remains, and inert Shop tab behavior.
- `NextWaveHudButtonTests` - validates top-center runtime button placement, pre-wave visibility, and explicit wave start behavior.
- `TouchUIBindingsTests` - validates the upgrade menu close button closes without starting the next wave.
- `UpgradeMenuControllerTests` - validates upgrade menu close no longer starts the next wave.

**PlayMode**
- `VaultWorldInteractionPlayTests` - smoke-validates runtime world interaction opening the Vault panel.
- `InventoryPanelControllerPlayTests` - updates mid-wave Vault denial coverage for world-open flow.

### Notes
- Local `ci/run-editmode.ps1` validation was blocked by a PowerShell parse error in the existing script.
- Direct Unity 2022.3.62f2 EditMode validation was attempted with the CI entrypoint, but Unity hit the project-already-open crash path before NUnit XML was produced.
- Direct Unity Roslyn compile passes for `_Project.Gameplay` and `_Project.Tests.EditMode`; only the existing unused-field warning in `PlayerFacingPolicyResolver` remains.

## 2026-07-07 - feat-p4-backpack-context-actions

### Summary
- Added Backpack row context actions for weapon inventory flow.
- Added right-click and long-press row triggers that open Drop / Equip actions.
- Made each Backpack item row a full-width button that opens the context menu on click/tap.
- Added Equip slot choices for Main and Secondary active weapon slots.
- Added drop-to-world behavior that removes one Backpack weapon and spawns a pickup near the player.
- Fixed repeated Backpack weapon swaps after panel refresh by immediately deactivating stale runtime UI rows/menu buttons before deferred destruction.
- Updated dropped weapon behavior to slide farther forward with slight scatter using `LootSpillMotion` and block pickup for 5 seconds.
- Closed the open item context menu when Backpack rows refresh so round-end Backpack clearing cannot strand a stale menu.

### New or Updated Tests
**EditMode**
- `InventoryStateTests` - validates direct active weapon slot replacement.
- `BackpackWeaponEquipControllerTests` - validates Backpack weapon equip and displaced weapon return behavior.
- `BackpackWeaponEquipControllerTests` - validates repeated Backpack-to-active weapon swaps remain allowed.
- `BackpackItemDropControllerTests` - validates Backpack weapon drop spawning, outward slide motion, pickup cooldown blocking, and failure without mutation for unmapped ids.
- `InventoryContextMenuControllerTests` - validates Equip transforming into Main / Secondary and Main slot equip action.
- `InventoryPanelControllerTests` - validates button click and right-click opening Drop / Equip for weapon Backpack rows, repeated context-menu swaps after refresh, and closing stale menus when Backpack contents clear.

**PlayMode**
- `InventoryPanelControllerPlayTests` - smoke-validates Backpack context menu equip into the main weapon slot.

### Notes
- Local EditMode execution was attempted through the Unity CI entrypoint, but Unity exited through the project-already-open crash path and produced no NUnit XML.
- `git diff --check` passed.

## 2026-07-05 - issue-209-prototype-weapon-variety

### Summary
- Added iron club, club, and rusty dagger prototype weapon definitions using clean project-convention PNG sprites.
- Added basic weapon pickup prefabs and pickup visual sync from assigned item icons.
- Replaced the initial generated weapon art with hard-alpha pixel PNG source files.
- Expanded the basic weapon loot table and resolver wiring for prototype weapon variety.
- Fixed the player prefab resolver so equipped prototype weapons resolve stats and hand sprites.
- Wired PlayerWeaponController to the player-local weapon resolver to avoid resolver lookup ambiguity.
- Restored CastleFloorTilemap to the built-in sprite material after an unintended material override hid the floor.

### New or Updated Tests
**EditMode**
- ItemPickupVisualTests - pickup visuals render from assigned ItemDefinition icons.
- WeaponVarietyAssetTests - prototype weapon stats, prefabs, loot table entries, and sprite asset identity match the requested contracts.
- PrefabSmokeTests - player prefab resolves sword, iron club, club, and rusty dagger definitions from its local resolver.
- PickupMagnetPrefabContractTests - new weapon pickup prefabs keep magnet motion wiring.

**PlayMode**
- N/A - asset and prefab contract coverage only.

### Notes
- EditMode rerun after the resolver prefab fix was blocked because the Unity project was already open in another instance.
- Previous EditMode run before this resolver fix passed locally: 616 passed, 0 failed.
- PlayMode not required for this data/prefab slice.

## 2026-07-01 - feat(ui): inventory panel tabs

### Summary
- Added a display-only Inventory panel opened from a top-left Bag button.
- Added Backpack and Vault tabs with Backpack available mid-wave and Vault locked during waves.
- Anchored the new Bag button and Player health bar to the top-left HUD area for responsive placement.

### New or Updated Tests
**EditMode**
- `InventoryPanelControllerTests` - validates Backpack default/open behavior, Backpack and Vault row rendering, mid-wave Vault locking, change-event refresh, and top-left button anchoring.

**PlayMode**
- `InventoryPanelControllerPlayTests` - smoke-validates opening the Backpack panel and locking Vault access mid-wave.

### Notes
- Local Unity test execution was not run because the configured Unity editor path is missing and no Unity executable is available on PATH in this shell.

## 2026-07-01 - feat(inventory): transfer Backpack to Castle Vault

### Summary
- Added wave-end Backpack transfer into the persistent Castle Inventory vault.
- Cleared Backpack contents after successful transfer to keep it mid-wave-only storage.
- Wired the Player prefab with Castle Inventory and Backpack transfer components.

### New or Updated Tests
**EditMode**
- `BackpackVaultTransferTests` - validates transfer, Backpack clearing, empty no-op behavior, repeated transfer safety, active inventory preservation, and source configuration.
- `PrefabSmokeTests` - validates the Player prefab includes Backpack-to-vault transfer wiring.

**PlayMode**
- `BackpackVaultTransferPlayTests` - validates the wave-end event hook transfers Backpack contents into the Castle Vault.

### Notes
- Transfer listens to `EnemySpawnerRunner.OnWaveEnded` when a wave runner is present.

## 2026-07-01 - feat(inventory): add Backpack mid-wave carry

### Summary
- Added a temporary Backpack inventory for mid-wave overflow items.
- Routed overflow weapon pickups to Backpack when active weapon slots are full.
- Kept pickup magnet eligibility aligned with actual pickup eligibility so uncollectable items do not pull.

### New or Updated Tests
**EditMode**
- `BackpackInventoryStateTests` — validates capacity, valid adds, rejected inputs, removals, clear behavior, change events, sorted entries, and snapshot safety.
- `BackpackInventoryStateComponentTests` — validates stable component access and authored capacity.
- `ItemPickupTests` — validates active weapon slot priority, overflow weapon pickup into Backpack, and rejection when Backpack is full.
- `ItemPickupComponentTests` — validates component pickup consumption into Backpack and rejection when active inventory and Backpack are full.
- `PickupMagnetMotionTests` — validates overflow weapons attract only when Backpack can accept them.
- `PrefabSmokeTests` — validates the Player prefab includes authored Backpack inventory capacity.

**PlayMode**
- `PickupMagnetSweepPlayTests` — validates an overflow weapon pickup is collected into Backpack when active weapon slots are full.

### Notes
- Potion stack limits remain unchanged and do not overflow to Backpack in this slice.

## 2026-07-01 - feat(inventory): add Castle Inventory persistent vault

### Summary
- Added a separate Castle Inventory vault state for persistent count-based item storage.
- Added a lightweight runtime component wrapper without changing active player inventory behavior.
- Covered valid adds, rejected inputs, removals, event emission, sorted entries, and snapshot safety.

### New or Updated Tests
**EditMode**
- `CastleInventoryStateTests` — validates vault item counts, invalid input rejection, removal semantics, change events, sorted entries, and snapshot safety.
- `CastleInventoryStateComponentTests` — validates stable component access to the vault state.

**PlayMode**
- N/A — data-model slice only; no scene or prefab runtime path changed.

### Notes
- Active `InventoryState` combat inventory remains unchanged.

## 2026-06-26 - fix(barrier): allow repair below max health with cooldown

### Summary
- Added damaged-barrier repair coverage so barriers below max health are repairable before breaking.
- Added player repair cooldown coverage to prevent repeated repair attempts until the cooldown expires.
- Routed repair cooldown tuning through the player balance table and balance applier.

### New or Updated Tests
**EditMode**
- `BarrierHealthTests` - validates damaged repair, full-health no-op repair, and repaired event behavior.
- `PlayerRepairControllerTests` - validates repair sensor detection, repair cooldown start, full-health no-op, and cooldown expiry.
- `PlayerBalanceTableTests` - validates repair cooldown defaults, clamping, and project asset tuning.
- `PlayerBalanceApplierTests` - validates repair cooldown application and missing-table preservation.
- `TouchRepairButtonTests` - validates repair visibility for damaged barriers instead of broken-only barriers.
- `PrefabSmokeTests` - validates the authored Player prefab repair cooldown.

**PlayMode**
- `BarrierRepairOverlapIntegrationPlayTests` - validates overlap resolution still runs from a damaged repair flow.

### Notes
- N/A

## 2026-06-21 - feat(loot): add magnetic pickup attraction

### Summary
- Added wall-agnostic pickup attraction with a moderate in-wave radius and faster extended sweep between waves.
- Routed standard and sweep range/speed tuning through the shared economy balance table.
- Preserved spill motion, pickup delay, inventory eligibility, and existing collection behavior while removing recurring eligibility allocations.

### New or Updated Tests
**EditMode**
- `PickupMagnetFieldTests` - validates standard and sweep profiles, wave transitions, range checks, and normalized tuning.
- `PickupMagnetMotionTests` - validates wall-agnostic attraction, spill coordination, and full weapon inventory regression behavior.
- `PickupMagnetPrefabContractTests` - validates player balance configuration and magnet motion on gold, potion, and weapon prefabs.
- `ItemPickupComponentTests` - validates allocation-free cached eligibility, cache invalidation, pickup consumption, full inventory, and delay behavior.

**PlayMode**
- `PickupMagnetSweepPlayTests` - validates wave-end collection of distant gold through a wall into player inventory.

### Notes
- Unity assemblies compiled successfully; allocation and magnet test execution awaits the next Test Runner pass.

## 2026-06-20 - fix(visual): preserve tower and projectile render order

### Summary
- Rendered Tower platform and top visuals above barrier and castle wall stonework.
- Kept tower-fired arrows above Tower visuals until they clear the launch area, then moved them below Enemy sprites during flight.
- Disabled launch-distance updates after the one-time sorting transition and for non-Tower projectiles.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - validates Tower platform and top sorting orders.
- `TowerAttackControllerTests` - validates tower-fired arrows begin above Tower visuals.
- `ProjectileArrowPrefabContractTests` - validates flight ordering below enemies and the one-way Tower launch transition.

**PlayMode**
- `TowerSpawnInitPlayTests` - validates tower-fired arrows return to flight order after clearing the Tower.

### Notes
- Gameplay, EditMode, and PlayMode assemblies compile successfully; full Unity test-runner validation remains required.

## 2026-06-20 - fix(barrier): preserve gate baseline and wall occlusion

### Summary
- Rendered Player and Enemy sprites below barrier Wall/Arch layers and the castle wall tilemap.
- Kept pickup sprites visible above barrier and castle wall stonework.
- Prevented repeated hits and repair from leaving the Gate shake target offset from its authored position.

### New or Updated Tests
**EditMode**
- `BarrierPrefabVisualContractTests` - validates Player/Enemy wall occlusion and pickup visibility above stonework.
- `CastleWallTilemapColliderContractTests` - validates castle walls render above Player and Enemy prefabs.
- `BarrierHealthTests` - verifies repair raises the Gate reset notification.

**PlayMode**
- `BarrierHitShakeVisualSegmentPlayTests` - verifies repeated hits and repair restore the stable Gate baseline.
- `CastleTilemapRuntimeContractsPlayTests` - validates runtime castle wall sorting order.

### Notes
- Unity rerun was blocked by the managed licensing/escalation wrapper after the red sorting-contract run; final EditMode and PlayMode reruns remain required.

## 2026-06-20 - fix(barrier): isolate damage shake to visual gate segment

### Summary
- Split each directional barrier visual into aligned Ground, Gate, Wall, and Arch render layers.
- Isolated hit shake and broken-state visibility to the collider-free Gate visual while root physics remains stationary.
- Ordered barrier and enemy renderers as Ground, Gate, Wall, Enemy, then Arch.

### New or Updated Tests
**EditMode**
- `BarrierPrefabVisualContractTests` - validates layered sprite assignments, hierarchy, sorting, physics isolation, and enemy interleaving.
- `BarrierVisualBindingTests` - validates directional sprite-set selection for layered barrier visuals.
- `BarrierHitShakeTests` - validates the configured Gate shake target remains separate from the barrier root.
- `BarrierHealthTests` - verifies breaking a layered barrier disables only the Gate renderer.
- `MainPrototypeBarrierAssemblyIntegrationTests` - validates generated barriers expose four assigned visual layers.

**PlayMode**
- `BarrierHitShakeVisualSegmentPlayTests` - verifies Gate shake does not move the barrier root or collider and restores its baseline.
- `CastleTilemapRuntimeContractsPlayTests` - validates generated runtime barriers use four assigned child renderers.

### Notes
- Full EditMode and PlayMode suites passed in Unity 2022.3.62f2.

## 2026-06-13 - fix(defense): skip pulse knockback while rooted

### Summary
- Skipped barrier pulse knockback application for enemies currently held by root effects.
- Preserved barrier pulse knockback after a rooted enemy is released while the pulse remains active.
- Added regression coverage for trap-rooted enemies interacting with barrier pulse knockback.

### New or Updated Tests
**EditMode**
- `BarrierPulseEmitterTests` - verifies rooted enemies receive no barrier pulse knockback until root ends.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user validation.

## 2026-06-12 - fix(defense): catch released enemies on armed traps

### Summary
- Routed Bear Trap enter and stay trigger checks through the same guarded activation path.
- Allowed released enemies still overlapping an armed trap to be caught after root expires.
- Preserved the rule that currently rooted enemies cannot consume additional traps.

### New or Updated Tests
**EditMode**
- `BearTrapTriggerTests` - verifies trigger stay ignores rooted enemies, then catches the same enemy after root release while overlapping another armed trap.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-06-12 - fix(visual): use bear trap sprite for placement preview

### Summary
- Updated placement preview sprite resolution to prefer the selected Bear Trap prefab open sprite.
- Preserved placeholder preview fallback for placeables without authored sprite art.
- Added regression coverage for Bear Trap ghost preview art selection.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies placement preview uses the selected Bear Trap open sprite before placeholder art.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-06-12 - feat(visual): add bear trap animation states

### Summary
- Added the authored Bear Trap PNG sprite sheet under project art assets.
- Imported the sheet as open, close, and closed sprite frames.
- Wired the Bear Trap prefab visual state to play the close frame animation and remain closed when spent.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies the authored Bear Trap sprite sheet, frame names, prefab sprite references, and three-frame close animation contract.

**PlayMode**
- N/A - N/A

### Notes
- Local Unity validation was not rerun in this shell because batchmode was blocked by Unity licensing IPC timeout earlier in the session.

## 2026-06-12 - test(defense): stabilize trap occupancy release test

### Summary
- Added an explicit idempotent release method to placed-object occupancy leases.
- Updated the trap replacement regression to release the lease deterministically in EditMode.
- Kept OnDestroy release behavior intact for runtime trap cleanup.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies placed traps carry an occupancy lease and release their cell before replacement.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-06-12 - fix(defense): release deleted trap occupancy

### Summary
- Added occupancy release support to the castle placement occupancy map.
- Attached a placement occupancy lease to placed objects so destroyed traps free their grid cell.
- Added regression coverage for replacing a trap after its placed instance is destroyed.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies destroyed placed traps release their occupied cell for replacement.

**PlayMode**
- N/A - N/A

### Notes
- Local Unity validation was not rerun in this shell because batchmode was blocked by Unity licensing IPC timeout earlier in the session.

## 2026-06-11 - fix(defense): lock trapped enemies to trap tile

### Summary
- Locked trapped enemies to the triggering Bear Trap position for the hold duration.
- Prevented already-rooted enemies from triggering additional Bear Traps.
- Disabled enemy attack damage while the enemy is rooted by trap behavior.

### New or Updated Tests
**EditMode**
- `BearTrapTriggerTests` - verifies trap-position locking, no chained trap activation by rooted enemies, and independent activation by other enemies.
- `EnemyAttackTests` - verifies rooted enemies do not deal attack damage.

**PlayMode**
- N/A - N/A

### Notes
- Local Unity validation was not rerun in this shell because batchmode was blocked by Unity licensing IPC timeout earlier in the session.

## 2026-06-11 - fix(defense): delete expired bear traps

### Summary
- Changed Bear Trap wave lifetime default to delete expired traps at wave end.
- Lowered Bear Trap visual sorting so enemies render above traps.
- Added contract coverage for delete-after-wave behavior and trap render order.

### New or Updated Tests
**EditMode**
- `BearTrapTriggerTests` - verifies default disappear policy deletes the trap after wave lifetime while reset policy remains supported.
- `BearTrapPlacementPrototypeTests` - verifies Bear Trap prefab deletes expired traps and renders below enemies.

**PlayMode**
- N/A - N/A

### Notes
- Local Unity validation was not rerun in this shell because batchmode was blocked by Unity licensing IPC timeout earlier in the session.

## 2026-06-11 - feat(defense): add bear trap trigger behavior

### Summary
- Added Bear Trap runtime trigger behavior for one-enemy activation.
- Added tunable damage, hold duration, wave lifetime, and wave-end reset/disappear policy defaults.
- Added enemy root receiver support and a movement regression guard for rooted enemies.

### New or Updated Tests
**EditMode**
- `BearTrapTriggerTests` - verifies default tuning, one-enemy damage/root/spend behavior, spent-trap ignore behavior, wave-end reset, root release timing, and rooted enemy movement guard.
- `BearTrapPlacementPrototypeTests` - verifies Bear Trap prefab runtime trigger wiring.

**PlayMode**
- N/A - N/A

### Notes
- Local Unity EditMode run was blocked by Unity licensing IPC timeout before NUnit XML was produced.

## 2026-06-08 - feat(defense): validate trap placement surface

### Summary
- Resolved Bear Trap placement surface from the castle region collider instead of assuming every cursor cell is outside ground.
- Rejected locked trap placement inside the castle region and on wall/barrier blockers while keeping outside-ground placement valid.
- Wired MainPrototype placement validation to the existing CastleRegion collider.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies castle-region surface resolution, inside-castle rejection, wall/barrier blocker rejection, outside-ground acceptance, and MainPrototype validation wiring.

**PlayMode**
- N/A - N/A

### Notes
- Local batchmode run was blocked because the project was already open in another Unity instance; awaiting validation.

## 2026-06-08 - feat(defense): add confirm cancel placement loop

### Summary
- Added locked-target Bear Trap placement with Confirm and Cancel controls.
- Kept placement mode active after each confirmed trap so another trap can be placed.
- Reopened the upgrade menu on the Defense tab when placement is canceled, without leaving touch or PC attack stuck active.
- Added player attack cleanup that clears held fire, resets active attack loops, and syncs attack presentation without locking movement.
- Limited placement pointer blocking to Confirm/Cancel controls so full-screen touch zones do not hide the preview.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies locked target confirmation, repeat placement, occupied-cell rejection, cancel callback behavior, touch/PC attack release on cancel, and no global UI hit-test blocking for preview.
- `PlayerAttackInputTests` - verifies player attack cleanup clears held fire and active attack loop state.
- `UpgradeMenuControllerTests` - verifies hiding for placement does not start the wave and can reopen the menu.

**PlayMode**
- N/A - N/A

### Notes
- Local batchmode run was blocked because the project was already open in another Unity instance; awaiting validation.

## 2026-06-08 - feat(defense): move trap placement into upgrade flow

### Summary
- Moved Bear Trap placement entry into the Defense tab of the upgrade menu.
- Removed standalone Bear Trap button creation from the placement controller.
- Added a menu hide path that starts placement without starting the next wave.

### New or Updated Tests
**EditMode**
- `UpgradeMenuListViewTowerRowsTests` - verifies the Defense tab renders Bear Trap and delegates placement to the world placement controller.
- `BearTrapPlacementPrototypeTests` - verifies the standalone Bear Trap button path is no longer present.

**PlayMode**
- N/A - N/A

### Notes
- Local batchmode run was blocked because the project was already open in another Unity instance; awaiting validation.

## 2026-06-08 - feat(ui): add castle and defense upgrade tabs

### Summary
- Added Castle and Defense tabs to the upgrade menu while keeping the same menu frame.
- Moved barrier upgrade rows under Castle and tower build/upgrade rows under Defense.
- Enlarged per-tab row content and extracted tab strip behavior away from row rendering.

### New or Updated Tests
**EditMode**
- `UpgradeMenuListViewTowerRowsTests` - verifies Castle tab barrier rows, Defense tab tower rows, and existing barrier/tower actions after tab split.

**PlayMode**
- `TowerBuildUpgradeMenuVerticalSlicePlayTests` - switches to the Defense tab before tower build/upgrade vertical-slice assertions.

### Notes
- Local batchmode run was blocked because the project was already open in another Unity instance; awaiting validation.

## 2026-06-08 - feat(defense): add bear trap placement prototype

### Summary
- Added a minimal bear trap placeable definition and prefab using a replaceable placeholder sprite visual.
- Added runtime placement rules for 1x1 outside-ground snapping and occupied-footprint rejection.
- Wired MainPrototype with a prototype bear trap placement controller that creates a simple runtime select button.

### New or Updated Tests
**EditMode**
- `BearTrapPlacementPrototypeTests` - verifies bear trap definition authoring, outside-ground validation, occupied rejection, grid snapping, prefab visual swap contract, and MainPrototype controller wiring.

**PlayMode**
- N/A - N/A

### Notes
- EditMode passing per user validation; local batchmode run was blocked because the project was already open in another Unity instance.

## 2026-06-08 - feat(world): add castle and defense placeable definitions

### Summary
- Added placeable object definitions for authored Castle and Defense placement data.
- Authored current barrier gate and tower placeables as 3x3 footprints.
- Added placement surface authoring while keeping overlap and tower wall-mount rules out of this data-only slice.

### New or Updated Tests
**EditMode**
- `PlaceableObjectDefinitionTests` - verifies required authoring fields, current categories, placement surfaces, explicit footprint dimensions, invalid footprints, and project asset wiring.

**PlayMode**
- N/A - N/A

### Notes
- Awaiting user-run EditMode validation.

## 2026-06-07 - feat(world): add grid footprint placement contract

### Summary
- Added an explicit grid footprint value contract for declared placement dimensions.
- Routed castle placement and occupancy checks through reusable footprint APIs.
- Preserved existing 3x3 barrier placement wrappers while adding 1x1 and declared-footprint coverage.

### New or Updated Tests
**EditMode**
- `CastleModulePlacementRulesTests` - verifies declared footprint cell enumeration, invalid footprint rejection, 1x1 placement, overlap blocking, off-lattice rejection, and existing 3x3 barrier placement behavior.

**PlayMode**
- N/A - N/A

### Notes
- Unity EditMode run attempted on 2026-06-07 but failed before tests due to Unity licensing IPC timeout; no NUnit XML was produced.

## 2026-06-05 - refactor(player): add player baseline tuning table

### Summary
- Added authored player baseline fields to PlayerBalanceTable.
- Added a PlayerBalanceTable project asset and wired it through GameBalanceStation.
- Routed player max HP, move speed, and repair range through a PlayerBalanceApplier while preserving instant full barrier repair.

### New or Updated Tests
**EditMode**
- `PlayerBalanceTableTests` - verifies defaults, clamping, and project asset wiring.
- `PlayerBalanceApplierTests` - verifies baseline application and missing-table fallback behavior.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode tests passed per user on 2026-06-07.

## 2026-06-05 - refactor(loot): weight basic potion drop amounts

### Summary
- Updated LootTable_PotionBasic so successful potion drops usually grant 1 potion.
- Added a lower-weight 2-potion outcome for occasional bonus potion drops.
- Kept enemy loot profile roll counts unchanged so potion drops remain one table result per enemy.

### New or Updated Tests
**EditMode**
- `LootTableRngTests` - verifies PotionBasic asset weights 1 potion at 8 and 2 potions at 2.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-06-05 - refactor(enemy): add enemy stat and reward tuning table

### Summary
- Added authored enemy stat rows through EnemyBalanceTable with the current grunt baseline.
- Added an EnemyLootProfile asset for the current grunt reward package while preserving existing loot table mappings.
- Routed spawned enemies through an EnemyBalanceApplier so stats, XP, and loot mappings resolve from the central GameBalanceStation.

### New or Updated Tests
**EditMode**
- `EnemyBalanceTableTests` - verifies defaults, clamping, lookup behavior, and project asset wiring.
- `EnemyBalanceApplierTests` - verifies stat and reward application plus missing-row fallback behavior.

**PlayMode**
- N/A - N/A

### Notes
- Unity EditMode run attempted on 2026-06-05 but failed before tests due to Unity licensing IPC timeout; no NUnit XML was produced.

## 2026-05-26 - refactor(waves): add wave pacing and difficulty tuning table

### Summary
- Added authored shared wave default fields to WaveBalanceTable.
- Added the WaveBalanceTable project asset and wired it through GameBalanceStation.
- Routed EnemySpawnScheduleAsset wave defaults through the balance table when assigned while preserving fallback behavior.
- Added active generated wave builds so the wave table can define count scaling presets like 5 enemies on wave 1 and 15 on wave 2.
- Wired MainPrototype's EnemySpawnerRunner to the central balance station so active wave builds reach runtime.
- Updated the spawner runner gate so generated wave schedules use the wave runtime even when no authored waves exist.
- Tuned the default generated wave gap to 8 seconds to leave time for post-wave loot collection.

### New or Updated Tests
**EditMode**
- `WaveBalanceTableTests` - verifies defaults, clamping, seed resolution, and project asset wiring.
- `WaveScheduleRuntimeTests` - verifies fallback and generated ramp waves use provided shared defaults, active build enemy count scaling, max count capping, generated-schedule availability, and no-build fallback behavior.
- `EnemySpawnScheduleAssetBalanceTests` - verifies balance-table routing, runner station override behavior, active build count generation, MainPrototype station wiring, and no-table fallback defaults.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode tests passed per user on 2026-05-30.

## 2026-05-26 - refactor(economy): add reward and cost tuning table

### Summary
- Added authored starting currency fields to EconomyBalanceTable.
- Added the EconomyBalanceTable project asset and wired it through GameBalanceStation.
- Routed InventoryStateComponent starting currency through the economy table when assigned.

### New or Updated Tests
**EditMode**
- `EconomyBalanceTableTests` - verifies defaults, clamping, inventory starting currency routing, fallback behavior, and project asset wiring.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode tests passed per user on 2026-05-26.

## 2026-05-26 - fix(loot): clarify reward item handling and enemy drops

### Summary
- Added an explicit GoldDefinition type for currency reward items.
- Updated loot spawn classification so unsupported generic items no longer become gold pickups.
- Migrated the authored Gold_1 reward asset to GoldDefinition while preserving existing loot table references.

### New or Updated Tests
**EditMode**
- `LootSpawnPolicyTests` - verifies weapon, potion, gold, legacy gold, unsupported generic item, and authored gold asset classification.
- `LootDropperTests` - verifies gold splitting uses the explicit gold reward type.

**PlayMode**
- N/A - N/A

### Notes
- EditMode tests passed in Unity editor validation on 2026-05-26.

## 2026-05-25 - refactor(barrier): route barrier tuning through balance tables

### Summary
- Added authored barrier health and upgrade-cost fields to BarrierBalanceTable.
- Routed BarrierUpgradeConfig through GameBalanceStation barrier tables when assigned.
- Added a BarrierBalanceTable asset wired through the central station while preserving current barrier asset tuning.

### New or Updated Tests
**EditMode**
- `BarrierBalanceTableTests` - verifies default table values, clamping, tier formulas, and project asset wiring.
- `BarrierUpgradeTests` - verifies barrier health, upgrade costs, and purchase spending resolve through the assigned balance table.

**PlayMode**
- N/A - N/A

### Notes
- EditMode tests passed in Unity editor validation on 2026-05-25.

## 2026-05-24 - refactor(tower): route tower tuning through balance tables

### Summary
- Added authored tower build, combat, and upgrade-track tuning fields to TowerBalanceTable.
- Mirrored current tower build cost, health, damage, cooldown, range, and base upgrade track defaults.
- Added EditMode coverage for tower table defaults, clamping, track lookup, and resolved base values.
- Routed tower build and upgrade configs through GameBalanceStation tower tables when assigned.
- Added central GameBalanceStation and TowerBalanceTable assets for authored tower tuning.

### New or Updated Tests
**EditMode**
- `TowerBalanceTableTests` - verifies current tower defaults, scalar clamping, track contracts, base resolved values, and project asset wiring.
- `TowerBuildControllerTests` - verifies build config resolves authored values from the station tower table.
- `TowerUpgradeControllerTests` - verifies tower upgrades apply station table tracks to runtime stats and costs.

**PlayMode**
- N/A - N/A

### Notes
- EditMode tests passed in Unity editor validation on 2026-05-25.

## 2026-05-20 - refactor(balance): introduce central tuning station

### Summary
- Added a typed GameBalanceStation ScriptableObject for category balance table references.
- Added empty category table assets for tower, barrier, wave, enemy, player, and economy tuning.
- Added EditMode coverage for assigned references, partial station setup, and ScriptableObject table contracts.

### New or Updated Tests
**EditMode**
- `GameBalanceStationTests` - verifies typed category references, optional missing tables, and ScriptableObject table contracts.

**PlayMode**
- N/A - N/A

### Notes
- EditMode tests passed in Unity editor validation.

## 2026-05-15 - test(tower): cover upgrade flow and scene wiring

### Summary
- Added PlayMode smoke coverage for Tower prefab upgrade controller/config runtime initialization.
- Updated the MainPrototype tower build vertical slice to upgrade a built tower through the menu.
- Kept duplicate-build regression coverage after tower upgrade actions are exposed.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- `TowerSpawnInitPlayTests` - verifies instantiated Tower prefab includes upgrade support and base config values apply.
- `TowerBuildUpgradeMenuVerticalSlicePlayTests` - verifies menu build flow exposes and invokes a built tower damage upgrade.

### Notes
- Not run locally; Unity batchmode could not connect to the local licensing client and produced no NUnit XML.

## 2026-05-15 - feat(ui): expose tower upgrade track actions

### Summary
- Replaced occupied tower plot rows with per-track tower upgrade actions.
- Added compact DMG, RATE, HP, and RNG buttons for supported tower upgrade tracks.
- Refreshed occupied tower details from live tower runtime, attack, and targeting values.

### New or Updated Tests
**EditMode**
- `UpgradeMenuListViewTowerRowsTests` - verifies occupied tower rows expose track buttons and invoke the tower upgrade controller.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity batchmode could not connect to the local licensing client and produced no NUnit XML.

## 2026-05-15 - feat(tower): add per-instance upgrade tracks

### Summary
- Added per-prefab tower upgrade configs with independent damage, fire-rate, health, and range tracks.
- Added per-instance tower upgrade state and controller purchase/application flow.
- Wired the base tower prefab to authored upgrade rules.

### New or Updated Tests
**EditMode**
- `TowerUpgradeControllerTests` - verifies track purchases, formulas, limits, pre-wave gating, feedback, and per-instance divergence.
- `TowerRuntimeContractTests` - verifies the base tower prefab includes upgrade controller/config wiring.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity batchmode could not connect to the local licensing client and produced no NUnit XML.

## 2026-05-15 - refactor(tower): move targeting range to instances

### Summary
- Moved tower min/max targeting range onto TowerTargetingController instance state.
- Kept TowerTargetingProfile focused on shared targeting rules.
- Added regression coverage for towers sharing a profile while using different instance ranges.

### New or Updated Tests
**EditMode**
- `TowerTargetingControllerTests` - verifies instance-owned range, min/max filtering, and shared-profile range independence.
- `TowerRuntimeContractTests` - verifies the base tower prefab serializes valid instance targeting range.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity batchmode could not connect to the local licensing client and produced no NUnit XML.

## 2026-05-10 - feat(ui): add wave count HUD indicator

### Summary
- Added a focused WaveCountHud binder for displaying the current wave index.
- Wired the HUD to initialize from IWaveIndexProvider and refresh from EnemySpawnerRunner wave-start events.
- Added the MainPrototype wave counter HUD beside the potion slot using the pixel frame, subtle dark backing, and BoldPixels font.

### New or Updated Tests
**EditMode**
- `WaveCountHudTests` - verifies provider initialization, wave-start updates, missing-provider fallback, and MainPrototype HUD wiring.

**PlayMode**
- `WaveCountHudPlayTests` - verifies the HUD refreshes when the runner starts a new wave.

### Notes
- N/A

## 2026-05-10 - fix(projectile): prevent lingering arrow double hits

### Summary
- Guarded projectile trigger handling after impact so lingering arrows cannot hit again.
- Preserved arrow linger and embed visuals without changing launch or damage contracts.
- Added regression coverage for queued trigger callbacks after impact.

### New or Updated Tests
**EditMode**
- `ProjectileRuntimeTests` - verifies impacted projectiles ignore later trigger callbacks without damage or feedback.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; CI should be rerun after runner Unity account reactivation.

## 2026-05-06 - feat(weapon): add reusable crossbow fire animation

### Summary
- Moved the crossbow fire sheet into shared weapon art and sliced it into six 64x64 frames.
- Added a reusable sprite-frame weapon fire animation player with cooldown-scaled playback speed.
- Wired the base tower to trigger the shared crossbow fire animation from TowerAttackController.Fired.

### New or Updated Tests
**EditMode**
- `WeaponFireAnimationPlayerTests` - verifies cooldown-based animation playback speed scaling and clamps.
- `TowerRuntimeContractTests` - verifies Tower prefab crossbow fire animation wiring and six assigned frames.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - fix(projectile): tune arrow embed distance

### Summary
- Increased Projectile_Arrow impact embed distance so hits visibly connect with enemies.
- Kept the existing arrow impact linger and shared enemy hit flash behavior.
- Updated prefab contract coverage to protect the tuned embed threshold.

### New or Updated Tests
**EditMode**
- `ProjectileArrowPrefabContractTests` - verifies Projectile_Arrow has at least 0.45 world units of impact embed distance.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - fix(projectile): embed arrows on impact

### Summary
- Added opt-in projectile impact embed distance so arrows nudge forward when they hit.
- Increased Projectile_Arrow impact linger so enemy hits remain readable.
- Kept projectile damage and hit flash behavior unchanged.

### New or Updated Tests
**EditMode**
- `ProjectileRuntimeTests` - verifies impact embed moves a projectile forward along its launch direction.
- `ProjectileArrowPrefabContractTests` - verifies Projectile_Arrow has nonzero impact embed and linger tuning.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - fix(projectile): flash enemies on arrow hit

### Summary
- Reused the existing PlayerHitEnemy feedback cue when projectiles damage enemies.
- Wired Projectile_Arrow to the shared enemy hit flash feedback channel.
- Added a short Projectile_Arrow impact linger so hits read more clearly.

### New or Updated Tests
**EditMode**
- `ProjectileRuntimeTests` - verifies projectile hits damage a target and raise the shared PlayerHitEnemy feedback cue.
- `ProjectileArrowPrefabContractTests` - verifies Projectile_Arrow is wired to enemy hit flash feedback and has a short impact linger.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - fix(projectile): render arrows above tower

### Summary
- Raised the arrow projectile sorting order so fired arrows render above the crossbow tower top.
- Preserved the tower foundation and crossbow sorting order from the base tower visual pass.
- Added prefab contract coverage for arrow projectile render layering.

### New or Updated Tests
**EditMode**
- `ProjectileArrowPrefabContractTests` - verifies `Projectile_Arrow` renders above the base tower crossbow top.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - fix(tower): render foundation above wall

### Summary
- Raised the base tower foundation sorting order so it renders on top of the castle wall.
- Raised the crossbow tower top sorting order so it remains above the foundation baseplate.
- Updated prefab contract coverage to protect the foundation and tower top layering.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies the Tower foundation renders above the barrier wall baseline and the arrow top renders above the foundation.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-03 - feat(tower): assign base tower sprites

### Summary
- Assigned the base tower prefab to the authored arrow tower top sprite.
- Assigned the base tower prefab to the authored tower foundation sprite.
- Added prefab contract coverage for the approved base tower sprites and aligned fire point.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies the Tower prefab uses `Tower_Arrow`, uses `Tower_Foundation`, rotates the arrow art to local forward, and keeps FirePoint forward on the aim axis.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; Unity EditMode tests should be run in the editor.

## 2026-05-02 - fix(tower): align projectile spawn with aim

### Summary
- Added one-shot projectile rotation so arrows visually follow their launch direction.
- Added a FirePoint under the tower AimPivot so projectile spawn position follows tower aim.
- Added a -45 degree projectile visual offset for the diagonal arrow sprite.

### New or Updated Tests
**EditMode**
- `TowerAttackControllerTests` - verifies projectile rotation aligns to launch direction with visual offset.
- `TowerRuntimeContractTests` - verifies FirePoint parenting, attack fire point assignment, and arrow visual offset.

**PlayMode**
- N/A - N/A

### Notes
- Not run locally; user will run tests manually in Unity and CI before merge.

## 2026-05-02 - feat(tower): wire projectile attack prefab

### Summary
- Wired the base Tower prefab with the tested tower attack controller.
- Assigned the reusable arrow projectile prefab, AimPivot fire point, per-tower attack stats, and Enemies target mask.
- Added prefab contract coverage for base arrow tower attack wiring.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies the Tower prefab serializes attack controller, targeting reference, projectile prefab, fire point, attack stats, and Enemies target mask.

**PlayMode**
- N/A - N/A

### Notes
- EditMode passed per user in Unity.
- Manual play validated towers fire projectiles and damage enemies; projectile spawn/aim alignment remains a follow-up fix.

## 2026-05-02 - feat(tower): add projectile attack controller

### Summary
- Added a tower attack controller that fires reusable projectiles at the current tower target.
- Kept attack stats on the tower instance for per-tower damage, cooldown, projectile speed, lifetime, and target layer tuning.
- Added a lightweight fire event for future presentation hooks.

### New or Updated Tests
**EditMode**
- `TowerAttackControllerTests` - verifies no-target behavior, valid target firing, cooldown gating, and projectile launch values.

**PlayMode**
- N/A - N/A

### Notes
- EditMode passed per user in Unity.

## 2026-05-02 - feat(projectile): add reusable projectile runtime

### Summary
- Added a source-agnostic projectile runtime and launch context.
- Created the `Projectile_Arrow` prefab from the imported arrow sprite.
- Added a focused prefab contract test for the reusable projectile setup.
- Updated the arrow projectile contract with a kinematic Rigidbody2D and polygon trigger collider.

### New or Updated Tests
**EditMode**
- `ProjectileArrowPrefabContractTests` - verifies the arrow projectile prefab has runtime, polygon trigger collider, kinematic Rigidbody2D, and sprite wiring.

**PlayMode**
- N/A - N/A

### Notes
- EditMode passed per user in Unity.

## 2026-05-02 - feat(tower): return aim to idle

### Summary
- Added optional idle aim return so towers rotate back to their forward rest angle when no valid target exists.
- Wired the base Tower prefab to return to forward aim when its target is lost, destroyed, or no longer valid.
- Kept idle return visual-only and bypassed whenever a valid current target exists.

### New or Updated Tests
**EditMode**
- `TowerAimControllerTests` - verifies idle return, disabled idle return, destroyed-target return, and valid-target priority over idle return.
- `TowerRuntimeContractTests` - verifies the Tower prefab serializes idle aim return settings for the base arrow tower.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user before commit.

## 2026-05-02 - feat(tower): filter inside castle targets

### Summary
- Updated tower targeting so enemies marked inside the castle region are ignored.
- Kept enemies without region state targetable for simple tests and future non-enemy target dummies.
- Added regression coverage for selecting the next outside enemy and clearing a target that enters the castle.

### New or Updated Tests
**EditMode**
- `TowerTargetingControllerTests` - verifies inside-castle enemies are ignored, outside enemies remain targetable, and current targets clear after entering the castle.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user before commit.

## 2026-05-01 - feat(tower): add optional aim tracking

### Summary
- Added an optional tower aim controller that rotates a configured aim pivot toward the acquired target.
- Wired the base Tower prefab as the arrow tower with aiming enabled by default.
- Added coverage for enabled aim, disabled aim, moving target tracking, no-target safety, smooth rotation, and prefab aim wiring.

### New or Updated Tests
**EditMode**
- `TowerAimControllerTests` - verifies aim rotation, disabled aim behavior, no-target safety, and smooth rotate-toward behavior.
- `TowerRuntimeContractTests` - verifies the Tower prefab serializes the base arrow tower aim contract.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user before commit.

## 2026-05-01 - feat(tower): wire targeting prefab contract

### Summary
- Added a base tower targeting profile asset for the default tower prefab.
- Wired `Tower.prefab` with `TowerTargetingController` and the base targeting profile.
- Added prefab contract coverage for targeting profile assignment, range settings, scan interval, nearest selection, and Enemies layer targeting.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies the Tower prefab serializes the base targeting controller and profile contract.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user before commit.

## 2026-04-30 - feat(tower): targeting acquisition contract

### Summary
- Added a tower targeting profile contract for prefab-specific min range, max range, scan interval, target layers, and nearest/farthest selection.
- Added a tower targeting controller that acquires targets with a reusable non-alloc 2D physics buffer.
- Covered mortar-style dead zones, oil-style close range, nearest targeting, farthest targeting, and target clearing behavior.

### New or Updated Tests
**EditMode**
- `TowerTargetingControllerTests` - verifies no-target, min/max range filtering, nearest/farthest selection, and current target clearing.

**PlayMode**
- N/A - N/A

### Notes
- EditMode and PlayMode passed per user before commit.

## 2026-04-30 - fix(tower): allow zero-cost builds

### Summary
- Fixed tower build orchestration so `BuildCost` values of `0` skip the spend call instead of being rejected as insufficient gold.
- Kept normal positive-cost spending and rollback behavior unchanged.
- Added regression coverage for successful zero-cost tower builds with no gold.

### New or Updated Tests
**EditMode**
- `TowerBuildControllerTests` - verifies zero-cost tower builds succeed without changing gold.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-04-29 - test(playmode): tower build vertical slice

### Summary
- Added a MainPrototype PlayMode smoke for the real between-wave upgrade menu tower build path.
- Verified a menu Build action spends gold once, spawns the configured Tower prefab, and assigns the spawned runtime to a barrier tower plot.
- Verified occupied plot rows stay visible but disabled and duplicate build attempts do not spend or spawn again.

### New or Updated Tests
**EditMode**
- N/A - N/A

**PlayMode**
- `TowerBuildUpgradeMenuVerticalSlicePlayTests` - verifies the integrated barrier plot tower build path through the upgrade menu and duplicate purchase rejection.

### Notes
- N/A

## 2026-04-29 - feat(ui): barrier tower build rows

### Summary
- Extended the between-wave upgrade list to render barrier-owned tower plot child rows beneath each barrier upgrade row.
- Kept tower build spending and spawning delegated to `TowerBuildController` while the UI only renders plot state and invokes actions.
- Added occupied plot presentation so built tower slots stay visible but cannot be repurchased.
- Wired `MainPrototype` to a scene-level `TowerBuildController` and `TowerBuildConfig` so tower rows appear in normal gameplay.
- Tightened tower row text and indentation so child plot rows fit inside the existing menu and read as subordinate barrier actions.
- Replaced shorthand currency copy with game-facing `Gold` labels.
- Enlarged `UpgradeMenuPanel` in `MainPrototype` so the barrier-owned tower rows fit in the authored menu.
- Widened row columns and added barrier-group spacing so buttons do not cover text and each barrier block reads separately.
- Increased the gap before row buttons and between barrier groups for clearer menu scanning.

### New or Updated Tests
**EditMode**
- `UpgradeMenuListViewTowerRowsTests` - verifies barrier upgrade rows, tower child rows, build invocation, occupied plot disabling, existing barrier upgrade action behavior, and MainPrototype tower build wiring.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-04-29 - feat(gameplay): tower build orchestration

### Summary
- Added a `TowerBuildConfig` asset contract for tower prefab, build cost, and visible future stat fields.
- Added a focused `TowerBuildController` that gates builds to pre-wave, validates plot availability, spends gold once, spawns the configured tower, and assigns it to the plot.
- Reused upgrade success/denied feedback cues so the existing menu flash colors can support tower build outcomes.

### New or Updated Tests
**EditMode**
- `TowerBuildControllerTests` - verifies successful build, invalid prerequisite rejection, occupied plot rejection, insufficient gold rejection, feedback reuse, and config value clamping.

**PlayMode**
- N/A - N/A

### Notes
- N/A

## 2026-04-29 - feat(castle): authored barrier flank tower plots

### Summary
- Authored two reusable tower plot anchors on the barrier prefab so generated barriers inherit left/right flank slots automatically.
- Kept tower plot ownership on `BarrierTowerPlotCollection` while letting `SystemsRoot` rotation carry plot orientation per barrier side.
- Added prefab and generated-barrier integration coverage for two-slot plot wiring and lattice-aligned plot anchors.

### New or Updated Tests
**EditMode**
- `BarrierPrefabVisualContractTests` - verifies the barrier prefab exposes two distinct flank plots under `SystemsRoot`.
- `MainPrototypeBarrierAssemblyIntegrationTests` - verifies generated barriers inherit two linked tower plots with lattice-aligned anchors.

**PlayMode**
- N/A - N/A

### Notes
- Future handoff note: a tile-driven plot-generation pipeline may be added later, but this commit intentionally authors the first flank slots on the barrier prefab itself.

## 2026-04-27 - feat(castle): tower plot contract

### Summary
- Added a reusable `TowerPlot` contract that owns plot anchor and occupancy state without taking on build or UI responsibilities.
- Added `BarrierTowerPlotCollection` so barriers reference a collection of plots instead of fixed left/right slot fields.
- Added EditMode coverage for empty/occupied plot lifecycle, collection-based barrier linkage, and plug-and-play normalization of null/duplicate plot wiring.

### New or Updated Tests
**EditMode**
- `TowerPlotContractTests` - verifies plot anchor fallback, occupant lifecycle, collection-based barrier linkage, and reusable multi-plot authoring behavior.

**PlayMode**
- N/A - N/A

### Notes
- Step 1 intentionally stops at plot contract/state only; build orchestration and authored plot placement follow in later PR slices.

## 2026-04-14 - feat(tower): prefab asset contract coverage

### Summary
- Added stronger tower shell regression coverage around the real prefab asset rather than only synthetic runtime construction.
- Locked the serialized `TowerRuntime` child bindings to the approved `AimPivot`, `TowerVisual`, and `PlatformVisual` nodes.
- Added a PlayMode smoke that instantiates the actual `Tower.prefab` and verifies the runtime shell contract survives asset instantiation.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies `TowerRuntime` serialized references bind to the intended prefab children.

**PlayMode**
- `TowerSpawnInitPlayTests` - instantiates the real `Tower.prefab` and verifies root collider/runtime plus hierarchy reference contract.

### Notes
- Manual validation still recommended in the Unity editor before merging `#158`.

## 2026-03-25 - feat(tower): prefab + core runtime

### Summary
- Added a minimal `TowerRuntime` that owns tower core state only: health bounds plus cached hierarchy references for future tower systems.
- Introduced `Tower.prefab` with the locked stationary-root contract: root collider/runtime, `AimPivot`, `TowerVisual`, and `PlatformVisual`.
- Added EditMode and PlayMode tower contract coverage while keeping targeting, firing, projectiles, and build integration out of this PR.

### New or Updated Tests
**EditMode**
- `TowerRuntimeContractTests` - verifies `Tower.prefab` exists, stays normalized, includes runtime/collider state, and preserves the approved child hierarchy contract.

**PlayMode**
- `TowerSpawnInitPlayTests` - verifies a spawned tower initializes runtime state and resolves the required hierarchy references at runtime.

### Notes
- EditMode suite passed via `ci/run-editmode.ps1`. Tower PlayMode coverage was validated manually in the Unity editor after fixing runtime reference resolution for dynamic construction order.

## 2026-03-18 - feat(combat): high-rate cadence contracts (#148/#149/#150)

### Summary
- Moved attack cadence authority into `PlayerAttackLoop` so `PlayerController` remains orchestration-focused.
- Preserved hit delivery for compressed high-rate swings and fixed the same-swing multi-hit regression on overlapping enemies.
- Removed stale mobile attack-rate wiring so Android input now forwards held intent only while combat runtime owns cadence.

### New or Updated Tests
**EditMode**
- `PlayerAttackAuthorityOwnershipContractsTests` - verifies attack cooldown authority moved out of `PlayerController` and into `PlayerAttackLoop`.
- `PlayerAttackCadenceClockContractsTests` - verifies loop-owned cadence uses internal elapsed time instead of controller time sources.
- `PlayerHoldFireContractsTests` - verifies `PlayerController` keeps held-fire intent delegated through `PlayerFireInputController` and into `PlayerAttackLoop`.
- `PlayerAttackLoopTimingTests` - verifies chained swing timing, release behavior, and no-idle chaining across sustained held fire.
- `MobileInputDriverOwnershipContractsTests` - verifies `MobileInputDriver` no longer exposes attack-rate APIs and `PlayerController` no longer syncs cadence into mobile input.

**PlayMode**
- `PlayerHighRateCadenceConsistencyPlayTests` - verifies stable loop cadence across sustained high-rate attack windows.
- `PlayerAttackDamagePlayTests` - verifies compressed high-rate swings still deal repeated damage across swings without allowing same-swing multi-hit overlap.
- `PlayerAttackLoopIdleFlickerPlayTests` - verifies held attack presentation does not pulse to idle between chained swings.

### Notes
- Manual validation confirmed PC and Android hold-fire paths still function, high-rate attacks remain responsive, and unarmed attacks return to one damage per swing.

## 2026-03-06 - feat(input): movement-first facing with conditional aim override (#153)

### Summary
- Added a dedicated `PlayerFacingPolicyResolver` to enforce movement-first facing with explicit aim override intent.
- Kept `PlayerController` orchestration thin by delegating facing-source selection through policy resolution.
- Added EditMode and PlayMode coverage for PC/Android source switching, hysteresis thresholds, and no-movement facing fallback.

### New or Updated Tests
**EditMode**
- `PlayerFacingPolicyContractsTests` - verifies delegated facing-policy contract, tunable thresholds, and source-selection boundaries.
- `PlayerFacingPolicyResolverTests` - verifies PC aim-intent override, Android right-stick hysteresis enter/hold/exit, and no-movement facing preservation.

**PlayMode**
- `PlayerFacingPolicyPlayTests` - verifies runtime movement-facing <-> aim-facing switching for PC and Android policy paths.

### Notes
- Hold-fire cadence and editor touch-zone mouse-bleed regression suites remained green during facing-policy validation.

## 2026-03-06 - feat(input): pc mouse aim + hold-fire cadence (#140/#141)

### Summary
- Implemented PC mouse look binding with world-space aim resolution and left-click attack flow while preserving existing cooldown-gated attack authority.
- Extracted fire/aim responsibilities from `PlayerController` into `PlayerFireInputController` and `PlayerAimInputResolver`, then wired components on `Player.prefab`.
- Fixed editor touchzone bleed so mouse no longer drives virtual mobile sticks in normal PC play, while keeping simulator/touch behavior functional.

### New or Updated Tests
**EditMode**
- `PcMouseAimContractsTests` - verifies mouse look binding and delegated aim resolver contract.
- `PlayerHoldFireContractsTests` - verifies `PlayerController` delegates hold-fire lifecycle to `PlayerFireInputController`.
- `PlayerFireInputControllerTests` - verifies hold-state transitions, tick attack attempts, and release fallback clear behavior.
- `TouchMovementZoneTests` / `TouchAimAttackZoneTests` - verifies runtime handlers ignore mouse pointer events.
- `MobileInputDriverEditorGatingContractsTests` - verifies editor gating contract for simulator touch enable behavior.

**PlayMode**
- `PlayerHoldFireCadencePlayTests` - verifies held fire repeats attack attempts across frames and stops after release.

### Notes
- Manual validation confirmed PC left-click hold starts repeated attacks and release stops immediately.

## 2026-03-05 - feat(ui): death-screen tappable restart button (#139)

### Summary
- Replaced spacebar-only death prompt with touch-friendly restart messaging on the game-over screen.
- Added `GameOverScreenController` so death-screen UI (restart button + label) is owned by canvas UI, while `GameManager` keeps restart flow/state orchestration.
- Preserved keyboard restart behavior by supporting `Space` via both Input System and legacy input fallback.

### New or Updated Tests
**EditMode**
- `GameOverRestartContractsTests` - verifies shared UI restart entrypoint contract and touch-friendly death-screen copy in scenes.
- `GameManagerKeyboardRestartContractsTests` - verifies `Space` restart code path remains present for Input System and legacy input.

**PlayMode**
- `DeathScreenRestartPlayTests` - verifies game-over UI appears on death and includes a tappable restart button.

### Notes
- Manual validation confirmed restart button works on death screen and `Space` restart works on PC after input-backend fallback update.

## 2026-03-05 - refactor/143-split-player-controller (#145 attack speed wiring)

### Summary
- Completed `#143` structural split: extracted `RepairSensor`, extracted `WeaponSlotSwapHandler`, and reduced `PlayerController` to orchestrator responsibilities.
- Implemented `#145` attack-speed wiring: effective rate uses `baseAttackRate * weaponAttackSpeed` and gates real attack cadence (not animation-only speedup).
- Synced mobile attack repeat rate through `MobileInputDriver.SetAttackRate` and tuned attack return timing so hitbox event windows execute reliably.

### New or Updated Tests
**EditMode**
- `MobileInputDriverTests` - `SetAttackRate(float)` API contract and positive-minimum clamping
- `PlayerAttackRateCalculatorTests` - effective rate math and weapon speed change coverage
- `PlayerAttackCooldownGateTests` - cooldown consume cadence and reset behavior
- `AnimatorAttackTransitionContractTests` - attack transition contract (`hasExitTime=true` with short blend duration)
- `PlayerAttackInputTests` / `PlayerWeaponSlotSwapInputTests` - regression guards remained green through the `#143` split

**PlayMode**
- `PlayerAttackDamagePlayTests` - attack animation/hitbox path damages enemies on first and consecutive swings (regression guard for no-damage attack states)

### Notes
- Input debugging note: Device Simulator state caused repeated false negatives for mouse validation during this branch; reliable verification required separate passes (Simulator closed for mouse, open for touch).
- During investigation, several temporary input/debug experiments were intentionally rolled back; final branch state keeps only validated behavior changes.
- Regression note: a short-blend + early normalized attack exit configuration suppressed hitbox damage; guarded by animator contract and PlayMode damage tests.
- Manual validation confirmed PC and Android attack paths both work with reasonable attack-speed values.
- Follow-up enhancements (mouse hold auto-swing and extreme-rate support) deferred to separate issues.

## 2026-03-02 - feat/android-touch-controls

### Summary
- Fixed virtual gamepad device pairing via `InputUser.PerformPairingWithDevice` so
  `PlayerInput` receives input on Android where no physical keyboard exists.
- Disabled `RaycastTarget` on `PlayerHitFlash` full-screen Image, unblocking pointer
  events to `TouchMovementZone` and `TouchAimAttackZone`.
- Fixed `TouchMovementZone.SimulateDrag` analog math: replaced `delta.normalized`
  (always magnitude 1) with `delta / maxRadius` for proportional 0→1 response.
- Added attack repeat: `MobileInputDriver` pulses `rightTrigger` 0→1→0 at
  `baseAttackRate` (1.5/s); `PlayerController.OnFire` guards the release event
  with `value.isPressed`.

### New or Updated Tests
**EditMode**
- `TouchMovementZoneTests` - proportional magnitude at half-radius, full-radius,
  and clamped-beyond-radius
- `MobileInputDriverTests` - null-safety: OnEnable/OnDisable without refs, repeated
  enable/disable cycles; PlayMode gap documented for pulse timer
- `PlayerAttackInputTests` - PlayerController instantiation, input-lock blocks
  movement, unlock restores movement

**PlayMode**
- N/A - device pairing, attack pulse, and isPressed guard require full PlayerInput
  runtime; manual Device Simulator validation performed: move, attack, repair,
  weapon swap, and upgrade panel all confirmed working

### Notes
- Real Android sideload confirmed: move, attack, repair, weapon swap all functional
  on physical device.
- `attackSpeed` stat flows `WeaponDefinition` → `WeaponStats` → `PlayerWeaponController`
  but is not yet consumed; weapon speed scaling deferred to PlayerController refactor.

---

## 2026-02-28 - feat/ci-android-apk-v2

### Summary
- Established Android CI build pipeline via GitHub Actions (workflow, PowerShell runner, `AndroidCiBuildRunner`, `AndroidArchitectureInitializer`, `AndroidBuildPreprocessor`).
- Switched scripting backend to IL2CPP and target architecture to ARM64, resolving "Target architecture not specified" build failure caused by Unity batchmode serialization bug overwriting the architecture artifact during `PrepareForBuild`.
- Fixed Active Input Handling from Both → Input System Package (New), removing unsupported-on-Android warning.

### New or Updated Tests
**EditMode**
- N/A

**PlayMode**
- N/A

### Notes
- Manual validation: APK built successfully via CI pipeline and confirmed loading on a physical Android device.
- Existing EditMode and PlayMode CI pipelines validated as unaffected by IL2CPP/ARM64/input handling changes.

---

## 2026-02-21 - feat/130-barrier-lattice-static-castle

### Summary
- Implemented tilemap-driven barrier assembly pipeline with side-mapped visuals, SystemsRoot rotation contract, and root-stable placement.
- Enforced castle scene collider contracts: wall tilemap blocks, floor tilemap is trigger-region source, and barrier marker tilemap is non-blocking.
- Added runtime and regression coverage for assembly behavior, prefab contracts, lattice/occupancy rules, and localized barrier hit shake.
- Fixed bootstrap clear/rebuild race in PlayMode by detaching generated children before deferred destroy.

### New or Updated Tests
**EditMode**
- ScaleCompensationGuardTests - removed legacy barrier root scale exception and kept normalized scale guard.
- BarrierPrefabNormalizationTests - verifies barrier scale/collider normalization baseline.
- CastleModulePlacementRulesTests - validates 3-unit lattice and occupancy rule decisions.
- BarrierAssemblyBuilderTests - validates deterministic rebuild behavior and generated-child lifecycle.
- BarrierAssemblyRunnerTests - validates runner orchestration from layout source to generated instances.
- BarrierTilemapLayoutSourceTests - validates marker extraction and side mapping from barrier tilemap.
- BarrierVisualBindingTests - validates side sprite binding and SystemsRoot rotation behavior.
- BarrierPrefabVisualContractTests - validates side sprites and SystemsRoot ownership of directional/UI children.
- BarrierPlacementPresentationContractTests - validates marker alignment, marker renderer hiding, and root rotation contract.
- MainPrototypeBarrierAssemblyIntegrationTests - validates scene bootstrap wiring, generation, slot alignment, and side-rotation contract.
- CastleWallTilemapColliderContractTests - validates walls as blocking colliders and barrier marker tilemap as non-blocking.
- CastleFloorRegionContractTests - validates floor trigger collider and CastleRegionTracker region-source contract.
- BarrierHitShakeTests - validates shake localizes to impacted barrier and baseline restore behavior.

**PlayMode**
- CastleTilemapRuntimeContractsPlayTests - validates walls/floor runtime collider contracts, barrier break collider disable behavior, and bootstrap rebuild pipeline with generated barrier rotation/sprite/runtime component contracts.

### Notes
- Manual validation: barriers spawn from marker tilemap, remain in place, and use side-correct visuals with SystemsRoot-driven directional components.
- Manual validation: wall blocks movement, intact barriers block passage, and broken barriers allow player/enemy passage through openings.

## 2026-02-14 - feat-import-castle-tileset-baseline-ppu32

### Summary
- Imported castle tileset baseline assets (walls, corners, floor, barrier set) under `Castle_Assets/Tileset` with palette/tile assets for scene authoring.
- Added castle tileset import contract coverage and scoped enforcement to the tileset folder.
- Applied visual scene layout pass using separate castle floor/walls tilemaps and retuned enemy pass-through radius for the updated gate/opening geometry.

### New or Updated Tests
**EditMode**
- `CastleTilesetImportBaselineTests` - tileset import contract for PPU32, point filter, uncompressed textures, mipmaps off (sprites), and center pivot consistency

**PlayMode**
- N/A - N/A

### Notes
- Manual: verified castle tiles render correctly in `MainPrototype`, floor/walls layering is readable, and enemies can pass into castle after barrier break with updated pass-through tuning.

## 2026-02-14 - feat-scale-baseline-ppu32

### Summary
- Established P3 scale foundation with `MainPrototype` world grid baseline (`Grid` cell size `1x1`) and camera baseline guard (`orthographicSize` range `9..12`).
- Enforced scoped PPU/import defaults across world + UI art (`PPU=32` for sprites, `Point` filtering, uncompressed textures, mipmaps off for sprites).
- Retuned scene/prefab geometry and scale fallout for PPU32 migration, including temporary barrier scale exception guard and pulse ring thickness tuning.

### New or Updated Tests
**EditMode**
- `CameraScaleBaselineTests` - `MainPrototype` orthographic camera baseline contract for PPU32 readability
- `WorldGridBaselineTests` - `MainPrototype` authoritative `Grid` presence and `1x1` cell size
- `PpuImportBaselineTests` - scoped importer contract for PPU/filter/compression/mipmap settings
- `ScaleCompensationGuardTests` - prefab/root/sprite scale guard with explicit temporary barrier exception

**PlayMode**
- `ScaleBaselineSmokePlayTests` - `MainPrototype` load + camera/player visibility smoke at baseline scale

### Notes
- Manual: validated player/items readability at new baseline and retuned barrier/enemy/player scene behavior after PPU32 conversion.

## 2026-02-13 - feat-visual-subtle-castle-pulse-cue

### Summary
- Added ring-only pulse VFX controller driven by barrier pulse runtime state (radius/progress/duration).
- Synced visual origin to `PulseOrigin` so VFX center and gameplay push origin match.
- Added flipbook strip animation + seam drift controls and wired pulse cue sprite/prefab scene defaults.

### New or Updated Tests
**EditMode**
- `BarrierPulseEmitterVisualStateTests` - exposes and updates pulse visual state for VFX followers
- `BarrierPulseVfxControllerTests` - ring follows active pulse radius/window and uses `PulseOrigin` center
- `BarrierPulseVfxControllerConfigTests` - ring config contract (alpha/sorting/tile mode/ring-only controls)
- `BarrierPulseRingFlipbookTests` - flipbook controls, frame advance/loop, and seam drift behavior

**PlayMode**
- `BarrierPulseVfxPlayTests` - cue activation/teardown, runtime radius tracking, flipbook advance, and third-break flow with VFX attached

### Notes
- Manual: validated in `MainPrototype` that pulse cue triggers reliably, uses `PulseOrigin`, and current ring behavior is tuned/acceptable.

## 2026-02-08 - feat-castle-pushback-pulse

### Summary
- Added pulse gating by barrier-side threshold so enemies already past the barrier are not pushed.
- Added wave-index propagation from spawner to provider so pressure trigger resets and re-fires per wave.
- Added loop-count pulse behavior and prefab-tuned defaults for duration/radius/threshold.

### New or Updated Tests
**EditMode**
- `BarrierPulseEmitterTests` - continuous wavefront pressure, loop count active-window behavior, and threshold gating
- `BarrierPressureTrackerTests` - scene-provider fallback and reset on wave changes
- `EnemySpawnerTests` - runner updates `WaveIndexProviderComponent` on wave start
- `BarrierSideClassifierTests` - barrier-side threshold classification contract
- `EnemyControllerKnockbackTests` - knockback still applies when target is null

**PlayMode**
- N/A - N/A

### Notes
- Manual: verified third barrier break triggers pulse, pulse can be loop-configured, and trigger fires again in later waves.

## 2026-02-04 - refactor-castle-region-events

### Summary
- Replaced enemy inside/outside polling with event-driven EnemyRegionState caching.
- CastleRegionTracker now raises enter/exit events and instance-ready signal.
- Enemy prefab updated to include EnemyRegionState; tests cover region state + PlayMode crossing.

### New or Updated Tests
**EditMode**
- CastleRegionTrackerEventsTests - tracker enter/exit events
- EnemyRegionStateTests - cached state updates and missing-tracker fallback
- EnemyControllerRegionStateTests - target selection uses cached state
- EnemyAttackRegionStateTests - attack gating reads cached state
- EnemyAttackRegionTrackerFallbackTests - warning when region state missing

**PlayMode**
- EnemyRegionStatePlayTests - crossing region trigger updates inside state

### Notes
- Manual PlayMode verified enemy behavior.

## 2026-02-01 - feat/castle-pressure-trigger

### Summary
- Added per-barrier break pressure trigger core with wave-aware reset.
- Wired barrier break events to pressure tracking and scene wave index provider.
- Added EditMode tests for trigger rules and barrier break event regression.

### New or Updated Tests
**EditMode**
- `BarrierBreakPressureTriggerTests` - third-break trigger and wave reset behavior
- `BarrierPressureTrackerTests` - per-barrier trigger and wave change reset
- `BarrierHealthTests` - OnBroken event fires once per break

**PlayMode**
- N/A - N/A

### Notes
- Manual: verified trigger fires on 3rd break and resets next wave using temporary debug listener.

## 2026-01-26 - feat/barrier-tier-visuals

### Summary
- Added barrier tier color cycle logic with star carry and capped end state.
- Added world-space barrier healthbar prefab with border/star visuals and health fill.
- Added binder to sync tier + health into visuals.
- Added camera follow auto-assign fallback and HUD inventory fallbacks for Player swaps.

### New or Updated Tests
**EditMode**
- `BarrierTierColorCycleTests`
- `BarrierTierVisualsTests`
- `BarrierTierVisualsBinderTests`
- `CameraFollowTests`
- `HudInventoryFallbackTests`

### Notes
- Manual: upgrade barriers in `MainPrototype` to verify shade progression and star gating.
- Manual: verify camera follows Player and HUD updates after swapping Player instance.

## 2026-01-21 - feat/barrier-upgrade-action

### Summary
- Added pre-wave upgrade menu with 5s gap auto-open and manual U toggle.
- Added upgrade list UI that auto-discovers upgradeable barriers, updates after upgrades, and shows hover/success/denied feedback.
- Upgrades add current health delta and revive broken barriers once health crosses above 0.
- Added pre-wave gating and player input pause while the menu is open.

### New or Updated Tests
**EditMode**
- `BarrierUpgradeActionTests`
- `UpgradeMenuControllerTests`
- `WaveMenuGateTests`

### Notes
- Upgrade menu opens after the wave gap completes, blocks in-wave toggles, and starts the next wave on close.

## 2026-01-18 - feat/barrier-upgrade-persist

### Summary
- Added barrier upgrade persistence across wave transitions for shared and local states.
- Added wave-start event hook to reapply tiered max health without resetting current health.

### New or Updated Tests
**EditMode**
- `BarrierUpgradePersistenceTests`

### Notes
- Shared state assets allow linked upgrades; unassigned state uses per-barrier local tier.

## 2026-01-18 - feat/barrier-upgrades

### Summary
- Added barrier upgrade config, tier state, and purchase flow with gold spend validation.
- Added linear scaling helpers for max health and upgrade cost per tier.

### New or Updated Tests
**EditMode**
- `BarrierUpgradeTests`

### Notes
- Upgrade purchase succeeds only when gold covers the current tier cost.

## 2026-01-15 - feat/loot-tables

### Summary
- Added configurable loot tables with per-table rolls, global cap, and rarity-first selection.
- Loot drops now split gold into multiple pickups with per-table spawn caps and spill motion away from player.
- Added pickup delay and restricted pickups to the player body collider.

### New or Updated Tests
**EditMode**
- `LootTableRngTests`
- `LootDropperTests`
- `ItemPickupComponentTests`
- `LootSpillMotionTests`

### Notes
- LootDropper uses table-to-prefab mapping with max rolls and per-table spawn caps.
- Spill motion uses cone width + distance range tuning; pickups slide with ease-out.

## 2026-01-10 - feat/weapon-hand-sprite

### Summary
- Added weapon hand socket rendering from weapon definitions.
- Added weapon hitbox sizing and offset from weapon definitions.

### New or Updated Tests
**EditMode**
- `WeaponHandTests`
- `HitboxSizeTests`

### Notes
- Manual: In MainPrototype, equip sword; verify hand sprite follows attack socket and hitbox size/offset matches weapon definition during swings.

## 2026-01-10 - feat/weapon-slot-switch

### Summary
- Added scroll-based weapon slot swapping with a short cooldown.
- Empty slot now represents unarmed state.

### New or Updated Tests
**EditMode**
- `InventoryStateTests`
- `PlayerWeaponControllerTests`
- `PlayerWeaponSlotSwapInputTests`

### Notes
- Manual: In MainPrototype, scroll to swap slots; verify HUD highlight and damage updates when switching to empty slot.

## 2026-01-09 - feat/loot-assets-gold-weapon

### Summary
- Added gold + sword item definitions and pickup prefabs; organized item/pickup folders.
- Wired weapon resolver + damage to reflect weapon definitions.

### New or Updated Tests
**EditMode**
- `ItemPickupTests` (event emissions for gold/weapon pickups)

### Notes
- Manual: In MainPrototype, pick up sword and confirm HUD icon + increased damage; pick up gold and confirm gold count.

## 2026-01-08 - feat/hud-weapon-gold-xp

### Summary
- Added HUD bindings for weapon slots and gold/xp, plus scene wiring in MainPrototype.

### New or Updated Tests
**EditMode**
- `GoldXpHudTests`
- `WeaponSlotsHudTests`

### Notes
- Manual: In MainPrototype, verify gold/xp text updates and weapon slot highlight swaps when active slot changes.

## 2026-01-06 - feat/potion-use

### Summary
- Added potion consume + cooldown + HUD slot, plus pickup prefab and wiring.

### New or Updated Tests
**EditMode**
- `PotionConsumeTests`
- `PotionUseControllerTests`

### Notes
- Manual: In MainPrototype, pick up potion, verify HUD icon/count updates, use potion to decrement stack, cooldown overlay drains and blocks repeat use until elapsed.

## 2026-01-05 - feat/weapon-equip-attack

### Summary
- Added PlayerWeaponController and weapon stat mapping from inventory definitions.

### New or Updated Tests
**EditMode**
- `PlayerWeaponControllerTests`

### Notes
- Weapon stats are exposed as a data object for attack integration.

## 2026-01-04 - feat/item-pickups

### Summary
- Added pickup pipeline logic for weapons, potions, gold, and xp.

### New or Updated Tests
**EditMode**
- `ItemPickupTests`
- `ItemPickupComponentTests`

### Notes
- Auto pickup is allowed only when inventory can accept the item.
- Manual pickup swaps the active weapon when slots are full.

## 2026-01-04 - feat/inventory-item-definitions

### Summary
- Added ItemDefinition, WeaponDefinition, and PotionDefinition ScriptableObjects for inventory items.

### New or Updated Tests
**EditMode**
- `ItemDefinitionTests`

### Notes
- Weapon fields: damage, attack speed, hitbox size, knockback.
- Potion fields: heal amount, cooldown seconds.

## 2026-01-04 - feat/inventory-runtime-state

### Summary
- Added runtime-only InventoryState for 2 weapon slots, potion stack, and gold/xp counters.

### New or Updated Tests
**EditMode**
- `InventoryStateTests`

### Notes
- Inventory uses ID-based items for MVP; assets will follow in the next issue.

## 2026-01-02 - fix/barrier-repair-overlap

### Summary
- Resolve player/enemy overlap when barriers are repaired or re-enabled.
- Player is pushed inward relative to the barrier anchor; enemies push in/out based on overlap.

### New or Updated Tests
**EditMode**
- `BarrierEnemyPushThresholdTests`
- `BarrierOverlapResolverTests`
- `BarrierRepairOverlapPushTests`
- `BarrierRepairOverlapAnchorTests`
- `BarrierOverlapResolverPushInTests`

**PlayMode**
- `BarrierRepairOverlapIntegrationPlayTests`

### Notes
- Player placement uses barrier anchor direction to ensure inward push.
- Overlap resolution runs on repair/enable; EditMode and PlayMode tests pass.

## 2025-12-27 - feat/combat-feedback

### Summary
- Added combat feedback cues for player hit, player hit enemy, and enemy hit barrier.
- Wired visual feedback: player edge flash, enemy red flash, barrier jitter.

### New or Updated Tests
**EditMode**
- `FeedbackEventChannelContractTests`
- `PlayerHitFeedbackTests`
- `PlayerHitEnemyFeedbackTests`
- `EnemyHitBarrierFeedbackTests`

### Notes
- Feedback cues use a shared event channel; listeners can be stacked.
- Enemy hit feedback uses target instance ID for precise flashing.

## 2025-12-19 - feat/spawner-waves-ramp

### Summary
- Added wave/ramp-based spawner runtime (per-wave strategy, wait-for-clear + gap, maxAlive, shuffle fairness).
- Added gate auto-ID (GateIdProvider + SpawnPointMarker fallback) and runner auto-find of markers.
- Added alive-count tracking via lifetime callback and wired MainPrototype gates/runner to the new schedule (authored wave + ramp).

### New or Updated Tests
**EditMode**
- `SpawnMarkerOrderBuilderTests` (fair shuffle coverage/determinism; warn when spawnCount < markers)
- `WaveScheduleRuntimeTests` (per-wave override/defaults)
- `WaveScheduleRampTests` (count ramp, tier unlocks, weighted selection)
- `SpawnedEntityLifetimeTests` (callback invoked once on despawn)

**PlayMode**
- `EnemySpawnerRunnerPlayTests`
  - `SpawnsEnemiesAtMarkersOverTime` (updated to top-level SpawnSequenceConfig)

### Notes
- Ramp defaults: base 6, +2 every 2 waves, start wave 1; strategy RoundRobin; wait-for-clear true; gap 5s; maxAlive 0.
- MainPrototype gates include spawn markers; runner uses auto-find and prefab mapping for grunt.

## 2025-12-10 - fix/barrier-targeting-anchors

### Summary
- Stabilized enemy home barrier assignment: uses barrier approach anchors when present, breaks distance ties deterministically, and assigns in Start after barriers register.
- Prevented double damage on multi-collider targets by deduping IDamageable hits per attack.
- Wired barrier anchors/gizmos and placed gates on all walls in MainPrototype for consistent spawning/attacks.

### New or Updated Tests
**EditMode**
- `EnemyBarrierApproachAnchorTests`
  - `EntersHold_WhenApproachingFromSide_UsesAnchorPosition`

**Play/Manual**
- Manual/PlayMode: verify enemies at N/E/S/W spawn positions pick the nearest gate and damage barriers by 1 per attack.

### Notes
- Enemy hold reseat bias increased for normal approach speed.
- Home assignment now runs after barriers register to avoid partial lists.

## 2025-12-10 - feat/enemy-spawner-basic

### Summary
- Added data-driven enemy spawner (round-robin gate coverage, timed sequences) and runtime bootstrap (schedule asset + spawn markers + runner).
- Ensured end-to-end spawning works via PlayMode smoke: schedule asset + markers + prefab mapping instantiate enemies at marker positions over time.

### New or Updated Tests
**EditMode**
- `EnemySpawnerTests`
  - `SelectsEachGateBeforeRepeating`
  - `RespectsInitialDelayAndIntervals`

**PlayMode**
- `EnemySpawnerRunnerPlayTests`
  - `SpawnsEnemiesAtMarkersOverTime`

### Notes
- Runner builds spawn points from `SpawnPointMarker` components, reads `EnemySpawnScheduleAsset`, and uses enemyTypeId prefab mappings to instantiate.
- Round-robin selection guarantees every gate gets spawns before repeating.
- Future work: barrier approach anchors for reliable barrier contact; optional PlayMode smokes for that flow.

## 2025-12-16 - fix/barrier-inside-attack-gate

### Summary
- Block barrier damage when enemy is inside and player is inside.
- Barrier attacks gate on CastleRegionTracker state and detect barriers via parent to avoid hitbox bypass.

### New or Updated Tests
**EditMode**
- `EnemyBarrierAttackGateTests`
  - `AllowsBarrierDamage_WhenEnemyOutside`
  - `BlocksBarrierDamage_WhenEnemyInside_PlayerInside`

### Notes
- EnemyAttack caches region lookup and dedupes barrier damage even with hitbox colliders.
- Targeting unchanged; inside enemies still prioritize player when player is outside.
- Known issue: enemies still damage barriers from inside; follow-up fix needed.

## 2025-12-07 - feat/enemy-home-barrier-targeting

### Summary
- Enemies now assign a home barrier at spawn (nearest regardless of health) and steer to it while outside; they hand off to the player after passing the broken barrier opening.
- Steering was decoupled from ring spacing so orbit behavior stays anchored on the player; ring manager now centers on the player, not transient targets.

### New or Updated Tests
**EditMode**
- `CastleTargetSelectorHomeBarrierTests`
  - `AssignsHomeBarrier_BasedOnSpawnPosition`
  - `KeepsHomeBarrier_EvenIfAnotherBecomesCloser`
  - `UsesAssignedBarrier_WhenPlayerInside_EnemyOutside_EvenIfBroken`
  - `TargetsPlayerAfterHomeBarrierBroken`

- `EnemyControllerHomeBarrierTargetingTests`
  - `RetainsHomeBarrierOutside_WhenBroken_ThenTargetsPlayerInside`

- `EnemyControllerSteeringStateTests`
  - `SteersToHomeBarrier_Outside_AndPlayer_Inside`

- `CastleRegionTrackerTests`
  - `RegistersPlayerAndEnemy_OnTriggerEnter_AndClears_OnExit`

### Notes
- Controller retains orbit/tangent spacing because ring manager now anchors on player.
- Steering handoff uses proximity to a broken home barrier to switch to player and avoid jitter at the opening.

## 2025-12-04 - feat/gate-destruction-repair

### Summary
- Destructible barrier + repair system implemented and merged.
- Enemy targeting handles player inside/outside, barrier intact vs broken, and repair retargeting.

### New or Updated Tests
**EditMode**
- `BarrierHealthTests`
  - `Breaks_WhenHealthReachesZero`
  - `DisablesColliderAndSprite_WhenBroken`
  - `Repairs_WhenRepaired_FromBrokenState`
  - `Restores_ColliderAndSprite_WhenRepaired`

- `EnemyAttackTests`
  - `EnemyAttack_DealsDamage_ToIDamageableTarget`
  - `EnemyAttack_BreaksBarrier_WhenDamageExceedsHealth`
  - `EnemyAttack_DoesNotDamage_WhenBarrierAlreadyBroken`

- `CastleTargetSelectorTests`
  - `ReturnsPlayer_WhenPlayerOutside_RegardlessOfGates`
  - `ReturnsGate_WhenPlayerInside_EnemyOutside_GatePresent`
  - `ReturnsPlayer_WhenBarrierBroken`
  - `ReturnsGate_AfterGateReappears_WhilePlayerInside_EnemyOutside`
  - `ReturnsPlayer_WhenPlayerAndEnemyInside`

- `EnemyBarrierHoldBehaviorTests`
  - `CanHold_WhenBarrierIntact_AndWithinHoldRadius`
  - `DoesNotHold_WhenBarrierIsBroken`

### Notes
- Barriers no longer use Health.cs (that remains for player/enemy only).
- All enemy structure damage routes through IDamageable.
- R-key repair interaction added as part of the manual playtesting loop.

## 2025-12-01 - selector broken-barrier pivot

### Summary
- CastleTargetSelector treats a broken barrier as absent and returns the player instead of the gate.
- Updated selector tests to expect the player when the barrier is broken.

### New or Updated Tests
**EditMode**
- `CastleTargetSelectorTests` (broken barrier behavior)

### Notes
- No behavior change outside targeting pivot.

## 2025-11-16 - feat/enemy-barrier-targeting

### Summary
- Replaced the linear barrier targeting helper with castle-region-based gate targeting.
- Enemies choose between player and gates using inside/outside flags and nearest gate logic.

### New or Updated Tests
**EditMode**
- `CastleTargetSelectorTests`
  - `SelectsPlayer_IfBothOutside`
  - `SelectsGate_WhenPlayerInside_EnemyOutside`
  - `SelectsPlayer_IfEnemyAndPlayerInside`
  - `SelectsPlayer_IfEnemyInside_PlayerOutside`
  - `SelectsNearestGate_WhenMultipleExist`
  - `DefaultsToPlayer_WhenNoGates`

- `EnemyControllerBarrierTargetingTests`
  - `UsesSelector_ForGateVsPlayerSelection`

### Notes
- CastleRegionTracker defines castle interior.
- Gate Transform acts as an entrance waypoint; enemies switch to player once inside.
- Future work: gate destruction + repair UI with waypoint persistence.

## 2025-09-25 - init test log

### Summary
- Added TEST_LOG.md to track test intent and outcomes.

### New or Updated Tests
- None.

### Notes
- Unity Test Framework installed (com.unity.test-framework).
- Assemblies present: `_Project.Tests.EditMode`, `_Project.Tests.PlayMode`.
- Initial status: no test files yet.
- Planned next: `HealthTests.cs`, `TargetSelectorTests.cs`.
