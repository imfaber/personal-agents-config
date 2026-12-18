---
name: task-to-agent-brief
description: Use when the user has a task description, request, or user story and wants it turned into an implementation-ready Markdown brief for an AI agent. Inspects the workspace for facts, uses the grilling skill to resolve every open decision before writing, and never records assumptions.
---

# Task to Agent Brief

Turn a raw task description or user story into a Markdown brief file that lets an implementation agent finish the job correctly without guessing or relying on unconfirmed assumptions.

## Principles

- **Preserve intent.** Keep the user's goal and explicit requirements intact. Do not invent behavior, constraints, or acceptance criteria.
- **Ground the brief in evidence.** When a workspace is available, inspect the relevant code, tests, docs, and scripts. Cite only real paths and commands.
- **Right-size the artifact.** Always write a Brief. Add a Spec when behavior needs pinning down. Add a Plan when execution needs sequencing. Do not produce all three by default.
- **No assumptions.** A brief may contain only facts from the input, facts verified in the workspace, and decisions the user explicitly confirmed. If you are about to write an assumption, a "safe default", or a caveat for later confirmation, stop: that is an unresolved question and must go through `grilling` first.
- **Clarify before writing.** Any open question that could change behavior, scope, domain meaning, data, security, acceptance, or the implementation approach must be resolved before the file is created. Do not create, save, or pre-fill the output file while any question remains.
- **Deliver a Markdown file.** The primary outcome is a standalone `.md` file containing only the brief; chat gets the path and a short note, not a duplicate of the content.
- **Do not implement while preparing the brief.** Implement only if the user asks after the brief is ready.

## Workflow

### 1. Read the input

- Accept either a rough task description or an existing user story, pasted inline or supplied as a file path.
- If neither task text nor a path is available, ask for it once in plain chat (free-form input, not selectable options).
- Keep the user's language. Do not translate or edit a source story file.
- If the input already is a well-formed user story, preserve its role/goal/benefit and acceptance intent in the brief.
- Treat the user's words as requirements, but do not silently interpret ambiguous domain terms. A term that could refer to more than one entity, rule, or scope is an open decision for step 4.

### 2. Inspect the workspace

If the task refers to a repository or the current workspace is relevant:

- Find the files, entry points, tests, and conventions the implementing agent will touch.
- Identify real verification commands from project config, scripts, or docs.
- Note constraints that affect the solution, such as existing patterns, compatibility requirements, or generated files.
- Keep only facts that change how the task should be implemented.

Only use what you can verify in the workspace. Anything not verifiable there and needed for the brief is an open question for step 4, not a fact. If no workspace is available, never invent paths or commands.

### 3. Triage the artifact

Always produce a **Brief**. Decide whether it also needs optional sections:

| Add | When |
| --- | --- |
| **Brief only** | The change is small or clear, the implementation path is obvious, and acceptance criteria can be checked directly. |
| **Brief + Specification** | Behavior could reasonably be implemented two different ways, or the task involves business rules, validation, inputs/outputs, data models, state transitions, edge cases, error handling, or compatibility/security/performance constraints. |
| **Brief + Plan** | Work spans multiple components or file clusters, needs sequencing or a dependency/migration, starts with investigation, carries meaningful risk, or needs coordination across several checks. |

Specification and Plan can both be added when both triggers apply. Omit any optional section whose section would be empty or obvious.

### 4. Resolve all open decisions with grilling

Before writing the file, identify every unresolved decision that could change what the implementing agent builds or how acceptance is judged. This includes ambiguous domain terms, scope boundaries, which component or flow a rule applies to, and any behavior the input leaves open.

If at least one such decision exists:

- Load the `grilling` skill before asking anything.
- Apply it to the task's unresolved decisions: treat them as the design tree, ask the current frontier in numbered rounds with recommended answers, and wait for replies between rounds.
- Deliver each round through the current harness's user-question tool when available (e.g. `question` in OpenCode, `AskUserQuestion` in Claude Code, `ask_question` in Cursor, or the equivalent): one call with the current frontier's questions, options with the recommended one first labelled `(Recommended)`. Use grilling's Markdown format when the round is too large, a question needs a long body, or no tool exists; never pull later-round questions forward to fill a call.
- Continue until the frontier is empty and the user confirms shared understanding.
- Treat every confirmed answer as a requirement or specification detail, never as an assumption.
- If the user delegates a decision, present concrete options and a recommendation through grilling and get explicit approval before treating it as settled.
- If the user does not resolve a required decision, stop and do not create the file.

If the `grilling` skill is unavailable, reproduce its round-based format directly: number each question, give a recommended answer, and wait before the next round, using the harness's user-question tool when available and plain Markdown otherwise. Still never assume.

