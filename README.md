# .agents

Personal agent configuration shared across projects and tools: global instructions plus reusable skills for OpenCode.

## Contents

| Path | Purpose |
| --- | --- |
| `global-agents.md` | Global instructions applied to every project (communication style, git rules, tooling mandates). |
| `skills/` | Reusable skills, one directory per skill with a `SKILL.md` entry point. |

### Skills

- `implement` — implements a brief/spec/plan/task by detecting the project stack, loading the matching language skill (e.g. `c-sharp`, `c-sharp-net-framework`), and verifying against acceptance criteria.
- `c-sharp` — modern C# / .NET (net10+, C# 14) guidance: Clean Code, SOLID, DDD, ASP.NET Core, EF Core, Blazor, testing.
- `c-sharp-net-framework` — C# on .NET Framework (net48/net472, C# 7.3): MVC 5, Web API 2, Web Forms, WCF, EF6, WinForms, MSBuild constraints.
- `correct-text` — corrects grammar, spelling and punctuation, returning an informal and a formal version in the input language.
- `github-pr-review` — reviews GitHub pull requests with the `gh` CLI, using batched comments and code suggestions.
- `grill-me` — stress-tests a plan or idea through focused questioning.
- `grilling` — runs a relentless multi-round design interview that maps decisions as a tree.
- `task-to-agent-brief` — turns a task description or user story into a repo-grounded Markdown brief for an AI agent, resolving open decisions with `grilling` and making no assumptions.
- `text-to-user-story` — turns free text into a user story saved as Markdown in the Downloads folder.

## Skill format

Each skill lives in `skills/<id>/SKILL.md` and starts with YAML front matter:

```markdown
---
name: <skill-id>
description: <when to use this skill>
---

# <Title>

<Instructions the agent follows when the skill is loaded.>
```

`name` matches the directory name and `description` states the trigger conditions, so an agent can decide when to load the skill without reading the whole file.

## Usage

Point your agent at this repository, or copy individual skill directories into the skills location your tool expects. Skills are plain Markdown and carry no runtime dependencies.

## License

MIT — see [LICENSE](LICENSE).
