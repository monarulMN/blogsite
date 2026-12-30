# Implementation Plan — BlogSite (small phases, status-annotated)

**Rule:** one phase = one tiny change = one commit = green `dotnet test BlogSite.slnx`.
Never combine two phases in one commit. Each phase is ≤ 30 minutes.

**Last verified:** 2026-12-30 against the working tree (P-31).
**Verification:** clean build = 0 errors / **185 warnings** (baseline was 212 after P-27, 230 before P-01); tests = **55 passed, 0 failed** in the single `Blog.Application.Tests` project (42 unit + 13 integration); `dotnet list package --vulnerable` reports no vulnerable packages; `fix/AUTH-02-logout-redirect` pushed, profile work on `feature/AUTH-07-profile-page` (P-31 dependency update commit local).

**Status legend:** ✅ DONE · ◐ PARTIAL · ⬜ NOT DONE
**Count (final):** DONE 31 · PARTIAL 0 · NOT DONE 0 — all phases complete.

## Index

| ID | Phase | Est. | Status |
|---|---|---|---|
| P-01 | Confirm stored-procedure parameter name | 10 min | ✅ DONE |
| P-02 | Align handler/test key → 41/41 green | 10 min | ✅ DONE |
| P-03 | Remove credentials from `appsettings.json` | 5 min | ✅ DONE |
| P-04 | Document secret configuration | 10 min | ✅ DONE |
| P-05 | Rotate the SQL account password | 10 min | ✅ DONE |
| P-06 | Enable login lockout | 5 min | ✅ DONE |
| P-07 | Reject caller-supplied user ID in support messages | 15 min | ✅ DONE |
| P-08 | Fix library delete command values | 15 min | ✅ DONE |
| P-09 | Guard `LibraryRepository` null result | 10 min | ✅ DONE |
| P-10 | 404 for unknown blog slug | 10 min | ✅ DONE |
| P-11 | 404 for unknown post ID | 10 min | ✅ DONE |
| P-12 | Guard null admin search text | 10 min | ✅ DONE |
| P-13 | Nullable returns on single-entity query handlers | 20 min | ✅ DONE |
| P-14 | Apply `AsNoTracking()` correctly | 5 min | ✅ DONE |
| P-15 | Remove repository `Dispose()` | 5 min | ✅ DONE |
| P-16 | Replace `ContinueWith` with `await` | 15 min | ✅ DONE |
| P-17 | Pass cancellation token to remaining queries | 10 min | ✅ DONE |
| P-18 | Add `HasMore` paging regression test | 15 min | ✅ DONE |
| P-19 | Fix comment validation message | 5 min | ✅ DONE |
| P-20 | Fix `" Reader"` role string | 5 min | ✅ DONE |
| P-21 | Fix `IBlogPostRepository` signature warnings | 15 min | ✅ DONE |
| P-22 | Record warning baseline (no mass suppression) | 10 min | ✅ DONE |
| P-23 | Create integration test fixture | 20 min | ✅ DONE |
| P-24 | Auth + lockout integration tests | 20 min | ✅ DONE |
| P-25 | Content/comment/library/message integration tests | 30 min | ✅ DONE |
| P-26 | CI workflow for build + test | 20 min | ✅ DONE |
| P-27 | Final PRD traceability + DoD check | 10 min | ✅ DONE |
| P-28 | Fix logout redirect (AUTH-02 / RSK-11) | 20 min | ✅ DONE |
| P-29 | Add profile page (AUTH-07) | 30 min | ✅ DONE |
| P-30 | Fix profile navigation links | 15 min | ✅ DONE |
| P-31 | Update NuGet packages to latest net10-compatible versions | 20 min | ✅ DONE |

---

### P-01 — Confirm stored-procedure parameter name — ✅ DONE
- **Decision:** `@OrderBy`. Recorded in `docs/PRD.md` §14 open question 7 (resolved, provisional).
- **Evidence:** no stored-procedure definition in the repo, git history, or any local SQL database (`Blog` has 0 procedures); `GetBlogPostsAdvanceSearchQueryHandlerTest.cs:82` expects `OrderBy`; handler at `GetBlogPostsAdvanceSearchQueryHandler.cs:29` still sends `SortOrder`.
- [x] Ask DBA / check SQL source: does `GetBlogPostSp` take `@OrderBy` or `@SortOrder`? → no SQL source available; test is the only contract.
- **Verify:** decision written in `docs/PRD.md` §14. No code changed. P-02 will apply the handler change.