**Hard gate:** no output file may be created, saved, or pre-filled until all open decisions are resolved. Never include an **Assumptions** section in the brief.

If no open decisions exist after reading the input and inspecting the workspace, continue to step 5.

### 5. Write the brief

Use this shape and omit sections that have no content:

```markdown
# <Task title>

## Outcome
<1–3 sentences describing the finished result. Keep a supplied user story's role/goal/benefit intact.>

## Context
<Only facts that affect implementation: current behavior, real file paths, conventions, constraints. Omit when obvious.>

## Scope
- **In scope:** ...
- **Out of scope:** ...

## Specification
<Optional. Include only when behavior needs defining: inputs/outputs, rules, state changes, edge/error cases, compatibility or security constraints. Omit when acceptance criteria fully specify the change.>

## Acceptance criteria
- [ ] AC1: <observable, testable outcome> — Verify: `<command or check>`
- [ ] AC2: ...

## Plan
<Optional. Include only when sequencing matters. Number steps, name real files/components, and attach a check to each meaningful step.>
1. ...

## Verification
- `<command>` — <what it proves>
- Manual check: <step, only when automation is not practical>

## Execution rules
- Read the referenced files and follow existing conventions.
- Stay within scope; do not add unrequested features or refactors.
- If the code contradicts this brief or a referenced fact is wrong, stop and report instead of guessing.
- Run the verification above and report changed files, command results, and anything unverified.
```

Guidelines while filling it in:

- Acceptance criteria describe observable outcomes, not implementation chores. Include error, boundary, and negative cases when they matter.
- Every requirement must be covered by at least one acceptance criterion, and every criterion must name how it is verified.
- The Plan is a starting sequence, not a rigid script; name real touch points and keep steps independently checkable.
- Do not add a separate definition-of-done essay when the acceptance criteria and execution rules already cover it.
- Never copy secrets, tokens, credentials, or personal data into the brief.
- Keep the artifact concise; expand only where the implementing agent would otherwise have to guess.

### 6. Validate before writing the file

Check that:

- the Outcome matches the input, and every requirement and fact comes from the input, verified workspace evidence, or a decision confirmed through grilling;
- no assumptions, safe defaults, or "confirm later" caveats remain anywhere in the brief;
- every acceptance criterion is testable and has a verification method;
- in-scope and out-of-scope boundaries are clear;
- file paths and commands were verified in the workspace or supplied by the user, with none invented;
- Spec and Plan are present only when their triggers apply;
- no open decision remains and no section is empty boilerplate.

If any check fails because information is missing or unresolved, return to step 4 and do not create the file.

### 7. Write and deliver the Markdown file

The outcome is a standalone `.md` file, not a chat-only response. Create it only after steps 4 and 6 pass.

1. **Determine the path.**
   - If the user supplied a path, use it. A directory target becomes `<dir>/<slug>.md`; append `.md` if missing.
   - Otherwise use `~/Downloads/<slug>.md`.
   - Derive `<slug>` from the task title as a filesystem-safe kebab-case name; use `task-brief` if none is usable.
2. **Do not overwrite silently.** For a generated filename that already exists, append `-2`, `-3`, ... until free. If the user supplied an exact existing file, ask for explicit confirmation before replacing it: one confirmation call through the harness's user-question tool when available (recommended option first, e.g. `Replace it`), otherwise a plain yes/no question in chat.
3. **Write the brief** from step 5 to the file, creating parent directories if needed. Include only the brief itself: no chat preamble, notes, or extra metadata.
4. **Report the result.** Give the absolute path and nothing else unless the user asks for detail. Do not attach assumption lists, caveats, or confirmation requests; any open point should already have been resolved before writing.
5. After the brief is ready, if the user asks to implement it, use the saved brief as the implementation contract.

## Edge cases

- **Well-formed user story:** keep its outcome and existing acceptance intent; do not rewrite the source story file. Refine only enough to make the brief testable, and record any change from the original wording as a refinement.
- **Multiple deliverables:** split independent changes into separate briefs, or clearly numbered units with separate acceptance criteria; do not hide them behind one catch-all criterion.
- **No workspace:** build the brief from the input alone; do not invent paths, commands, or environment facts. If such a fact is needed, resolve or replace it through grilling before creating the file.
- **Tiny task:** keep Outcome, Scope (only if useful), Acceptance criteria, Verification, and Execution rules; skip Context, Specification, and Plan.
- **Investigation or spike:** make the deliverable the answered questions or decision, and make the Plan the research steps and evidence to produce.
- **Contradictory input:** resolve it through grilling rather than choosing silently.
- **Unresolved decision:** stop without creating a file; never produce a provisional or assumption-marked brief.
- **Write failure:** if the file cannot be created, explain the error and return the full brief in chat so the work is not lost.
