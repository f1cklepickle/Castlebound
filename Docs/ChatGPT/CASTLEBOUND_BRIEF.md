# Castlebound: Siege Eternal | Design brief and decisions

**Scope** — This brief records design decisions. The [architecture map](../ARCHITECTURE.md) describes the current wiring on the `ab3c471` base. The [A1 review](../SYSTEM_REVIEW_CHECKLIST.md) records separate Play Mode observations from `b3672b5` with local changes. Verify the current checkout before asserting implementation or release status.

## What the player does

Castlebound is an Android-first, top-down 2D siege survival prototype built in Unity 2022.3.62f2. The player fights waves, repairs gates, collects loot and invests in the castle. A useful design question is whether the player can see how a decision between waves changes what happens during the next attack.

Keep the medieval setting and strategic survival focus. Harrison is a solo developer learning Unity on Windows with VS Code, Aseprite and AI-assisted art. Prefer readable mobile controls and feedback. Desktop input supports development. iOS is a later possibility. Use plain language and explain a new concept where it helps a decision.

- **Prepare.** Choose where to invest limited resources. Build on tower plots and upgrade defenses in the pre-wave phase. Keep costs, availability and consequences legible on a phone.
- **Defend.** Move, fight and respond to pressure at the gates. Keep combat feedback readable even when several enemies converge.
- **Recover.** Make it clear what the player has equipped, what the backpack carries and what has reached the castle vault. Protect item counts and explain denied actions.
- **Learn from a run.** Help the player understand what failed and what choice to try next.

Use the playable prototype to answer concrete design questions. Larger world-building ideas, lore and post-prototype progression from older discussions remain possibilities unless the developer confirms them.

## Current focus

Use `SYSTEM_REVIEW_CHECKLIST.md` to pick one outcome. The A1 review established the intended castle boundary. The placement change still needs its own approval and validation. C2, tower construction and upgrades, is an independent option when the player goal concerns towers. Consult `REVIEW_BACKLOG.md` for specific leads on A2 and C2.

**Castle shape.** Harrison wants players to influence the castle’s size and shape as they progress. Painted floor defines the intended prototype interior. Adding a floor module should change the answer to “is this castle floor?” without requiring a second boundary edit. Each action still owns its permissions. For example, a bear trap requires clear, unoccupied outside ground.

**Future construction requirements.** Accept a proposed layout only when all flooring forms one connected area and walls and permitted entrances enclose it. Diagonal connections, wall generation, expansion costs, saving, relocation and the treatment of occupied plots and upgrades still need design decisions.

**Proposal awaiting confirmation.** If a gate breaks during combat, physical access would change while the committed castle footprint would remain intact.

**Ease of tuning.** A designer should be able to locate a cost, range or cadence, change it in one intended place and predict which instances change. For example, trace tower pricing from the relevant balance data and config to the displayed amount and actual deduction. Keep a purchased tower’s current levels separate from shared tuning data. Check for scene and prefab overrides before recommending a new field.

**Towers.** The current code models separate damage, fire-rate, health and range upgrades per tower. Gold, wave phase, plot occupancy and per-track limits matter. Other resources and level requirements are ideas. Before designing unlocks, clarify what earns the level, what the player can see and what prevents a purchase. Do not assume a player level, castle level or tower tier.

**Castle region.** The original need was enemy targeting. Other features now use region information too. Distinguish an actor’s membership, whether a proposed location is inside the footprint, and whether a particular action is allowed. For example, shop access currently considers both location and wave phase. That does not establish a universal rule for every building action.

**Enemy movement.** Parked at the developer’s request. The experimental branch and its checkpoints contain work outside the documentation base. Older recordings and code paths may differ from the live build. A potential reset, shared flow fields and third-party navigation were discussed. No replacement algorithm has been chosen.

## Decision record

| Standing direction | Why it matters | Revisit when |
|---|---|---|
| Use painted floor geometry as the prototype’s shared interior boundary. | Actor and placement queries can follow one edit while retaining their own rules. | A persistent, player-edited layout needs a different owner. |
| Keep four responsibilities separate. Geometry owns the committed footprint. Construction validation checks proposed layouts. Progression owns the requirements for making changes. Presentation displays the results. | Changing an unlock or preview should leave the castle boundary intact. | A new construction feature changes who makes or applies a decision. |
| Check floor connectivity and enclosure by walls and permitted entrances when accepting construction. | A proposed expansion must form one defensible castle. | The first expansion design defines valid connections and entrances. |
| Use ChatGPT for independent design review and Codex for repository investigation, implementation and verification. | Each review should say what was actually inspected and what still needs proof. | The available tools or the developer’s preferred workflow change. |
| Consult `AGENTS.md` for the workflow and `ARCHITECTURE.md` for ownership. Improve boundaries as features change. | Existing folder locations can reflect earlier responsibilities. Large moves introduce avoidable Unity reference risk. | A deliberate migration or shared contract change is proposed. |
| Evaluate behavior separately from implementation. | A mechanic can be enjoyable even when its wiring needs replacement. | New playtest evidence changes the desired outcome. |
| Leave movement work parked while reviewing other systems. | Maintain focus and avoid carrying experimental assumptions into unrelated features. | The developer explicitly resumes movement work. |

For a new decision, record the date, choice, reason, affected owner and what would justify revisiting it. Keep proposals out of the decision table until accepted. Send durable ownership changes back to Codex for the repository blueprint.

## Evidence to bring into a new chat

A small change usually needs only the goal and the latest Codex findings. For contested behavior, add the branch, commit, local differences, relevant code or prefab details, reproduction steps, expected and observed results and test status. Identify older evidence by its date. Avoid uploading entire histories when one example settles the question.
