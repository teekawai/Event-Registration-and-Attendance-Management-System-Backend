---
name: contribute
description: Contribution rules for the SEvent Backend (ASP.NET Core .NET 10) - issue/branch/commit/PR workflow, code conventions, lint, tests and coverage, CI, Definition of Done. Use when starting a task or issue, creating a branch, writing a commit message, running checks before pushing, fixing red CI, or when the user asks about "quy trình", "convention", "commit thế nào", "CI", "lint", "coverage". Trigger: /contribute
---

# SEvent Backend – Contribution rules

The team is split into Backend and Frontend; this repo is the Backend (API). The Frontend lives in `Event-Registration-and-Attendance-Management-System-Frontend` and has its own rules.

Source of truth: `doc/CONTRIBUTING.md` and `CLAUDE.md`. If they disagree with this skill, the repo docs win – tell the user so the skill gets fixed.

Related skills: `/create-pr` (prepare and open a PR), `/review-pr <number>` (review a PR), `/fix-pr <number>` (author addresses review feedback), `/ai-usage` (record AI use in `AI-Usage/`).

## Language

- Talk to the user in Vietnamese.
- Commit messages and PR titles: **English** (the PR title becomes the squash commit on `main`).
- PR descriptions, review comments, user-facing error messages (`title`, `detail`): Vietnamese.
- Code identifiers (classes, variables, routes): English, following the "Code" column of the glossary in `doc/srs/00-overview.md` section 4.

## 0. Hard rules, defaults, and who decides (CONTRIBUTING 0)

- **Hard rules** (no exceptions): no secrets; no push to `main` / no force push on a shared or PR branch; never edit a merged migration; after M1 the contract is additions-only; CI green before merge; commit with your own account; tests for mandatory BRs; nothing from "KHÔNG làm"; no guessed business rules; XML without DTD (BR-56).
- **Everything else is a default.** Deviating is fine when it fits better: add `Lệch quy ước: <rule> vì <reason>` to the PR description. Reviewers block only on real harm, not on "different from the convention".
- **Who decides** – by impact, never "the whole team":
  - Inside your own module (per `doc/plan.md`): you decide.
  - Shared parts (`Program.cs`, `Models/`, `Common/`, `Middleware/`, folder layout, packages, architecture pattern, new project, CI): proposer + 1 approval from an affected member (the other BE member; Đạo for CI/deploy; Tuấn for `Models/`/schema). Tell the team after merging.
  - Contract / BR interpretation: the BE and FE owners of that use case.
- **Disagreement:** discuss in the PR with doc references; after 24 h the owner of the affected part decides; if both own it, pick the simpler option that works now. Within 2 days of a milestone, prefer the smallest change.

## 1. Workflow for one task

```
issue → branch from latest main → code + tests → local checks (= CI) → commits → push → PR → self-review in a new session → teammate review → Squash and merge → delete branch
```

1. **Issue first.** Every task has an issue with an assignee. If there is none, ask the user for the issue number – never invent one.
2. **Branch** from the latest `main`:
   ```bash
   git switch main && git pull --ff-only
   git switch -c <type>/<issue>-<short-desc>
   ```
   CI enforces `^(feat|fix|docs|refactor|test|chore|ci)/[0-9]+-[a-z0-9]+(-[a-z0-9]+)*$`, e.g. `feat/12-registration-waitlist`.
3. **Task given as an FR code** (e.g. "làm FR-PA-04"): before writing code, read `doc/srs/use-cases/FR-PA-04-*.md`, every BR it references in `doc/srs/01-business-rules.md`, and the matching endpoints in `doc/api-contract.md`.
4. **Run the local checks (section 4) before pushing.** Do not ask for review while CI is red.
5. **Open the PR** with `/create-pr`.
6. **Self-review in a fresh session:** open a new Claude Code session and run `/review-pr <n>`. Never review in the session that wrote the code. Then ask a teammate to review.

## 2. Commits (Conventional Commits)

```
<type>(<scope>): <short imperative description>

[body: why, not what]

Refs #12
```

