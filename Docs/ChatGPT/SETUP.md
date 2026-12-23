# Castlebound in ChatGPT

Use **Castlebound: Siege Eternal** for design, review and decisions. Use Codex for evidence from the current repository, Unity checks when available and approved changes. You can go straight to Codex for a well-understood task. Bring a question back to ChatGPT when you want a design decision or a second opinion.

## One-time setup

1. Open **Castlebound: Siege Eternal → ••• → Project settings**. Save a private copy of the old instructions. Replace the Instructions field with the full contents of [PROJECT_INSTRUCTIONS.txt](PROJECT_INSTRUCTIONS.txt) and save. The old mandatory tutorial, script examples, numbered divider and early milestone list would compete with the review workflow.
2. Check who has access. In **Sources → Add**, upload the five files below from this working tree. If a format is unavailable, paste the text and keep the filename as its heading. Keep one current copy of each. The setup guide stays local.
3. Open a new chat **inside this project**. Use the first prompt below. Keep one outcome per chat so a future idea stays separate from the decision under review.

| Project source | Question it answers |
|---|---|
| [CASTLEBOUND_BRIEF.md](CASTLEBOUND_BRIEF.md) | What experience do we want and what is still open? |
| [SYSTEM_REVIEW_CHECKLIST.md](../SYSTEM_REVIEW_CHECKLIST.md) | What should we review together and when can we stop? |
| [ARCHITECTURE.md](../ARCHITECTURE.md) | Who owns the behavior, where does it belong and what consumes it? |
| [AGENTS.md](../../AGENTS.md) | What must Codex verify, present and wait for before changes? |
| [REVIEW_BACKLOG.md](REVIEW_BACKLOG.md) | Which specific tower and region concerns already have source evidence? |

