---
name: correct-text
description: Use when the user wants a text corrected — grammar, spelling, typos, punctuation, agreement, word choice — and returned as both an informal and a formal version in the same language as the input. Never translates, never changes meaning or facts.
---

# Correct Text

Correct a text and return two versions of it: **informal** and **formal**.
Both versions stay in the language of the input text.

Three hard rules apply to everything below:

1. **Same language as the input.** Never translate, transliterate, or switch
   language — not in the corrected text, not in the version labels, not in the
   summary of changes.
2. **Fix, don't rewrite.** Correct grammar, spelling, typos, punctuation,
   capitalization, agreement, and clearly wrong word choices. Do not restructure
   the text, change its tone beyond the requested register, shorten it, expand
   it, or "improve" it stylistically.
3. **Preserve meaning and facts.** Keep names, numbers, dates, units, links,
   code, quotes, and technical terms exactly as written. Never add information
   that is not in the input.

## 1. Get the text

If the user already supplied the text, use it. If not, ask for it in one short
message and wait — do not invent an example or guess what they meant. The text
is free-form, so ask in plain chat rather than behind selectable options. If a
genuine either/or choice comes up later, use one call to the current harness's
user-question tool (`question` in OpenCode, `AskUserQuestion` in Claude Code,
`ask_question` in Cursor, or the equivalent) with your recommended option first
marked `(Recommended)`; if no such tool exists, ask in plain Markdown.

## 2. Correct it once

Produce a single corrected base text with the smallest edits that make it
grammatically correct and idiomatic:

- Fix spelling, typos, diacritics, and punctuation.
- Fix grammar: verb forms, tense, agreement, case, articles, prepositions,
  word order.
- Fix obvious wrong-word slips (e.g. their/there, its/it's) and duplicated or
  missing words.
- Keep the author's structure, paragraph breaks, lists, and formatting.
- Keep the author's voice: if the text is already casual, keep it casual in the
  informal version.

If a sentence is genuinely ambiguous, correct it in the most literal reading and
flag it under "Notes" instead of guessing at the intended meaning.

## 3. Build the two versions

Both versions carry the same corrected content; only the register differs.

**Informal** — how a person writes to a friend or close colleague:

- Keep or introduce contractions and casual connectors.
- Use the informal second person where the language distinguishes it
  (du/tu/tú/jij/ты …), plus everyday vocabulary.
- Short sentences, direct address, natural spoken rhythm.

**Formal** — how the same text reads in a professional email or document:

- No contractions; full verb forms and complete sentences.
- Formal second person where the language distinguishes it (Sie/vous/usted …)
  and formal vocabulary; avoid slang and filler.
- Polite, neutral, impersonal where the original allows it.

Do not make the formal version longer or more bureaucratic than needed, and do
not make the informal version sloppy or slangy if the original was neutral.

## 4. Output format

Write the answer in the input text's language. Translate the section labels to
that language too (e.g. `Informell` / `Formell` for German, `Informal` /
`Formal` for English, `Informale` / `Formale` for Italian).

```markdown
## Informal
<corrected text, informal register>

## Formal
<corrected text, formal register>

## Changes
- <short list of what was fixed: "spelling: recieve → receive", "agreement:
  ...", "punctuation: ...">
```

- Keep each version as one block so it can be copied with a single selection;
  reproduce the original line breaks and lists inside it.
- List only real corrections. If a version differs from the original only in
  register, say so instead of padding the list.
- Do not add commentary, praise, or explanations of grammar rules unless the
  user asks for them.

## Edge cases

- **No text provided:** ask for it; do not proceed.
- **Mixed languages in one text:** keep each part in its own language; do not
  unify them.
- **Text already correct:** say so briefly, still return both registers, and
  leave the "Changes" list empty or omit it.
- **Very short input** (a phrase or single sentence): still return both
  registers, even if they end up nearly identical.
- **Code, URLs, or quoted material:** leave untouched, even if it looks wrong.
- **User asks for only one register:** give just that one and skip the other.
- **User asks to save the result:** write it to a file only when asked, and
  report the absolute path.