- `type`: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`, `ci`.
- `scope`: `auth`, `event`, `session`, `registration`, `attendance`, `feedback`, `certificate`, `xml`, `report`, `db`, `seed`. Omit it for repo-wide changes (`ci: ...`).
- Subject: lowercase start, no trailing period, whole line ≤ 72 chars. Imperative mood, English. Put BR codes in it: `feat(registration): auto-promote waitlist on cancellation (BR-23)`.
- **One commit = one purpose.** Never mix a fix with formatting, or a feature with a dependency bump. If the message needs "and", split it; stage selectively (`git add <file>` / `git add -p`).
- Each member commits with their own GitHub account (`git config user.email` = GitHub email) – the lecturer grades contribution from it.
- No `Co-Authored-By: Claude` trailer, no "Generated with Claude Code".

## 3. Code conventions (summary of CONTRIBUTING 3–7)

- One Web API project, namespace root `SEvent`, file-scoped namespaces. Layers: `Controllers/` (thin) → `Services/` (BR logic) → `Repositories/` (DB queries) → `Models/AppDbContext`. Shared middleware in `Middleware/`. Changing the pattern for the whole project (dropping the Repository layer, renaming `Models/`, new project) is a shared change (section 0).
- Never return entities from controllers; reads use `AsNoTracking()` + `Select` into DTOs.
- DB methods are `async`, take `CancellationToken ct`, and end in `Async`.
- Business errors: `throw new AppException(ErrorCodes.X, "<Vietnamese message>")`; no `try/catch` to build error responses in controllers.
- Two-layer authorization (BR-04): `[Authorize(Roles=…)]` plus ownership checks in the service. Wrong owner → 403, not found → 404.
- Enums stored as strings (`HasConversion<string>()`); time is UTC `DateTimeOffset` via injected `TimeProvider`, never `DateTime.Now`.
- Multi-table writes (status change + history, registration + waitlist, XML import) run in one transaction.
- Mark BR implementations: `// BR-23: ...`.
- XML: DTD/external entities disabled (BR-56).
- DB: `snake_case` tables/columns (`UseSnakeCaseNamingConvention()`). Max one migration per PR, pull `main` before creating it, never edit a merged migration. Schema changes update `doc/database/sevent_schema.sql` (+ ERD) in the same PR.
- API changes update `doc/api-contract.md` in the same PR and must be announced to the Frontend team (link the PR). After M1 (09/12/2026) only additions – no renaming/removing fields or error codes.
- Secrets: local `dotnet user-secrets` (`ConnectionStrings:Default`, `Jwt:Key`); server env vars `ConnectionStrings__Default`, `Jwt__Key`, `Cors__AllowedOrigins__0`. Never commit, read, or print secret values.

## 4. Local checks = CI

Run from the repo root (where the `.slnx` is), in CI order:

```bash
dotnet restore
dotnet format --verify-no-changes --no-restore      # on failure: dotnet format
dotnet build --no-restore -c Release -warnaserror
dotnet test --no-build -c Release --settings coverage.runsettings --results-directory TestResults
# coverage report (HTML at TestResults/coverage-report/index.html)
dotnet tool restore
dotnet reportgenerator -reports:'TestResults/**/coverage.cobertura.xml' -targetdir:TestResults/coverage-report -reporttypes:'MarkdownSummaryGithub;Html'
```

- **Lint:** `.editorconfig` (style, naming) + `Directory.Build.props` (`AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild`). CI builds with `-warnaserror`: every warning fails CI. Disabling a rule requires a reason in `.editorconfig`; avoid scattered `#pragma warning disable` (if unavoidable, comment why on that line).
- Fold formatting fixes into the commit that introduced the code, not into an unrelated commit.
- **Tests:** `SEvent.Tests` (xUnit). Names `Method_Condition_ExpectedResult`. Integration tests use `SEvent.Tests/Infrastructure/SEventApiFactory` (WebApplicationFactory with a fake test-only `Jwt:Key`). Use the acceptance criteria in the use case file as test cases.
- Mandatory tests: BR-22, BR-23, BR-24, BR-28, BR-29, BR-33, BR-34, BR-52…BR-55, and the boundary rules in `doc/srs/00-overview.md` section 8.
- **Coverage:** coverlet (`coverage.runsettings`, excludes `Migrations/` and generated code) + ReportGenerator (`dotnet-tools.json`). No minimum threshold yet; a PR that adds logic must not lower coverage.
- Postman collection in `doc/postman/`: every endpoint has ≥ 1 success and ≥ 1 error request.