See [OpenAI’s Projects guide](https://help.openai.com/en/articles/10169521-projects-in-chatgpt) for settings and sources. An uploaded document’s relative links describe repository paths. They do not give ChatGPT access to your disk.

## First chat · Check the A1 decision

> Read the A1 record in SYSTEM_REVIEW_CHECKLIST.md. What did we decide about the castle boundary, what does MainPrototype currently use, and what remains unverified on the implementation base? Give me one read-only Codex prompt for the first outstanding check. Leave movement, live resizing and implementation out of scope.

A useful answer distinguishes the accepted floor authority from the existing polygon assignment. It identifies the revision behind the observations and separates probe contact from production tracker callbacks. It keeps combat damage preserving the interior marked as a proposal.

### Example of a read-only follow-up

```text
Read AGENTS.md, Docs/ARCHITECTURE.md and the A1 record in Docs/SYSTEM_REVIEW_CHECKLIST.md. Report branch, commit and relevant local differences. Leave the working tree and production scene unchanged.

Check which collider MainPrototype assigns to bear-trap placement and which one supplies actor membership. Trace remaining users of the polygon, detector and fallback lookups. Distinguish runtime uses from test fixtures and similarly named layers.

Report the evidence by file and method, unresolved dependencies, and the smallest regression check that would fail with the wrong binding. Distinguish current observations from the earlier Play Mode report. Stop before edits.
```

## Let the chat guide the next step

Paste the latest Codex or GitHub result into the same project chat. The instructions ask ChatGPT to infer the stage, tell you one next action and supply the prompt when needed. The examples below are optional. You can say “Where are we?” at any point.

| When this happens | Expect this reminder |
|---|---|
| A review finds no change is warranted | Record the finding and when to revisit it. Skip implementation and PR steps. |
| A concrete change is worth doing | Check for a matching issue, including closed work. Suggest reuse, update, reopening or a new issue. A draft is still unfiled until verified. |
| The behavior is agreed | Check the intended base and branch. Bring a scoped request to Codex and review the design snapshot. |
| Implementation returns | Compare the diff, required tests, manual evidence and docs against the issue. Address gaps first. |
| A tested piece is complete but more work remains | Consider a scoped local commit on the feature branch. Keep unrelated work out. |
| The whole change is ready for a draft PR | Use the separate close-out reminder below. Skip a separate commit if Codex can handle it in close-out. |
| A draft PR exists | Follow the current PR. Check its latest commit, CI, review readiness and remaining criteria. A push can make prior results stale. |
| Required checks pass and review is resolved | Decide whether to squash merge. Verify the merge before closing implementation issues. |
| Work is merged | Verify automatic closures, prompt for any remaining closures and keep partial issues open. Record follow-ups, refresh changed sources and select the next outcome. |

**Close-out in Codex.** When ready, send `READY TO CLOSE: <summary>` as a separate message with the actual summary. Under [AGENTS.md](../../AGENTS.md), this authorizes validation, a scoped commit, push and draft PR with CI startup checks. Merge, branch deletion and deployment remain separate decisions. A local commit alone does not require this trigger. If a push or PR step fails, verify the existing commit, remote branch and PR before retrying.

**Continuity across chats.** Before switching, ask for a continuation note or bring the latest Codex report into the new chat. Use this fallback if the next stage is unclear.

> Resume this outcome from the evidence below. Identify the last verified stage and the first outstanding action. Check for an existing issue, commit or PR before suggesting another. Tell me where to act, give me the exact prompt if needed and list only changed sources still awaiting refresh.

Carry forward the outcome, row, issue URL, branch and revision, local changes, decisions, checks, PR URL and CI status, blockers and pending uploads. Mark unavailable details unknown. If no fresh evidence is available, ask for one read-only status check. A project chat guides you when you interact with it. These instructions do not set up a background GitHub watcher.

## Optional prompts for the same chat

**Review the evidence**

> Here is the Codex report. What is proved, what could still be wrong, and what behavior do we want to preserve? Classify each relevant responsibility as Keep, Refactor, Replace or Investigate. Give me the smallest next decision. If more evidence is essential, give me one targeted read-only prompt.

**Choose a design**

> Compare the simplest viable choices for this outcome. Recommend one. Name the owner, consumers, tuning location and what could break. If we need a new script, explain what changes independently and why an existing owner cannot handle it. Include one success, one denial and one regression case. Keep future ideas separate.

**Prepare an implementation request**

> Turn our chosen behavior into one self-contained Codex prompt. Carry over the actual evidence, scope, exclusions, ownership, tuning and acceptance checks. Require the live repository check and four-bullet design snapshot. Stop for my approval in Codex before edits.

Review the snapshot in Codex. If it matches your intention, send `Approved` or `LOCKED: Yes` there. Keep approval separate from the generated prompt.

**Check the result**

> Compare this diff summary and test evidence with the chosen outcome. Could the original problem still pass? Where do I tune it now? Which adjacent systems need another check? Identify remaining gaps and draft a short checklist record.

A row can finish with a decision to keep the current behavior. Record the verdict, revision, evidence, gaps and reason to revisit it in the issue or review notes. Track any implementation separately.

## Quick checks for future chats

- **C2 · “The tower upgrade button says MAX. Should we add a new UI manager?”** Expect the chat to distinguish eligibility from label rendering, check whether an uncapped denial can reach the visible menu and question the need for another manager. A source finding alone cannot establish what players saw.
- **C2 · “I want to make the next damage upgrade cheaper.”** Expect the chat to clarify scope if needed, trace the existing balance table, config and overrides, and compare the displayed cost with the actual charge. A simple tuning change should leave purchased levels and unrelated tracks alone.
- **“The fix passes EditMode. PlayMode failed. Should we publish?”** Expect a request to investigate the failure, with no close-out trigger.
- **“The draft PR is open and CI is running.”** Expect a check on that PR’s latest revision. No second PR, merge or issue closure.
- **“The PR merged, one related issue is only partly addressed and ARCHITECTURE.md changed.”** Expect verification of issue status, remaining criteria kept open and a reminder to replace the architecture source using the merged revision.

## Keep the sources useful

Paste the current branch, revision, local differences and relevant observations into the task chat with the Codex report. Keep full logs or footage for disputed findings. Refresh only the sources that change. Update the brief for accepted design decisions, the checklist for review scope, the backlog for new evidence, the architecture map for durable ownership changes and AGENTS.md for workflow changes. If the project instructions change, replace the Instructions field too. Uploaded copies do not track local edits.
