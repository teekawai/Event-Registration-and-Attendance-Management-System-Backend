---
name: ai-usage
description: Record AI usage in the AI-Usage/ folder exactly as the project objective (section III) requires - AI tool register (template VII), chronological progress timeline (template VIII), complete prompt log, output evaluation, human verification record, contribution map, and the modified/rejected cases for the final report. Use after finishing a piece of work with Claude in this repo, when preparing a PR (/create-pr calls it), or when the user says "ghi ai usage", "log AI", "cập nhật AI-Usage", "AI evidence", or types /ai-usage.
---

# Record AI usage – SEvent

The project objective (section III) makes the AI-Usage folder mandatory and graded (1.0/10): every AI use must be disclosed **and verified by students**, and the final report needs ≥ 3 cases where an AI suggestion was modified or rejected. Folder layout and conventions: `AI-Usage/README.md`. Talk to the user in Vietnamese; entries are written in Vietnamese, template labels stay in English.

## Golden rules

- **Never invent the human part.** "Human evaluation", "Decision", "Human verification" and "Reflection" record what the user actually did or said in this session. If the user has not checked something yet, write `Chưa` / `Chờ <ai, việc gì>`. Never write a reflection for the user (`07-reflection.md` is theirs).
- **Modified/Rejected only when a human changed or rejected the AI's suggestion** (the user said no, chose another option, redirected, edited the output). Mistakes the AI caught and fixed itself go to *output evaluation* ("AI tự phát hiện"), not to Modified.
- **No secrets or personal data**: drop passwords, `Jwt:Key`, connection strings, tokens, real emails/phone numbers from prompts; replace with `[đã ẩn]`.
- **Exact vocabulary** from the objective: register decision `Accepted` / `Modified` / `Rejected` / `Learning only`; timeline decision `Accepted` / `Modified` / `Rejected` / `Deferred` (use `Deferred` while waiting for review).
- Prompts are copied **verbatim**, including short ones (`ok`, `1`) and answers to Claude's questions.

## 1. Who and which IDs

```bash
gh api user --jq .login
grep -ho 'AI-[A-Z]*-[0-9]\{3\}' AI-Usage/01-ai-tool-register.md | sort -u | tail -3
```

Member prefix: `teekawai` → `TUAN`, `the-daonm` → `DAO`; anyone else → ask their name once (`HIEN`, `KHAI`). Next ID = highest `AI-<PREFIX>-NNN` + 1. One ID per distinct piece of work (a PR, a review, a design decision, an explanation), not per message.

## 2. Collect from this session

For each piece of work: the prompts (verbatim), what Claude produced (files, PRs, commits, reviews), what the user decided or changed, what was verified (commands run and their results, CI, reviews) and what was **not** verified. Take PR/commit numbers from `gh pr list --author @me` / `git log`, not from memory.

## 3. Write the entries (same ID in every file)

| File | What to add |
|---|---|
| `03-prompt-log/<member>/<yyyy-mm-dd>-<tool>.md` | Append rows `P<nn>` (anchor `<a id="p<nn>"></a>`): verbatim prompt, short "AI làm", ID. Create the file with the same header as existing logs if new. |
| `01-ai-tool-register.md` | One row: `ID · dd/mm` · `Member · tool` · `Phase: purpose` · `[Pxx](link) · **Decision**: reason if Modified/Rejected` · `verification + PR/commit`. |
| `02-progress-timeline.md` | Under `## dd/mm/yyyy – <member> (<tool>)`: Initial state, AI action (tool + prompt ID), AI output, Human evaluation, Decision, Implementation (files/issue/PR/commit), Verification (tests and results), Reflection (lesson, may be `—`). |
| `04-output-evaluation.md` | Row: output · what is right · what was wrong/missing and **who found it** · remaining risk. |
| `05-human-verification.md` | Row: who · what they checked · result · evidence · what is still pending. |
| `06-contribution-map.md` | Row only for a new area of work (responsible member, AI's role, verifier, PR/ID). |
| `08-modified-or-rejected-cases.md` | Row for every Modified/Rejected decision: AI suggestion · what the human did · why · result. |

Phase names: Analysis, Design, Database, Backend, Frontend, XML/XSD, Reports, Testing, Deployment, Review, Process, Documentation, Learning.

## 4. Confirm and commit

1. Show the user the new rows (register + timeline + any 08 case) and ask them to confirm the human parts are accurate. Fix what they correct.
2. `grep -n -i -E 'password|jwt|secret|@gmail|@[a-z0-9-]+\.(com|vn)' AI-Usage` – nothing sensitive may remain (example domains like `example.com` are fine).
3. Commit separately from the code: `docs(ai): log AI usage for <topic>` with `Refs #<issue>`; put it in the PR of the work it describes, or in its own PR if the work is already merged.
