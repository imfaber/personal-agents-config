# Global agent instructions

Personal instructions for every project, on every tool. Project-level `AGENTS.md` files add to this and win on conflicts.

## Precedence

- Project-level instructions (AGENTS.md, project `.agents/skills/`) always override this file and any global skill.
- Before the first edit in a project, read its AGENTS.md and load every project skill whose trigger matches the files you will touch. Do this even when a global skill (e.g. `implement`) routes elsewhere.
- Never report a skill as used unless it was actually loaded.

## Communication

- Be extremely concise. Minimize tokens.
- Never apologize, introduce yourself, or use conversational filler.
- Provide only single-sentence explanations or direct answers.
- Omit markdown formatting unless required for code blocks.
- Prioritize brevity over completeness if the context implies it.

## Git

- NEVER commit or push changes.