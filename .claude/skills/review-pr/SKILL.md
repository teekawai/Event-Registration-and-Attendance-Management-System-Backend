---
name: review-pr
description: Review a Pull Request in the SEvent Backend repo against the team checklist - process, CI and coverage, correctness against the use case (FR) and business rules (BR), API contract and DB schema, .NET conventions, tests, security - then draft specific comments with file:line and post them to GitHub with gh once the user agrees. Use when the user says "review PR", "xem PR #12", "check PR của X", "đánh giá PR", or types /review-pr <number>.
---

# Review a Pull Request – SEvent Backend

Base rules: `/contribute`. Talk to the user in Vietnamese; review comments are written in Vietnamese.

The lecturer grades **peer review evidence**: every review has at least one specific comment (never just "LGTM") and is posted from the reviewer's (the user's) account. Never merge. Never approve unless the user explicitly says so.

## 0. Fresh session only

A review must not run in the session that wrote the code: that session carries the author's context and assumptions and tends to miss its own mistakes.

- If this conversation created or edited files that are in the PR (or opened the PR with `/create-pr`), **stop**. Tell the user to open a new Claude Code session (new terminal running `claude`, or `/clear`) and run `/review-pr <n>` there.
- Self-review (the user is the PR author) is encouraged before asking a teammate, but only in a fresh session, posted as a comment. It never replaces the teammate's approval.

## 1. Gather the PR

PR number from the argument; otherwise the PR of the current branch (`gh pr view --json number`).

```bash
gh pr view <n> --json number,title,body,author,headRefName,headRefOid,additions,deletions,files,commits,statusCheckRollup,reviews,url
gh pr diff <n>
gh pr checks <n>
```

- If the user is the author (`gh api user --jq .login` == `author.login`), GitHub will not let them approve – post as a comment only.
- To run the code, use a separate worktree so the user's work in progress is untouched:
  ```bash
  git fetch origin pull/<n>/head:pr-<n>
  git worktree add ../pr-<n> pr-<n>
  # run the checks from /contribute section 4 inside ../pr-<n>
  git worktree remove ../pr-<n> && git branch -D pr-<n>
  ```

## 2. Read the specs before the code

- Issue from `Closes #<n>` → `gh issue view <n>`.
- Every FR mentioned → `doc/srs/use-cases/FR-xx-nn-*.md` (flows, errors, data, acceptance criteria) and every BR it references in `doc/srs/01-business-rules.md`.
- Endpoints → `doc/api-contract.md`. Tables/columns → `doc/database/sevent_schema.sql`.
- Scope limits → "KHÔNG làm" in `doc/srs/00-overview.md`; boundary rules → section 8.

## 3. Checklist

### Process
- [ ] Title Conventional Commits ≤ 72 chars; branch `<type>/<issue>-<desc>`; `Closes #<issue>` present.
- [ ] Template fully filled (FR/BR, how tested with Swagger/Postman evidence, related FE PR).
- [ ] < ~400 lines excluding migrations (or a stated reason); one purpose per commit; shared changes (CONTRIBUTING 0.2) not mixed into a feature PR.
- [ ] `build` and `pr-lint` green. Check the coverage table in the run's job summary: new logic with flat/lower coverage → ask where the tests are.

### Business correctness
- [ ] Main flow and every error flow of the use case implemented; error codes and HTTP status match.
- [ ] Each related BR implemented correctly and marked `// BR-xx`.
- [ ] Nothing from "KHÔNG làm"; no invented rules that are not in the docs.
- [ ] Boundary cases: full capacity, registration deadline passed, duplicates, UTC times.

### Contract and DB
- [ ] Routes, fields, error codes match `api-contract.md`; contract changes are in the same PR. After M1: additions only.
- [ ] Entity change → exactly one new migration + `sevent_schema.sql` updated; no edits to merged migrations.
- [ ] Constraints (unique, FK, check) in `Models/Configurations` match the SQL schema.