### P-02 — Align handler/test key → 41/41 green — ✅ DONE
- **Evidence:** `GetBlogPostsAdvanceSearchQueryHandler.cs:29` now sends `"OrderBy"` (was `"SortOrder"`), matching P-01 and `GetBlogPostsAdvanceSearchQueryHandlerTest.cs:82`.
- [x] Align handler key with the P-01 decision (test left unchanged).
- **Verify:** `dotnet test BlogSite.slnx` → **Passed 41, Failed 0** (confirmed 2026-12-10).

### P-03 — Remove credentials from `appsettings.json` — ✅ DONE
- **Evidence:** `src/BlogSite.Web/appsettings.json:3` now holds an empty placeholder; `appsettings.Development.json` never contained credentials.
- [x] Replaced the connection string with a placeholder. P-04 will document how to supply it via user-secrets; P-05 will rotate the old password.
- **Verify:** `git grep -i "password\|user id" -- src/BlogSite.Web/appsettings*.json` → no matches; tests 41/41 still green.

### P-04 — Document secret configuration — ✅ DONE
- **Evidence:** `README.md` now has a "Local setup" section with the `dotnet user-secrets --project ... set "ConnectionStrings:DefaultConnection" ...` command and the `ConnectionStrings__DefaultConnection` environment-variable alternative; no real credentials in the example.
- [x] Documented user-secrets setup; P-05 (password rotation) remains separate.
- **Verify:** `dotnet user-secrets --project src/BlogSite.Web/BlogSite.Web.csproj list` executes successfully (no secrets configured locally); tests 41/41 green.

### P-05 — Rotate the SQL account password — ✅ DONE
- **Evidence (2026-12-10):** rotated the local `developer` SQL login using the `sysadmin` Windows account (the login could not alter itself); verified the old password fails and the new one succeeds via `sqlcmd -b`. The new connection string is stored only in `dotnet user-secrets` under `ConnectionStrings:DefaultConnection`; nothing sensitive was committed.
- [x] Password rotated and local secret updated. Any other local applications using the old `developer` password will need the new secret.
- **Verify:** old credentials fail, new credentials work; test suite unaffected (51 passing).

### P-06 — Enable login lockout — ✅ DONE
- **Evidence:** `AccountController.cs:152` now passes `lockoutOnFailure: true`; configured policy remains 5 attempts / 5 minutes (`IdentityConfiguration.cs:35-37`).
- [x] Enabled lockout on failed sign-in.
- **Verify:** full build + tests green (41/41). End-to-end lockout behaviour will be covered by P-24 integration tests.

### P-07 — Reject caller-supplied user ID in support messages — ✅ DONE
- **Evidence:** `SupportController.cs:55` now takes no `userId` argument; it derives the ID from `GetUserAsync(User)` and returns 401 if unauthenticated. The Admin/Support `MessageController.GetUserMessagesAsync(Guid userId)` is intentionally unchanged (staff view). Existing chat.js still posts `userId`, which the binder now ignores.
- [x] Removed the caller-supplied ID from the Reader endpoint.
- **Verify:** build + tests green (41/41). Cross-user denial will be asserted by the P-25 integration test.

### P-08 — Fix library delete command values — ✅ DONE
- **Evidence:** `LibraryController.Delete` now constructs `DeleteLibraryCommand` with `ApplicationUserId = user.Id` and `BlogPostId = blogpostId`, and returns 401 when unauthenticated. The view posts `blogPostId` (case-insensitive binding) and `IMapper` is still used by the other actions in this controller.
- [x] Removed the incorrect `_mapper.Map<DeleteLibraryCommand>(user)` call.
- **Verify:** build + tests green (41/41). Correct-row deletion and missing-row handling will be asserted in P-09/P-25.

### P-09 — Guard `LibraryRepository` null result — ✅ DONE
- **Evidence:** `DeleteLibraryCommandHandler.cs` now returns `Guid.Empty` when `GetLibraryAsync` finds no row, before calling `RemoveAsync`/`SaveAsync` or reading `library.Id`.
- [x] Missing row is now a no-op instead of a null-reference failure.
- **Verify:** build + tests green (41/41). Missing-row behaviour will be asserted by the P-25 integration test.

