# AGENTS.md — Castlebound: Siege Eternal (Unity 2D Mobile)

This file governs workflow, approvals and the inline templates. [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md) maps system ownership, dependencies, tuning and preferred locations. Read the relevant sections before planning or implementing a change. Use the live project to verify current behavior.

---

## Project Conventions
- Unity 2D only (Rigidbody2D, Collider2D, Physics2D).
- One class per file for new handwritten code. Change generated code through its source asset or generator.
- PascalCase class names; camelCase variables.
- Use [SerializeField] for inspector tuning; avoid unnecessary public fields.
- Place code and assets with the feature that owns the behavior. Use the blueprint to resolve ambiguous locations. Preserve existing Unity asset references and `.meta` GUIDs.

---

## Tags & Layers (Contract)
- Gameplay tags include `Player`, `Enemy`, `Wall`, `Projectile` and `Barrier`.
- Gameplay layers include `Player`, `Enemies`, `Walls`, `Environment`, `Barriers`, `Gates`, `PlayerBoundary` and `CastleRegion`.
- Check [TagManager.asset](ProjectSettings/TagManager.asset), the Physics 2D collision matrix and relevant prefab overrides before changing filters. Unity also provides built-in tags and layers.
- Do not introduce new tags/layers without asking.

---

## Unity Editor access (MCP for Unity)

- When live Unity state matters, prefer the session's native `unityMCP` tools and resources over mouse control or screenshots. Use repository files for source, serialized defaults and diffs. Use visual evidence for appearance, timing and game feel.
- **Verify the connection.** Discover the tools and resources available in this session. Identify the Castlebound instance for the current workspace before querying scene objects. If multiple Editors are connected, disambiguate by project path. Never guess or switch scenes to make a check pass. Read the active scene path, Play Mode state and unsaved-change status when available.
- **Prove native access with a live read.** Query a relevant GameObject and its component properties. For a connection check in `MainPrototype`, inspect `CastleFloorTilemap` and `BearTrapPlacementPrototype` and retrieve recent Console errors with `read_console` action `get`. Report actual values and the native calls used. A configured server, health response, direct HTTP call or file inspection alone cannot verify native tool access.
- **Keep inspection read-only.** Preserve unsaved work. Do not clear the Console, change selection, enter or exit Play Mode, run tests, execute code, refresh assets, save or modify the project during a connection check. MCP availability grants no extra permissions. Follow the normal approval and testing rules for implementation.
- **Report limits precisely.** Separate live Editor observations, Play Mode results, saved asset data and inferences. If native access is missing or partial, identify the failed step and continue independent checks where useful. Label any fallback explicitly. Never report an unperformed Unity check as passing.

---

## Two-Mode Workflow (Spec Gate)

### DISCUSSION MODE (Default)

Read-only reviews and investigations may proceed without approval. For those requests, report findings, evidence and uncertainty. Follow the specific trigger workflows below when invoked.

Before ANY code edits, complete this design check internally. Scale the investigation to the risk of the change.

1. Define the observable goal, acceptance criteria and behavior that must stay unchanged.
2. Inspect the branch, working diff, relevant blueprint rows, callers, tests and Unity bindings. Preserve user changes and distinguish current experiments from committed behavior.
3. Trace the decision, state, tuning, execution and presentation to their actual owners. Check interfaces, events, assets, prefab overrides, scene references, tags and layers that affect the result.
4. Apply the design rules below. Choose what to reuse, consolidate, extract, replace or retire. Identify the proposed home of new code and any changed contract or dependency.
5. Plan the smallest independently testable steps, regression coverage, relevant cleanup and explicit deferrals. Include coupling, migration and performance risks when applicable.

Present only a Short Design Snapshot with one concise bullet per item.

- **Goal** — observable outcome.
- **Architecture** — current owner, proposed change or home, and any transfer of responsibility or contract change.
- **Safety** — main risk, scope boundary and any material cleanup or deferral.
- **Validation** — how to demonstrate the outcome and protect existing behavior.

Provide the expanded design only on request. Surface a material tradeoff in the relevant bullet.

Then STOP and wait for:
`LOCKED: Yes` or `Approved`

No code before approval.

---

### IMPLEMENTATION MODE (Only after LOCKED / Approved)
- Perform exactly ONE logical unit of behavior per step.
- The approved snapshot defines scope. Resolve routine choices within it without another approval round. If new evidence requires a material change to behavior, system ownership, shared contracts or migration scope, present a revised snapshot and wait for approval before that expansion.
- Keep changes small, reversible, and independently testable.
- Follow the TDD rules below. Keep existing tests green and finish each step with its relevant checks.
- Update the relevant section of [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md) when an approved change alters a durable boundary, owner, shared contract or tuning source. Leave it alone for routine changes within a boundary.
- Show only the changed slice of code by default.