## 5. CI

| Workflow | Check | Runs on | Does |
|---|---|---|---|
| `.github/workflows/ci.yml` | `build` | PR to `main`, push to `main`, manual | the commands in section 4; coverage table in the job summary, HTML in artifact `coverage-report` |
| `.github/workflows/pr-checks.yml` | `pr-lint` | PR opened/edited/synchronized | PR title = Conventional Commits ≤ 72 chars; branch name format |

Red CI:
1. `gh run list --branch <branch>` → `gh run view <id> --log-failed`.
2. Reproduce with the same command locally, fix, commit, push.
3. `pr-lint` red: fix the title with `gh pr edit --title "..."`; wrong branch name → push a correctly named branch, open a new PR, close the old one.
4. Never weaken CI to get green (`continue-on-error`, deleting steps, `--no-verify`). Broken workflow → separate PR of type `ci`. `pr-checks.yml` is shared with the Frontend repo; keep both copies identical.

There is **no branch protection**: GitHub will not stop a push to `main` or a merge on red CI. Everyone follows the rules manually.

## 6. Pull requests

- Title in commit format (Squash and merge turns it into the commit on `main`). Description follows `.github/pull_request_template.md`.
- Small: < ~400 changed lines excluding migrations. Bigger → split if possible, otherwise state why in the description. One purpose per PR; shared changes go in their own PR.
- **Merge conditions** (CONTRIBUTING 9.3), author merges with **Squash and merge**, then deletes the branch:
  - Normal PR (code, schema, contract): CI green + 1 approval from another member (for shared/contract changes: an affected member, section 0) + docs updated.
  - Docs/skills/tooling only (no runtime code, contract or schema): CI green; ask for review, and after 24 h without one the author may self-merge, noting "tự merge sau 24h" in the PR.
  - Hotfix for broken `main`/deploy: merge once CI is green, tell the team, someone reviews the merged PR within 24 h.
- Review within 24 h with at least one specific comment at `file:line` – never just "LGTM", no praise-only comments (peer review evidence is graded). Only "bắt buộc sửa" items block (Request changes); "nên sửa" and nits do not.

## 6a. AI usage (graded, project objective section III)

- Every piece of work done with Claude is recorded in `AI-Usage/` with `/ai-usage`: register, timeline, verbatim prompt log, output evaluation, human verification, and the modified/rejected cases. Same ID across files (`AI-<MEMBER>-NNN`).
- Record only what the human actually checked or decided; unverified items stay "Chưa". Never write a member's reflection.
- Commit as `docs(ai): log AI usage for <topic>` in the PR of the work, separate from code commits. A PR that touches only `AI-Usage/` is merged by its author as soon as CI is green (CONTRIBUTING 9.3).

## 7. Never (hard rules)

- Push directly to `main`, `git push --force`, edit a merged migration.
- Commit secrets. If it happens: tell the team, rotate the secret, then remove it from the code.
- Implement anything listed under "KHÔNG làm" in `doc/srs/00-overview.md` (change password, lock account, check-out, revoke certificate, send email, background jobs), or guess business rules – if docs are missing or contradictory, ask the user and propose a doc fix.

## 8. Definition of Done

- [ ] Follows conventions; format clean, build has no warnings.
- [ ] Matches contract and use case; tests for the related BRs; coverage not lower.
- [ ] Postman sample request added.
- [ ] CI green, PR reviewed and merged, branch deleted.
- [ ] Deployed and verified on the deployed URL (not localhost – NFR-02).