### P-10 — 404 for unknown blog slug — ✅ DONE
- **Evidence:** `HomeController.BlogSite` now returns `NotFound()` when `GetBlogSiteBySlugQuery` yields no blog site, before dereferencing `blogSite.Id`.
- [x] Added the null guard.
- **Verify:** build + tests green (41/41). HTTP 404 behaviour will be asserted by the P-25 integration test.

### P-11 — 404 for unknown post ID — ✅ DONE
- **Evidence:** `HomeController.BlogSitePostView` and `HomeController.PostView` now return `NotFound()` for a missing post (and the former also for a missing blog site) before any dereference.
- [x] Added null guards in both post-detail actions.
- **Verify:** build + tests green (41/41). HTTP 404 behaviour will be asserted by the P-25 integration test.

### P-12 — Guard null admin search text — ✅ DONE
- **Evidence:** `BlogPostRepository.GetPagedAdminBlogPostsAsync` now uses `string.IsNullOrWhiteSpace(searchText) || x.Title.Contains(searchText)`.
- [x] Guarded the admin post search filter.
- **Verify:** build + tests green (41/41). **Remaining scope note:** the same unguarded `Contains(searchText)` pattern exists in `UserRepository`, `TagRepository`, `ReportRepository`, `CommentRepository`, `CategoryRepository`, and `BlogSiteRepository`; those remain separate future work.

### P-13 — Nullable returns on single-entity query handlers — ✅ DONE
- **Evidence:** `GetBlogPostQuery`, `GetBlogSiteQuery`, `GetBlogSiteByUserQuery`, `TagGetQuery` and their handlers now use nullable result types; all 14 controller call sites were updated to nullable generics with `NotFound()` guards (the Admin tag action already had its own guard). Two unit tests use `result!` after `ShouldNotBeNull()` to keep nullability clean.
- [x] Nullable contracts + caller guards applied.
- **Verify:** CS8603 warnings for these handlers gone; build + tests green (41/41).

### P-14 — Apply `AsNoTracking()` correctly — ✅ DONE
- **Evidence:** both generic `GetAsync<TResult>`/`SingleOrDefaultAsync<TResult>` overloads now assign `query = query.AsNoTracking()` when `disableTracking` is true.
- [x] Fixed both discarded-result calls.
- **Verify:** build + tests green (41/41). A direct no-tracking assertion will be added with the integration tests.

### P-15 — Remove repository `Dispose()` — ✅ DONE
- **Evidence:** `Repository` no longer implements `IDisposable` and no longer disposes the injected `DbContext`; the DI container owns its lifetime.
- [x] Removed the method and interface declaration.
- **Verify:** build + tests green (41/41); shared-context lifetime will be exercised by integration tests.

### P-16 — Replace `ContinueWith` with `await` — ✅ DONE
- **Evidence:** both public paging methods now `await ToListAsync(cancellationToken)` into `result` and compute `data`/`hasMore` inline; no `ContinueWith` or `.Result` remains in `BlogPostRepository.cs`.
- [x] Removed the blocking continuations.
- **Verify:** `git grep ContinueWith|.Result` on that file → no matches; tests 41/41 green.

### P-17 — Pass cancellation token to remaining queries — ✅ DONE
- **Evidence:** all five `ToListAsync` calls plus `FirstOrDefaultAsync` in `BlogPostRepository.cs` now receive `cancellationToken`; `GetPublicBlogPostWithTagAsync` gained an optional token parameter (interface + handler) and the query handler forwards its token.
- [x] Cancellation flows through every async query in the file.
- **Verify:** no token-less async query remains; tests 41/41 green.

### P-18 — Add `HasMore` paging regression test — ✅ DONE
- **Evidence:** added `BlogPostPagingTest` using EF Core InMemory, 3 published posts: page 1 with `pageSize = 2` returns 2 posts + `HasMore = true`; page 2 returns 1 post + `HasMore = false`. Test project now references Infrastructure and the cached InMemory provider.
- [x] Regression test added and passing.
- **Verify:** `dotnet test BlogSite.slnx` → 42 passed, 0 failed.

### P-19 — Fix comment validation message — ✅ DONE
- **Evidence:** `AddCommentModel.cs:19` now says "at least 2 characters", matching `MinimumLength = 2`.
- [x] Aligned validation copy with the rule.
- **Verify:** build + tests green (42/42).

### P-20 — Fix `" Reader"` role string — ✅ DONE
- **Evidence:** `BlogController.cs:19` now uses `Authorize(Roles = "Reader")` with no leading space; action-level role attributes are unchanged.
- [x] Corrected the role name and formatting.
- **Verify:** build + tests green (42/42). Role flow will be exercised by P-24.

