---
name: text-to-user-story
description: Use when the user wants a piece of text turned into a user story saved as a Markdown file in the Downloads folder. Asks for the title and the text, derives the filename from the title, keeps an existing story structure untouched, and never adds or invents concepts. When the text is not already a user story, it is organized into well-structured specifications instead of being forced into the story template.
---

# Text to User Story

Turn free text into a user story — or, when it is not already one, a
well-structured specification — as a Markdown file in the Downloads folder.

Two hard rules apply to everything below:

1. **Never add, remove, merge, or reinterpret a concept.** No invented roles,
   goals, benefits, acceptance criteria, priorities, estimates, personas,
   assumptions, translations, or grammar fixes.
2. **When in doubt, ask.** If the structure, the role/goal/benefit split, the
   target folder, or the filename is ambiguous, ask before writing anything.
   For a quick single-point clarification, call the current harness's
   user-question tool once — `question` in OpenCode, `AskUserQuestion` in
   Claude Code, `ask_question` in Cursor, or the equivalent — with the options
   and your recommended option first, marked `(Recommended)`. If several answers
   would unlock later questions, load the `grilling` skill and deliver each round
   the same way (or in its Markdown format when the round is too large for the
   tool). If no user-question tool exists, ask the same numbered question(s) in
   plain Markdown and wait for the reply. The exception is text that is simply
   not a user story: turn it into a well-structured specification (see step 2)
   and surface any open questions in the output rather than blocking on them
   first.

## 1. Collect the inputs

Ask for the **title** and the **text** before doing anything else. If the user
already supplied one of them, ask only for the missing one.

- Ask both in a single short message, e.g. "What title should the user story
  have, and what is the text?"
- The title and the text are free-form: request them in plain conversation,
  not through a selectable-options question tool.
- Never infer a title from the text, and never invent or pad missing text.

## 2. Check whether the text already is a user story

Treat the text as already structured when it contains a recognizable user story
shape, typically:

- a title or heading, and
- a sentence in the form "As a <role>, I want <goal>, so that <benefit>"
  (wording, order, and language may vary), optionally followed by acceptance
  criteria or other labeled sections.

**If it is already a user story:** keep it. Do not rewrite, reorder, shorten, or
"improve" it. Do not rename its sections or convert its wording to a canonical
template. Only fix Markdown that would otherwise render incorrectly, and mention
any such fix. Otherwise copy the text verbatim.

**If it is not a user story:** do not force it into the
"As a ..., I want ..., so that ..." template. Turn it into well-structured
specifications using only what the text already contains.

- If a role, goal, and benefit are all clearly present in the text, you may still
  use the canonical story sentence.
- Otherwise, organize the content under clear, neutral headings such as
  `## Context`, `## Problem`, `## Goal`, `## Requirements`,
  `## Acceptance criteria`, `## Edge cases`, and `## Out of scope`. Create only
  the headings that the text's content actually supports; never invent a section
  or fill it with new content.
- The outcome must read as structured specifications: every fact from the text
  belongs under a heading, in the original wording. You may move sentences to the
  matching heading, but do not rewrite, rephrase, summarize, or add facts.
- Where a needed element (role, goal, or benefit) cannot be found, do not stop and
  do not use placeholders. List the gap under `## Open questions` and ask the
  user once after showing the draft.
- Keep the original language. Do not translate.

## 3. Build the filename from the title

Derive the filename from the title; never ask the user to type a filename unless
the title produces an unusable one.

- Trim surrounding whitespace.
- Lowercase is not required, but keep the title's characters: do not translate
  or transliterate. Non-ASCII letters and digits are allowed.
- Replace runs of whitespace and `-`/`_` separators with a single `-`.
- Drop characters that are invalid in Windows filenames: `< > : " / \ | ? *` and
  control characters.
- Collapse repeated `-`, then trim leading/trailing `-` and `.`.
- If the result is empty, fall back to `user-story`.
- Append `.md`.

If the target file already exists, append `-2`, `-3`, ... until the name is
free. Never overwrite an existing file silently.

## 4. Write the file

- Target directory: the user's Downloads folder (`~/Downloads`, i.e.
  `%USERPROFILE%\Downloads` on Windows). If it does not exist, ask the user in
  plain chat where to save instead — do not create a different folder on your
  own.
- Write `# <title>` followed by the story or specification body from step 2. Add
  nothing else: no front matter, no metadata block, no trailing notes, no
  generated summary.
- Before writing, if anything was inferred rather than copied (for example which
  sentence became the goal), show the proposed content and filename and get a
  confirmation. Use one call to the harness's user-question tool when available
  (recommended first option `Write it as shown`, alternative `Let me revise`),
  otherwise a plain yes/no question in chat. When the body is verbatim and the
  filename is an obvious slug of the title, you may write directly.

## 5. Report the result

Tell the user the absolute path of the created file. If you changed anything
beyond verbatim copying, say exactly what changed and why.

## Failure and edge cases

- Empty or whitespace-only text: ask for the text again.
- Text in multiple languages: keep each part in its original language.
- Title that is only invalid characters: use `user-story.md` (with a numeric
  suffix if needed) and tell the user.
- More than one candidate user story in the text: ask whether to write one file
  per story or a single file (one user-question tool call when available, with
  your recommended layout first marked `(Recommended)`; plain chat otherwise),
  and ask in plain chat where to split.