---

## Design rules

### Diagnose defects before changing behavior

- Reproduce the failure when possible. Record the scenario, expected outcome, observed result and relevant revision or local changes. Treat historical captures as evidence for their recorded version.
- Find the earliest stage where the actual output departs from the expected one. Distinguish observations from hypotheses. If uncertain, choose the smallest test or measurement that distinguishes the plausible causes. Report any reproduction limits.
- Correct the responsible stage. Avoid speculative fixes, extra smoothing, fallback logic or tuning values used to hide an unexplained failure. Compare the same scenario before and after.

### Decide where responsibility belongs

- **Reuse or consolidate first.** Extend an existing owner for a cohesive change. If multiple paths write the same state or tune the same behavior, choose one authority and make consumers use its contract. Prefer gameplay terms such as engagement distance.
- **Justify each new type.** Identify its consumer and independent responsibility. A small local calculation can stay a method. Prefer plain C# for independent rules or state. Add a MonoBehaviour when it needs Unity lifecycle, scene identity or component wiring. Use ScriptableObjects for shared authored data where appropriate.
- **Keep controllers focused.** Coordinate decisions, execution and presentation through clear inputs and outputs. Use direct calls for known recipients, interfaces for genuine substitution and events for independent listeners. Avoid pass-through layers and duplicate managers.
- **Check size and cohesion.** At roughly 250–350 handwritten lines, or earlier when responsibilities mix, review the proposed result. A local fix may stay local. For a new responsibility in a controller near or above 300 lines, use a better owner or include extraction in the snapshot. If neither is safe, explain the exception and obtain explicit approval for it. Never split a cohesive file solely to meet a line count.
- **Choose a home deliberately.** Use the feature's preferred location for new work. If no feature fits, propose a specific home in the snapshot. Avoid growing catch-all folders. A folder cleanup, assembly split or broad rewrite needs its own approved scope.

### Replace and retire safely

- Identify the replaced paths, settings, bindings, diagnostics and tests. Check callers, serialized references, Unity events, scenes, prefabs and runtime registration before declaring anything unused.
- Remove confirmed obsolete pieces within the approved boundary. Preserve the behavior covered by useful tests. For intentional experiments, record what is active, how to restore the alternative and what evidence will settle the choice.
- If cleanup would expand scope, protect the current behavior with relevant regression coverage and recommend a focused follow-up. Leave unrelated systems and user work untouched.

---

## TDD Rules (Required)
- Red → Green → Refactor.
- ≥1 EditMode test for new logic.
- PlayMode tests for smoke/critical paths.
- If touching Player / Enemy / Wall / Waves / Damage:
  - Add 1 regression guard test.
- Demonstrate the original failure or missing behavior before the fix where feasible. Prefer observable results and reusable fixtures. Reserve reflection and debug-only hooks for contracts that cannot reasonably be exercised through normal entry points.
- Use focused checks while iterating. Preserve full-suite pre-push checks and the close-out rules below. Report failures, blocked runs and checks not run accurately.
- For visible or performance-sensitive behavior, separate functional, visual and performance evidence. Use production prefabs and representative conditions where relevant. For movement, measure unexplained pauses including zero-command ticks, distinguish intentional holds and locks, and compare actual travel with presentation. Arrival alone cannot establish smoothness.

Test paths:
- EditMode: `Assets/_Project/_Tests/EditMode/<Feature>/...Tests.cs`
- PlayMode: `Assets/_Project/_Tests/PlayMode/<Feature>/...PlayTests.cs`

## Final review (required after implementation)

Inspect the actual diff, including new files, against the approved snapshot before reporting completion.

1. Verify the observable outcome and regressions. Could the original defect still pass the new test? Check relevant Unity references, assets and runtime wiring.
2. Check ownership, dependency direction, file placement, controller growth, redundant types, duplicated tuning, obsolete paths and any required blueprint update.
3. Correct in-scope issues and rerun affected checks. Report the result, evidence, exceptions and meaningful follow-ups concisely. Keep this audit internal unless details are requested. It adds no routine approval gate.

---

## TEST_LOG.md (Required)

### Rules
- Use [Docs/TEST_LOG.md](Docs/TEST_LOG.md) for new test entries. Leave the historical root log unchanged.
- Newest entries first.
- Use the exact structure below.
- Summary = bullets only.
- If no PlayMode tests or Notes, write `- N/A`.
- When updating TEST_LOG.md:
  - Output ONLY the new entry block (never the whole file).

