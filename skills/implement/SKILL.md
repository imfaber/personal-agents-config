---
name: implement
description: Use when asked to implement a brief, spec, plan, feature, or change in a codebase in any language. Inspects the workspace to detect the stack, loads the matching language skill (for example c-sharp or c-sharp-net-framework), implements within scope, and verifies the result.
---

# Implement

Turn a supplied brief, spec, plan, or task into finished code by selecting and following the language skill that matches the project being changed.

## Workflow

### 1. Read the request

- Accept the brief/spec/plan inline or as a file path; read the whole file before touching code.
- Extract: Outcome, Scope (in/out), Specification, Acceptance criteria with their verification commands, Plan steps, Verification commands, and Execution rules. If given only a short task, treat that as the contract and derive observable checks.
- If no task or requirement is provided, ask for it once; do not invent work.
- If the input contradicts itself, references missing files/facts, or leaves a behavior-changing decision open, stop and report instead of guessing.

### 2. Detect the stack and select the skill

**First, project rules win.** Read the project's `AGENTS.md` (and any nested one) and load every project-level skill (`.agents/skills/`) whose trigger matches the files you will touch, plus any pre-edit step it requires (e.g. a scope classification/plan). Project-level skills and instructions override the global language skills below; load the global ones only as a supplement where the project is silent.

Inspect the workspace files touched by the task (project manifests, config, existing source and tests).

| Signal in the target project | Load skill |
| --- | --- |
| `*.csproj` targeting `net8.0`/`net9.0`/`net10.0`/`netstandard2.1`, SDK-style, `PackageReference` | `c-sharp` |
| `*.csproj` targeting `net48`/`net472`/`net462`/`netstandard2.0`, legacy non-SDK csproj with `packages.config`, ASP.NET MVC 5 / Web API 2 / Web Forms / WCF / EF6 | `c-sharp-net-framework` |
| `tsconfig.json` / `package.json` with TypeScript (when a matching skill exists) | that TypeScript skill |

Rules:

- Pick per subproject/package, not once per repo. A mixed solution loads every needed skill; for multi-targeted projects (`net48;net10.0`) satisfy the stricter target and load both.
- Check `<LangVersion>`, compiler toolset, and existing code before using newer syntax on legacy projects.
- Project conventions (`.editorconfig`, analyzers, lint rules, existing patterns, naming) override skill guidance.
- If no matching skill exists for the detected stack, implement using the project's own conventions and tooling, and note in the report that no language skill was loaded. If the stack cannot be determined, look at the most relevant files before asking.
- Load each selected skill with the skill tool before writing code, and follow it.

### 3. Implement

- Follow the brief's Plan order when present, checking each step as it passes its check.
- Stay within scope: no unrequested features, refactors, dependency bumps, or formatting churn.
- Match existing structure, naming, and test style; add or update tests needed for the acceptance criteria.
- Use verified build/test/lint commands from the brief or project config; never invent commands.

### 4. Verify

- Run the brief's verification commands and any checks needed for uncovered acceptance criteria.
- Never claim success on an unrun check. If a command cannot run (missing SDK, private dependency, no harness), record the exact reason.
- Re-read the requirements and confirm each acceptance criterion is met.

### 5. Report

Keep it short:

- Skill(s) selected and why.
- Changed/created files.
- Verification commands and results mapped to each acceptance criterion.
- Anything unverified, blocked, or deviating from the brief.

## Rules

- Never commit or push; leave changes in the working tree.
- Do not edit the brief file itself.
- If implementation shows the brief is wrong or incomplete, stop there and report rather than silently diverging.

## Edge cases

- **Plan-only brief:** treat steps as requirements; infer observable checks from the Outcome, and confirm criteria if unclear.
- **Multi-language repo:** route each change to its own subproject's skill.
- **No test project:** verify by build plus any manual checks; do not add a test project unless asked.
- **Missing tooling:** attempt the documented command; report the blocker instead of installing tools unasked.
- **Future language skills:** extend the selection table with the new manifest signals; no workflow changes needed.
