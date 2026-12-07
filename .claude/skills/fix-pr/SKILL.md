---
name: fix-pr
description: Address review feedback on your own Pull Request in the SEvent Backend repo - collect every unresolved review thread, review body and red CI check, triage each one against the docs (fix / push back with reasons / ask the team), apply fixes as one-purpose commits, split the PR when asked without force-pushing, run the CI checks locally, push, reply to each thread with the fixing commit and re-request review. Use when the user says "sửa PR", "fix review", "xử lý comment review", "reviewer request changes", "trả lời review", or types /fix-pr.
---

# Fix a Pull Request after review – SEvent Backend

Base rules: `/contribute` (`.claude/skills/contribute/SKILL.md`). Talk to the user in Vietnamese; commit messages in English; replies to review comments in Vietnamese.

This skill is for the **author** of the PR. Reviewers use `/review-pr`. Never merge, never dismiss a review, never resolve a thread the reviewer opened (the reviewer resolves it after checking the fix).

Go step by step. When a step fails, **stop, tell the user, fix it, then continue**.

## 1. Gather the PR and its feedback

PR number from the argument; otherwise the PR of the current branch (`gh pr view --json number`).

```bash
gh pr view <n> --json number,title,url,author,headRefName,baseRefName,state,reviewDecision,reviews,comments,statusCheckRollup
gh api user --jq .login
gh pr checks <n>
```

- PR is closed/merged → stop.
- User is not the author → warn: fixing someone else's PR replaces their work and changes who gets credit for the commits (contribution is graded per account). Continue only if the user confirms the author agreed.

Unresolved review threads (line comments), with ids needed to reply:

```bash
gh api graphql -F owner='{owner}' -F repo='{repo}' -F n=<n> -f query='
query($owner:String!,$repo:String!,$n:Int!){ repository(owner:$owner,name:$repo){ pullRequest(number:$n){
  reviewThreads(first:100){ nodes{ id isResolved isOutdated path line
    comments(first:30){ nodes{ databaseId author{login} body createdAt } } } } } } }' \
  --jq '.data.repository.pullRequest.reviewThreads.nodes[] | select(.isResolved|not)'
```

Also collect: review bodies (`reviews[].body`, especially `CHANGES_REQUESTED`), general PR comments (`comments`), and every red check (`gh run view <run-id> --log-failed`).

## 2. Check out and sync

```bash
git status -s                       # uncommitted work? ask the user before switching
gh pr checkout <n>
git fetch origin
git log --oneline HEAD..origin/<base>
```

- New commits on `main` → `git merge origin/main` (the branch is pushed, so **no rebase, no force push**).
- Migration conflict: delete your unmerged migration and regenerate it on top of `main` (`dotnet ef migrations remove`, then `add`), update `sevent_schema.sql`.

## 3. Triage every item

For each thread / review point / red check, read the code it points to and the docs it cites (`doc/srs/use-cases/FR-*.md`, `doc/srs/01-business-rules.md`, `doc/api-contract.md`, `doc/database/sevent_schema.sql`, `doc/CONTRIBUTING.md`). Do not take the reviewer's word or the author's code as truth – the docs win.

Decide one action per item:

| Action | When |
|---|---|
| **Sửa** | Reviewer is right per docs/conventions, or it is a nit the user accepts. |
| **Giải thích, không sửa** | Docs support the current code. Reply with the BR/FR/CONTRIBUTING section that backs it. |
| **Hỏi nhóm** | Docs are missing or contradictory, or the point is a team decision (architecture, folder layout, contract after M1). Never guess a business rule; propose a doc fix. |
| **Tách PR** | Reviewer asks to move a concern out (step 5). |

"Bắt buộc sửa" items and red CI are never skipped: either fix them or explain with a doc reference.

Show the user a table: `#`, file:line, reviewer's point (short), proposed action, planned commit message. **Wait for their OK** before changing code.

## 4. Apply fixes

- One commit per concern (`/contribute` section 2), Conventional Commits, `Refs #<issue>`, BR codes where relevant: `fix(db): restore Data folder name`, `test(registration): cover full-capacity case (BR-22)`.
- Similar small nits on one concern may share a commit; unrelated fixes may not.
- Keep the companions in sync (`/create-pr` step 5): entity change → **new** migration only if the previous one is already on `main`; if the migration exists only in this PR, regenerate it (`migrations remove` + `add`) so the PR still has exactly one, and regenerate `sevent_schema.sql`. API change → `doc/api-contract.md`. New BR logic → tests.
- Do not add unrequested refactors or features while fixing – suggest a separate issue instead.

## 5. Splitting a PR (when asked)

The branch is already pushed, so history cannot be rewritten:

```bash
# 1) new branch from main with the commits that move out
git switch -c <type>/<issue>-<desc> origin/main
git cherry-pick <sha>...            # the commits to move
# run the checks, push, open the new PR with /create-pr (link the original PR)

# 2) back on the original branch, undo them with revert commits
git switch <original-branch>
git revert --no-edit <sha>...       # newest first
```

- A change that needs its own issue (e.g. an architecture rule) → ask the user for the issue number; never invent one.
- If later commits depend on what is being moved out (e.g. a folder rename), revert in an order that still builds, or adapt the dependent code in a follow-up commit. Every commit should build.
- Update the original PR description: what moved and the link to the new PR.

## 6. Run the CI checks locally

Same commands as `/contribute` section 4 (format, build `-warnaserror`, tests + coverage, `dotnet ef migrations has-pending-model-changes` when entities changed). All must pass before pushing.

## 7. Push, reply, re-request

Show the list of new commits and the draft replies; **wait for the user's OK**, then:

```bash
git push                            # never --force
```

Reply to each thread (Vietnamese, short, with the commit SHA or the doc reference):

```bash
gh api repos/{owner}/{repo}/pulls/<n>/comments/<first-comment-databaseId>/replies -f body='Đã sửa ở <sha>: ...'
```

- Fixed → `Đã sửa ở abc1234: <what changed>.`
- Not fixed → `Giữ nguyên vì <BR-xx / CONTRIBUTING mục y>: <reason>. Bạn xem lại giúp mình nhé.`
- Waiting on team → `Mình đã hỏi nhóm ở <link>; sẽ cập nhật sau khi chốt.`
- Points made only in the review body → one general comment: `gh pr comment <n> --body-file <file>` listing each point and its outcome.

Then:

- Update the PR description if scope, "Cách kiểm tra" or checklist changed (`gh pr edit <n> --body-file <file>`); keep the title ≤ 72 chars and accurate.
- Re-request review from everyone who requested changes: `gh pr edit <n> --add-reviewer <login>`.
- Watch CI: `gh pr checks <n> --watch --interval 10`; red → back to step 4.

Finish by giving the user the PR link, the commits pushed, which threads were fixed / answered / waiting on the team, and the CI result. Suggest the reviewer re-runs `/review-pr <n>` in a fresh session. **Never merge.**