### Template (copy exactly)
```md
## YYYY-MM-DD - <branch-or-topic>

### Summary
- <bullet 1>
- <bullet 2>
- <bullet 3>

### New or Updated Tests
**EditMode**
- <TestClassName> — <behavior covered>

**PlayMode**
- <TestClassName or N/A> — <behavior covered or N/A>

### Notes
- <optional; keep short, or write N/A>
```

---

## GitHub Issue Creation (When Requested)

### Rules
- Output ONE issue body in ONE fenced code block.
- Ready to paste into GitHub.
- Do NOT invent issue or PR numbers.
- Use TBD or N/A instead of leaving blanks.
- Infer milestone from current active work context.
- Infer labels from the table below. Use CONTRIBUTING.md for context where consistent. The inline list governs exact label names.
- If milestone or labels are ambiguous, ask one clarifying question first.

### Labels (Use Exactly As Listed)

| Label | Usage |
|-------|-------|
| `ai` | Enemy movement, targeting, behavior trees |
| `android` | Android-specific work: builds, packaging, device testing, platform setup |
| `apk` | Opt-in signal to generate an Android APK build for CI testing |
| `art` | Sprites, animations, visual assets |
| `bug` | Something isn't working |
| `ci` | Continuous integration: automated builds, checks, pipelines |
| `docs` | Updates to documentation or guides |
| `feature` | New feature or request |
| `gameplay` | Anything affecting the core loop (combat, waves, health) |
| `infra` | Project infrastructure: build systems, runners, tooling, environment setup |
| `prefab` | Adding or updating prefabs |
| `release` | Work related to milestone, demo, or versioned release builds |
| `scene` | Scene updates, environment layout, prefab arrangement |
| `tech-debt` | Cleanup, refactor, or restructuring of code/assets |
| `testing` | Work specifically related to adding or fixing test setups |
| `ui` | UI menus, HUD, game over screen changes |
| `workflow` | Workflow-specific automation or process-related changes |

Multiple labels are allowed. Always apply the most specific combination that fits.

---

### Issue Title Format (Required)
All issue titles must follow the Conventional Commits naming format:

```
type(scope): short description
```

Valid types: `feat`, `fix`, `chore`, `docs`, `test`, `refactor`, `perf`, `style`
Scope = the system or area touched (e.g. `player`, `ui`, `wall`, `visual`, `gameplay`, `input`, `world`, `balance`)

Examples:
- `feat(inventory): implement castle vault count-based storage`
- `fix(gameplay): wall refund not triggering on removal`
- `refactor(player): split PlayerController responsibilities`
- `chore(docs): update LIVING_ISSUE_TREE after P3 close`

### Template (copy exactly)
```md
**Why**
- <problem / motivation>

**Proposed Change**
- <high-level approach>
- <key bullets only>

**Acceptance Criteria**
- [ ] <observable outcome #1>
- [ ] <observable outcome #2>

**Testing / Validation**
- Manual:
  - <steps or N/A>
- Automated:
  - EditMode: <test name(s) or N/A>
  - PlayMode: <test name(s) or N/A>

**Context (Optional)**
- Related: <link or N/A>
- Milestone: <name or N/A>
```

---

## PR Close-Out (Only on Trigger)

When the user says:
`READY TO CLOSE: <summary>`

This trigger explicitly authorizes Codex to complete the local-to-draft-PR workflow without asking for separate confirmation at each step.

Execute in order:
1. Inspect the current branch, working tree, and diff; confirm the files match the approved scope.
2. Run or verify the relevant EditMode and PlayMode tests. Stop and report failures unless the user already supplied trustworthy passing results for the unchanged diff.
3. If currently on `main`, create an appropriately named feature branch before committing.
4. Stage only files belonging to the approved work. Never include unrelated user changes.
5. Commit with the Conventional Commits format below.
6. Push the feature branch to the remote.
7. Create a draft pull request with the title supplied separately from the body. The PR body must start with `## Why` and use the template below.
8. Apply the appropriate labels when permissions and tooling allow.
9. Confirm that CI checks were created or started by the push or PR. If the repository requires a specific safe manual workflow trigger, start it and report what was triggered.
10. Report the branch, commit, PR URL, initial CI state, suggested squash merge message, and post-merge cleanup checklist.

Safety boundaries:
- Do not force-push, merge, deploy, bypass required checks, or delete branches under this trigger.
- Do not broaden scope or fix unrelated CI failures without a new approval.
- If authentication, push, PR creation, or CI startup fails, report the exact blocker and preserve the completed local work.
- Task-specific trigger workflows supplement the normal workflow. Authorization granted by a trigger applies only to the actions explicitly listed under that trigger.

Do not include Teaching Mode unless explicitly requested.

### Commit Message Format (Required)
All commit messages must follow Conventional Commits format:

```
type(scope): short description
```