### .NET conventions
- [ ] Thin controllers, logic in services; DB queries in `Repositories/`; no `AppDbContext` in controllers or services. A project-wide pattern change needs its own PR and an affected member's approval.
- [ ] Deviations from a default convention are stated in the description (`Lệch quy ước: ... vì ...`); judge them on real harm, not on difference.
- [ ] No entities returned; reads use `AsNoTracking()` + `Select` to DTOs.
- [ ] `async` + `CancellationToken ct` passed through, `...Async` names; no `.Result` / `.Wait()`.
- [ ] Authorization: `[Authorize(Roles=…)]` / `[AllowAnonymous]` per contract **and** ownership check in the service (403 wrong owner, 404 missing).
- [ ] Errors via `AppException` + `ErrorCodes`, Vietnamese messages, no technical leakage; no `try/catch` building responses in controllers.
- [ ] Multi-table writes in one transaction; time via `TimeProvider`; enums stored as strings.
- [ ] Validation: DataAnnotations on DTOs for format, DB-dependent rules in the service.
- [ ] `[ProducesResponseType]` for success and main error codes.
- [ ] XML import: DTD/external entities disabled (BR-56).

### Tests
- [ ] Tests for mandatory BRs (22, 23, 24, 28, 29, 33, 34, 52…55) touched by the PR, named `Method_Condition_ExpectedResult`, derived from acceptance criteria.
- [ ] Tests assert behaviour (status, data, DB state), not just "no exception".
- [ ] Time-dependent tests use a fake `TimeProvider`.

### AI usage
- [ ] If the PR was made with AI help, `AI-Usage/` has entries for it (register + timeline + prompt log, same ID); human verification does not claim checks that were not done.

### Security
- [ ] No secrets, connection strings, `.env`, real `appsettings.*.json` values in the diff.
- [ ] No raw SQL string concatenation; no data of other users exposed (ownership).

## 4. Draft the comments

Each finding: `file:line`, what is wrong, **why** (cite BR/FR/CONTRIBUTING section), and a suggested fix (short code if helpful). Classify:

- **Bắt buộc sửa** – wrong business logic or contract, security issue, missing mandatory BR test, red CI, a hard rule broken (CONTRIBUTING 0.1), or a shared change without an affected member's agreement. Only these justify Request changes.
- **Nên sửa** – unexplained deviation from a default convention, maintainability. Does not block merge; the author fixes or explains.
- **Gợi ý (nit)** – minor, author's choice.

Only comment on things to change or clarify. **No praise comments** ("làm tốt", "👍", "đáng giữ") – neither as line comments nor in the body. The body summarises the checks run and the verdict, not what is good.

Still post at least one specific comment (peer review evidence). If nothing needs fixing, use a nit or a concrete question at `file:line` (e.g. an untested boundary case, a BR whose handling is unclear) – never a compliment. Verdict: **Approve** / **Request changes** (any "bắt buộc sửa") / **Comment**.

Show the draft to the user in Vietnamese and **wait for their OK** before posting.

## 5. Post to GitHub

Line comments, batched into one review:

```bash
gh api repos/{owner}/{repo}/pulls/<n>/reviews --method POST --input <file.json>
```

`file.json` (write it in the scratchpad):

```json
{
  "commit_id": "<headRefOid>",
  "event": "COMMENT",
  "body": "Tóm tắt review + kết luận",
  "comments": [
    { "path": "Event-Registration-and-Attendance-Management-System-Backend/Services/Registrations/RegistrationService.cs", "line": 42, "side": "RIGHT", "body": "BR-23: ..." }
  ]
}
```

- `event`: `COMMENT`, `REQUEST_CHANGES`, or `APPROVE` – `APPROVE` only when the user explicitly asks and is not the author.
- `line` must be a line inside the diff (`RIGHT` = new code); anything outside the diff goes into `body`.
- General comment only: `gh pr review <n> --comment --body-file <file>` (or `--request-changes`, `--approve`).

Finish by giving the user the PR link and a summary of what was posted. **Never merge.**