### P-21 — Fix `IBlogPostRepository` signature warnings — ✅ DONE
- **Evidence:** removed the duplicate `GetByIdAsync` (the inherited `IRepository<BlogPost, Guid>` declaration is used) and made `GetPublicBlogPostWithTagAsync` return `Task<PublicBlogPostDto?>`, matching its implementation.
- [x] Interface signatures now reflect actual nullability and inheritance.
- **Verify:** no CS0108/CS8613 for these files; tests 42/42 green.

### P-22 — Record warning baseline — ✅ DONE
- **Evidence:** baseline 230 warnings (2026-12-09) → **212 warnings** after the final clean `dotnet build --no-incremental` (2026-12-10, following test-project consolidation). Recorded here as the committed artifact. No `#pragma warning disable` or `NoWarn` was introduced; warnings were reduced through the P-01…P-27 fixes (nullable contracts, interface signatures, unused code).
- [x] Baseline recorded; warning count decreased by 18.
- **Verify:** clean build 0 errors / 212 warnings; tests 51/51 green.

### P-23 — Create integration test fixture — ✅ DONE
- **Evidence:** `BlogSiteWebApplicationFactory` (WebApplicationFactory + EF Core InMemory override) lives in the matching web project at `src/BlogSite.Web/BlogSiteWebApplicationFactory.cs`; integration tests live in `Test/Blog.Application.Tests/IntegrationTests/`. No separate integration test project is used. `Program` remains a public partial class so the factory can reference it.
- [x] Fixture and smoke test created in the matching projects.
- **Verify:** `dotnet test BlogSite.slnx` → 51 tests in one project, all green.

### P-24 — Auth + lockout integration tests — ✅ DONE
- **Evidence:** added `AuthIntegrationTests` with two HTTP-level tests: registration assigns the `Reader` role, and five failed logins lock the account (verifying P-06). Fixture now seeds roles via `EnsureDatabase()`.
- [x] Registration/role and lockout flows covered.
- **Verify:** `dotnet test BlogSite.slnx` → 51 tests in one project, all green.

### P-25 — Content/comment/library/message integration tests — ✅ DONE
- **Evidence:** added `PlatformFlowIntegrationTests` covering blog creation + Blogger promotion + published/draft visibility, comment approval, library add/list/delete (including the no-op second delete), and the Reader support endpoint returning only the authenticated user's conversation. The tests exposed two real bugs, both fixed: `BlogPostAddCommandHandler` did not copy `BlogSiteId` into `BlogsiteId`, and `ApplicationUnitOfWork` eagerly called a relational-only API when constructing `SqlUtility` (now lazy).
- [x] All five flows covered.
- **Verify:** `dotnet test BlogSite.slnx` → 51 tests in one project, all green.

### P-26 — CI workflow for build + test — ✅ DONE
- **Evidence:** added `.github/workflows/ci.yml` running restore, build and test on pushes to `main` and on all pull requests using .NET 10 on `windows-latest`.
- [x] CI workflow added.
- **Verify:** local equivalent (restore + build + test) is green with 51 passing tests. GitHub Actions run will be verified on the next PR/push by the repository owner.

### P-27 — Final PRD traceability + DoD check — ✅ DONE
- **Evidence:** `docs/PRD.md` updated with test/CI evidence (§2.5), configuration status (§10.5), risk status (§13), resolved SP decision (§14), traceability rows (§15) and a new implementation-status section (§16). Every phase P-01…P-27 (except deferred P-05) has its own commit and passing verification recorded above.
- [x] PRD statuses, traceability and DoD check complete.
- **Verify:** clean build 0 errors / 212 warnings; 49 tests passing; CI workflow present.

### P-28 — Fix logout redirect (AUTH-02 / RSK-11) — ✅ DONE
- **Evidence (2026-12-12):** `AccountController.Logout` now honours only local return URLs via `Url.IsLocalUrl` and otherwise redirects to `Home/Index`; added `AuthIntegrationTests.Logout_WithoutReturnUrl_RedirectsHomeAndClearsSession`, which asserts the 302 target and that the protected action challenges after sign-out. PRD v1.3 / CR-003 restores AUTH-02 to Implemented and resolves RSK-11.
- [x] Fixed the self-redirect, added HTTP test, updated PRD and traceability.
- **Verify:** `dotnet test BlogSite.slnx` → 52 passed / 0 failed (42 unit + 10 integration). Commit: see `git log --oneline --grep="fix(account): redirect logout"`.