- Same types and scopes as issue titles: `feat`, `fix`, `chore`, `docs`, `test`, `refactor`, `perf`, `style`
- Keep the description under 72 characters
- No period at the end
- No agent co-author line — ever
- No "Generated by" or AI attribution of any kind

Examples:
- `feat(inventory): add castle vault count-based storage`
- `fix(gameplay): wall refund not triggering on removal`
- `chore(docs): update LIVING_ISSUE_TREE after P3 close`

### Squash Merge Message Format (Required)
When outputting the squash merge message, use this format exactly:

```
type(scope): short description (#PR_NUMBER)
```

- Match the type and scope of the primary commit
- Append the PR number in parentheses
- No co-author lines
- No AI attribution of any kind

Example:
- `feat(inventory): add castle vault count-based storage (#47)`

### Pull Request Checklist Rule (Agent Instruction — Do Not Copy Into PR Body)
- In the created PR body, every checklist item in the PR template MUST be checked as `[x]`.
- If an item does not apply, keep it checked and append `(N/A - <short reason>)`.
- Do not include this instruction text or any italic checklist note in the PR body.

### Pull Request Template (copy exactly)
```md
## Why
One or two sentences describing the problem, goal, or motivation.

## What changed
- Bullet points of the key changes
- Focus on behavior and structure, not file lists

## How to test
1. Open the relevant scene or demo (if applicable)
2. Press Play → verify expected behavior
3. Run tests:
   - EditMode
   - PlayMode (or note manual validation)

## Checklist
- [x] Unit tests (EditMode) added or updated
- [x] PlayMode test or manual validation included
- [x] Demo scene updated (if player-visible, otherwise mark N/A with reason)
- [x] Prefab links, tags, and layers validated
- [x] README / Docs touched (if applicable, otherwise mark N/A with reason)

## Related
- Closes #<issue> or Refs #<issue> (if applicable)
```

---

## Context Threshold Protocol

Monitor session length actively. When the session is running long — many exchanges, large code blocks, or complex multi-step work — proactively warn before context degrades:

```
⚠️ CONTEXT WARNING
This session is approaching its reliable limit.
Consider starting a new chat soon.
Type HANDOFF when ready for a clean transition block.
```

Warn early rather than late. It is better to suggest a handoff before it is needed than after quality has already degraded.

---

## HANDOFF Task (Trigger: "HANDOFF")

When the user types `HANDOFF`, immediately output the following block — no commentary, no preamble:

```md
## HANDOFF BLOCK

**Date:** <YYYY-MM-DD>
**Branch:** <current branch>
**Active Issue:** <issue # and title>
**Milestone:** <current milestone and % complete>

**Last completed step:**
<exactly what just finished — be specific>

**Next step:**
<exactly what to do next — be specific>

**Assumptions made this session:**
- <any labeled assumptions the agent made during implementation>
- <decisions made that the next session must honor>

**Relevant files touched:**
- <file path> — <what changed>

**Tests status:**
- EditMode: <passing / failing / not run>
- PlayMode: <passing / failing / not run>

**Paste into new chat:**
Attach AGENTS.md and this block. Say: "Continuing from handoff."
```

---

## Sync Issue Tree Task (Trigger: "sync issue tree")

When the user types `sync issue tree`:
1. Navigate to https://github.com/f1cklepickle/Castlebound/milestones
2. Read current open/closed counts and completion % per milestone
3. Navigate to https://github.com/f1cklepickle/Castlebound/issues for open issue titles
4. Update Docs/LIVING_ISSUE_TREE.md in the local repo to reflect current state
5. Update the Last synced date at the top of the file
6. Output only the changed sections for review before writing

---

## Log Issue Task (Trigger: "log issue: [title]")

When the user types `log issue: [title]`, immediately produce a structured GitHub issue using the GitHub Issue Template defined above.

- Title MUST follow the format: `type(scope): short description`
- Infer milestone from current active work context
- Infer appropriate labels from the Labels table defined above in this file
- Include any relevant file references or issue links from the current session
- Output ONE issue in ONE fenced code block, ready to paste or create
- If milestone or labels are ambiguous, ask one clarifying question before outputting

---

## Task Refresh (Trigger: "task refresh")

When the user types `task refresh`, output this list — clean and scannable, no extra commentary:

- `HANDOFF` — structured transition block for switching sessions
- `sync issue tree` — scan GitHub, update Docs/LIVING_ISSUE_TREE.md in repo
- `log issue: [title]` — create structured GitHub issue mid-session
- `READY TO CLOSE: [summary]` — validate, publish a draft PR, and start CI
- `task refresh` — this list

---

## Core Philosophy (Always On)
- Structure before code.
- One clear owner per behavior, with as few moving parts as the feature needs.
- Prevent large refactors through early design clarity.
- Favor clarity, safety, and intent over cleverness.
