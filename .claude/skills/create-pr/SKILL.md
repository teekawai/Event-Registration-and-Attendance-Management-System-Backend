---
name: create-pr
description: Prepare and open a Pull Request in the SEvent Backend repo following the team process - verify branch and commits, scan for secrets, check PR size, make sure api-contract/schema/migration/tests come with the change, run the same checks as CI (format, build -warnaserror, tests + coverage), write the title and description from the PR template, push, create the PR with gh and watch CI. Use when the user says "tạo PR", "mở PR", "prepare PR", "push rồi tạo PR", "xong việc rồi", or types /create-pr.
---

# Create a Pull Request – SEvent Backend

Base rules: `/contribute` (`.claude/skills/contribute/SKILL.md`). Talk to the user in Vietnamese; the PR title is in English, the description in Vietnamese.

Go step by step. When a step fails, **stop, tell the user, fix it, then continue**. Never skip a step to go faster.

## 1. Branch and issue

```bash
git branch --show-current
git status -s
gh pr view --json url,number 2>/dev/null     # PR already exists for this branch?
```

- On `main` → never open a PR from `main`. Ask for the issue number, create `<type>/<issue>-<desc>` and move the unpushed commits onto it.
- Branch must match `^(feat|fix|docs|refactor|test|chore|ci)/[0-9]+-[a-z0-9]+(-[a-z0-9]+)*$`. Wrong and **not pushed** → `git branch -m <correct-name>`. Already pushed → create a correctly named branch from HEAD, push it, ask the user to delete the old one.
- Read the issue from the branch number: `gh issue view <n>` (title, description, FR/BR).
- A PR already exists → only push new commits and jump to step 8.

## 2. Uncommitted changes

Group changed files by purpose, propose the commit list to the user, commit after they agree. One purpose per commit, selective staging, Conventional Commits message with `Refs #<issue>`. Never commit `bin/`, `obj/`, `TestResults/`, `appsettings.*.json` with real values, or `.env`.

## 3. Sync with main

```bash
git fetch origin
git log --oneline HEAD..origin/main
```

- New commits on `main` and branch **not pushed** → `git rebase origin/main`.
- Branch already pushed → `git merge origin/main` (rebasing would require a force push, which is forbidden).
- Migration conflict (two new migrations): whoever merges later deletes their migration and regenerates it (`dotnet ef migrations remove`, then `add` again on top of `main`).

## 4. Review commits and diff

```bash
git log --format='%h %s%n%b' origin/main..HEAD
git diff --stat origin/main...HEAD
git diff --shortstat origin/main...HEAD -- . ':!**/Migrations/**'
```

- Every commit: `<type>(<scope>): <desc>`, one purpose, `Refs #<issue>`, no Claude co-author trailer or "Generated with Claude Code".
- Secrets: scan the diff for `Password=`, `Jwt:Key`/`Jwt__Key` values, connection strings, `.env`. Found → stop and tell the user.
- Size > ~400 lines (excluding migrations) → propose splitting before going on.
- Scope: nothing from the "KHÔNG làm" list in `doc/srs/00-overview.md`.

## 5. Required companions in the same PR

| Diff contains | PR must also contain |
|---|---|
| Controller / route / DTO change | `doc/api-contract.md` updated; Frontend team notified (link in description) |
| Entity or `Models/Configurations` change | exactly one new migration + `doc/database/sevent_schema.sql` (+ ERD) |
| Edit to a migration already on `main` | **not allowed** – revert, create a new migration |
| Logic for BR-22, 23, 24, 28, 29, 33, 34, 52…55 | tests named `Method_Condition_ExpectedResult` |
| New endpoint | `[ProducesResponseType]` for main codes + Postman request in `doc/postman/` |
| BR implemented | `// BR-xx` comment at the implementation |

Missing items → tell the user and add them (in their own commits) before continuing.

## 6. Run the CI checks locally

```bash
dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build --no-restore -c Release -warnaserror
dotnet test --no-build -c Release --settings coverage.runsettings --results-directory TestResults
dotnet tool restore
dotnet reportgenerator -reports:'TestResults/**/coverage.cobertura.xml' -targetdir:TestResults/coverage-report -reporttypes:'MarkdownSummaryGithub;Html'
```

All must pass. Note the line coverage from `TestResults/coverage-report/SummaryGithub.md` for the description and compare with `main` if the PR adds logic (coverage must not drop).

## 6a. AI usage

If Claude helped with this work (it usually did), run `/ai-usage` now: entries go into the same PR as a separate `docs(ai): ...` commit. Show the new rows to the user and let them correct the human parts before committing.

## 7. Title and description

- Title: Conventional Commits, ≤ 72 chars, describes the whole PR (it becomes the squash commit). Usually derived from the issue, e.g. `feat(registration): register for sessions with waitlist (BR-22, BR-23)`.
- Description (Vietnamese): read `.github/pull_request_template.md` and fill **every** section:
  - **Tóm tắt**: 1–3 sentences on what and why, then `Closes #<issue>`.
  - **Thay đổi chính**: bullets grouped by purpose.
  - **Liên quan**: FR / BR codes (from the issue, use case files, `// BR-xx` comments) and the Frontend PR link, or "Không".
  - **Cách kiểm tra**: commands run + results, coverage %; Swagger/Postman screenshots (Claude cannot take them – write "cần bổ sung ảnh Swagger/Postman" and remind the user).
  - **Checklist**: tick only what was actually verified.
- Write the description to a temp file in the scratchpad, not in the repo.

**Show the title, description, and the list of commits to be pushed; wait for the user's OK** before pushing.

## 8. Push and create

```bash
git push -u origin HEAD
gh pr create --base main --title "<title>" --body-file <file> --assignee @me
```

Add labels/milestone only if they already exist (`gh label list`, `gh api repos/{owner}/{repo}/milestones`); never create new ones.

## 9. Watch CI

```bash
gh pr checks <n> --watch --interval 10
```

- Red → `gh run view <run-id> --log-failed`, fix, commit, push, repeat.
- Green → give the user the PR link, CI result with coverage, and remind them of the merge conditions in CONTRIBUTING 9.3 (normal PR: 1 approval from another member, an affected one for shared/contract changes; docs/tooling-only: may self-merge after 24 h without review; hotfix: merge, review afterwards), merge with **Squash and merge**, delete the branch afterwards. If the PR deviates from a default convention, make sure the description has a `Lệch quy ước: ... vì ...` line.
- Suggest a self-review before asking a teammate: open a **new** Claude Code session (not this one, it wrote the code) and run `/review-pr <n>` there.
- **Never merge the PR yourself.**