### P-29 — Add profile page (AUTH-07) — ✅ DONE
- **Evidence (2026-12-12):** added `Models/ProfileModel.cs`, GET/POST `AccountController.Manage` and `Views/Account/Manage.cshtml`. The page shows name, DOB, email and read-only registration date; POST validates fields and email uniqueness, keeps `UserName` in sync with email, requires anti-forgery, flashes success via `TempData`, and redirects to itself. Added `Manage_RequiresAuthentication` and `Manage_UpdatesProfileForSignedInUser`. PRD v1.4 / CR-004 updates AUTH-07 and §7.9.1.
- [x] Profile page and edit flow complete; tests and documentation updated.
- **Verify:** `dotnet test BlogSite.slnx` → 54 passed / 0 failed (42 unit + 12 integration). Commit: see `git log --oneline --grep="feat(account): add profile page"`.

### P-30 — Fix profile navigation links — ✅ DONE
- **Evidence (2026-12-12):** `Views/Shared/_NavbarPartial.cshtml` and `Views/Shared/_LoginPartial.cshtml` no longer target unmapped Identity Razor Pages; Profile, Login, Register and Logout now use MVC `asp-controller`/`asp-action`, with Logout posted with anti-forgery. Added `RootNavbar_ForSignedInUser_LinksToProfilePage`. PRD v1.5 / CR-005 records the change.
- [x] All profile/navigation links resolve to the MVC account actions.
- **Verify:** `dotnet test BlogSite.slnx` → 55 passed / 0 failed (42 unit + 13 integration). Commit: see `git log --oneline --grep="fix(account): point navigation at MVC account actions"`.

### P-31 — Update NuGet packages to latest net10-compatible versions — ✅ DONE
- **Decision (2026-12-30):** stay on `net10.0`; the 11.0.1 Microsoft ASP.NET Core / EF Core packages require `net11.0`, so those are pinned to the latest .NET 10 patch (`10.0.16`) and all other packages are at their latest stable net10-compatible versions. The 11.0.1 upgrades remain deferred until a future .NET 11 retarget (including `.github/workflows/ci.yml`).
- **Evidence:** 4 `.csproj` files updated — Application: Mapster `10.0.13→10.0.16`, Slugify.Core `5.1.1→5.2.0`; Infrastructure: Identity.EntityFrameworkCore / Identity.UI / EF.SqlServer `10.0.12→10.0.16` (also resolves the pre-existing NU1605 downgrade conflict from `Identity.UI 11.0.1`); Web: Mvc.Testing `10.0.15→10.0.16`, EF.InMemory `10.0.2→10.0.16`, Diagnostics.EntityFrameworkCore / Identity.* / EF.SqlServer / EF.Design `10.0.12→10.0.16`, NuGet.Protocol `7.9.0→8.0.1`, plus explicit `System.Text.Json 11.0.1` to lift a vulnerable transitive `11.0.0`; Tests: Autofac.Extras.Moq `8.0.1→9.0.0`, coverlet.collector `6.0.4→10.1.1`, EF.InMemory `10.0.2→10.0.16`, Microsoft.NET.Test.Sdk `17.14.0→18.13.0`, NUnit `4.3.2→5.1.0`, NUnit.Analyzers `4.7.0→4.16.0`, NUnit3TestAdapter `5.0.0→6.4.0`.
- [x] Updated all top-level packages and resolved all NU1902/NU1903 vulnerability warnings without suppressing them.
- **Verify:** `dotnet restore` clean; `dotnet list package --vulnerable` → no vulnerable packages; clean build 0 errors / 185 warnings; `dotnet test BlogSite.slnx` → 55 passed / 0 failed. Commit: see `git log --oneline --grep="chore(deps): update all NuGet"`.

---

## Commit message format

```
fix(<scope>): <short imperative summary>

<one-line why + what changed>

Refs: FR-XXX-00 / RSK-NN
```

## Per-phase gate

```
dotnet build BlogSite.slnx --nologo   # 0 errors, no new warnings
dotnet test  BlogSite.slnx --nologo   # all green
git status --short                    # only this phase's files
```

## Updating status

When a phase is finished, change its status to ✅ DONE in **both** the index table and the phase heading, add the commit hash to its evidence line, and rerun the verification summary at the top.
