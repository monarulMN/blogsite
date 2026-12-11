# Product Requirements Document (PRD)
## BlogSite — Multi-User Blogging Platform

| Field | Value |
|---|---|
| **Document ID** | BLOG-PRD-001 |
| **Version** | 1.5 |
| **Status** | Baseline + target CRUD process + profile page — Ready for stakeholder review |
| **Date** | 2026-12-09 |
| **Last updated** | 2026-12-12 |
| **Prepared by** | Product / Engineering (documented from the current codebase) |
| **Product Owner** | TBD — to be nominated at kickoff |
| **Reviewers** | Engineering Lead, QA Lead, Security / Operations |
| **Approvers** | Product Owner, Engineering Lead |
| **Baseline source** | Repository `BlogSite.slnx` at current HEAD (no uncommitted changes at time of authoring) |
| **Classification** | Internal — Project documentation |

### Revision history

| Version | Date | Author | Change summary |
|---|---|---|---|
| 1.0 | 2026-12-09 | Engineering | Initial baseline PRD derived from the implemented solution and its tests. |
| 1.1 | 2026-12-11 (corrected 2026-12-12) | Engineering | Added §7.9 CRUD operation catalogue; recorded RSK-09…RSK-13; marked affected FRs Partial; corrected delete semantics and version/traceability metadata. Documentation-only (CR-001). Account CRUD re-check (2026-12-12) restored AUTH-01 to Implemented and narrowed RSK-11 to the logout redirect only. |
| 1.2 | 2026-12-12 | Engineering | Rewrote §7.9 as the **target/correct** CRUD process; current deviations are recorded as **Proposed** gaps against RSK-09…RSK-13. Restored BLOG-06 to Implemented with corrected soft-delete criteria. Documentation-only (CR-002). |
| 1.3 | 2026-12-12 | Engineering | Fixed AUTH-02 / RSK-11 logout redirect in `AccountController`, added an integration test (52 passing), restored AUTH-02 to Implemented, and recorded the change as CR-003. |
| 1.4 | 2026-12-12 | Engineering | Added the `/Account/Manage` view + edit profile page (AUTH-07), two integration tests (54 passing), and recorded the change as CR-004. |
| 1.5 | 2026-12-12 | Engineering | Repointed all Profile/Login/Register/Logout navigation links to the MVC account actions, added a rendered-link integration test (55 passing), and recorded the change as CR-005. |

### Approval / sign-off

| Role | Name | Decision (Approve / Reject / Defer) | Date | Signature |
|---|---|---|---|---|
| Product Owner | | | | |
| Engineering Lead | | | | |
| QA Lead | | | | |
| Security / Operations | | | | |

> **How to read this document.** Requirements marked **Implemented** are verified against code in the referenced repository paths. **Partial** means a capability exists but has a documented gap; **Proposed** means it is a target for a later release and is *not yet implemented*. Priorities use MoSCoW (Must / Should / Could / Won't). All targets in the non-functional section are proposals to be validated, not measured results.

---

## 1. Introduction

### 1.1 Purpose
This PRD defines the product scope, user needs, functional and non-functional requirements, delivery process, and acceptance criteria for **BlogSite**, a multi-user blogging platform. It is the single source of truth for what the product does, why, and how changes are approved, built, and verified. It serves Product, Engineering, QA, and Operations throughout the requirements lifecycle (Section 2).

### 1.2 Product vision
> Enable readers to discover independent bloggers, and enable any registered reader to become a published author with their own branded blog — with lightweight moderation, reader engagement, and administrative oversight.

### 1.3 Product context
BlogSite is an ASP.NET Core 10 MVC web application built with Clean Architecture and CQRS. It is organised into three role-oriented areas — **Admin**, **Blogger**, and **Reader** — backed by ASP.NET Identity, EF Core / SQL Server, MediatR-style command/query handlers (Cortex.Mediator), Mapster mapping, and Serilog file logging. The repository already contains an implemented baseline; this PRD formalises that baseline and identifies gaps to close.

### 1.4 Goals
1. G1 — Let a visitor browse published posts and blog sites without signing in.
2. G2 — Let a registered reader request conversion to a Blogger and create a personal blog with a unique slug.
3. G3 — Let bloggers author, classify (categories + tags), publish, edit, and delete their own posts.
4. G4 — Provide reader engagement: comments, reports, saved posts ("library"), and support messaging.
5. G5 — Provide Admin/Support tooling for moderation, user/role management, and platform KPIs.
6. G6 — Establish a repeatable, auditable requirements-to-release process with automated verification.

### 1.5 Non-goals
- Public REST/Web API or mobile client (not in scope for this release).
- Payment, subscriptions, advertising, or multi-tenancy billing.
- Email/SMS delivery infrastructure and third-party OAuth providers (currently not wired up).
- Full-text search engine, CDN, or container orchestration (deferred; see Section 13).

---

## 2. Professional requirements process

This section defines *how* requirements are managed on this project. It applies to every change, from a new feature to a defect fix that changes behaviour.

### 2.1 Requirements lifecycle

| Phase | Entry criteria | Activities | Exit criteria / gate | Gate owner |
|---|---|---|---|---|
| **1. Discover** | Idea, incident, or stakeholder need logged | Capture problem statement, users, and rough value; assign a request ID | Need is clearly written and linked to a goal (G1–G6) | Product Owner |
| **2. Define** | Need accepted | Draft user story, scope boundary, personas affected, constraints, initial MoSCoW priority | Story is *Ready* (Section 2.4) | Product Owner + BA/Analyst |
| **3. Specify** | Story is Ready | Write functional requirements with acceptance criteria, NFR impact, UX notes, and traceability | Requirement reviewed for completeness and testability | Engineering Lead |
| **4. Review & approve** | Specification complete | Review with Engineering, QA, Security; resolve open questions; estimate | Signed off and version-bumped in this PRD | Approvers (signature table) |
| **5. Implement & trace** | Requirement approved | Break into tasks; implement following the architecture in Section 10; update traceability matrix | Code merged; each requirement has a trace link | Engineering Lead |
| **6. Verify & validate** | Code merged | Unit tests (NUnit), manual/UAT scripts against acceptance criteria, regression pass | All acceptance criteria pass; no open Sev-1/Sev-2 defects | QA Lead |
| **7. Release & monitor** | QA gate passed | Deploy, smoke test, watch Serilog logs and KPIs | Release accepted; monitoring stable for the agreed soak period | Product Owner + Operations |
| **8. Change control** | Any post-approval change | Raise change request, impact analysis, re-approval, version bump | CR closed with updated PRD and tests | Product Owner + Engineering Lead |

### 2.2 Roles and responsibilities (RACI)

| Activity | Product Owner | Analyst | Eng. Lead | Developer | QA Lead | Security / Ops |
|---|---|---|---|---|---|---|
| Problem statement / vision | **A/R** | C | C | I | I | I |
| Requirements specification | A | **R** | C | C | C | C |
| Architecture & estimation | I | C | **A/R** | R | C | C |
| Implementation | I | I | A | **R** | I | I |
| Test strategy & execution | I | C | C | C | **A/R** | C |
| Security review | I | C | C | C | C | **A/R** |
| Release decision | **A/R** | I | C | I | C | C |
| PRD version control | **A** | R | C | I | C | I |

*A = Accountable, R = Responsible, C = Consulted, I = Informed.*

### 2.3 Requirement attributes and ID convention
- **ID format:** `FR-<DOMAIN>-<NN>` (functional), `NFR-<NN>` (non-functional), `JRN-<NN>` (journey), `RSK-<NN>` (risk).
- **Attributes per requirement:** ID, description, priority (MoSCoW), status, acceptance criteria, owner, source/trace link.
- **Status values:** Implemented · Partial · Proposed · Deferred · Rejected.
- **Priority:** **Must** — release cannot ship without it; **Should** — important, negotiable scope; **Could** — nice-to-have; **Won't** — explicitly out of scope this release.

### 2.4 Definition of Ready / Definition of Done

**Definition of Ready (a requirement may enter a sprint only when):**
- [ ] Problem and target user are stated.
- [ ] Acceptance criteria are written and testable.
- [ ] Scope boundaries and dependencies are identified.
- [ ] Priority is agreed and the item is estimated.
- [ ] Design/UX and data-model impact are understood.
- [ ] Security and NFR impact are flagged for review.

**Definition of Done (a requirement may be called complete only when):**
- [ ] Code follows the Clean Architecture layering in Section 10; no Domain/Application dependency on Infrastructure or Web.
- [ ] Commands/queries and handlers follow the existing Cortex.Mediator convention.
- [ ] Unit tests exist for new/changed handlers (NUnit + Moq/AutoMock + Shouldly) and pass.
- [ ] Acceptance criteria verified; UAT evidence recorded.
- [ ] Logging and user-facing error handling follow existing patterns (Serilog, TempData `ResponseModel`).
- [ ] Traceability matrix (Section 15) updated; PRD status changed to **Implemented**.
- [ ] Code reviewed and merged; release notes updated.

### 2.5 Validation and acceptance
- **Automated:** `dotnet test BlogSite.slnx` must be green. As of 2026-12-12 this means **55 passing tests in the single `Test/Blog.Application.Tests` project** (42 unit + 13 HTTP/service-level integration tests under `IntegrationTests/`). The `WebApplicationFactory` fixture lives in the matching web project at `src/BlogSite.Web/BlogSiteWebApplicationFactory.cs` and uses EF Core InMemory. CI runs restore/build/test on every push and PR (`.github/workflows/ci.yml`).
- **UAT:** Each journey in Section 6 has a corresponding manual script with steps, expected result, and sign-off fields. QA records pass/fail against the acceptance criteria in Section 7.
- **Security gate:** Verify role authorization attributes, anti-forgery tokens on POSTs, and that no connection strings or secrets are committed (see RSK-01).

### 2.6 Change control
Any change to an approved requirement is raised as a **Change Request** containing: CR ID, affected requirement ID(s), reason, impact on scope/time/cost/risk, and requester. The Product Owner and Engineering Lead approve or reject. Approved CRs increment the PRD minor version, update affected sections and the revision history, and re-trigger the verification gate. No code may be merged for a changed behaviour without an updated PRD.

**CR-001 (2026-12-11, corrected 2026-12-12, documentation-only, pending sign-off).** Affected: AUTH-02, BLOG-04, BLOG-06, POST-03, TAX-01, COM-02, ADM-02, NFR-02; new risks RSK-09…RSK-13; Sections 7.9, 9, 13, 15, 16. AUTH-01 was initially marked Partial in error and has been restored to Implemented. Reason: the approved baseline conflated "implemented" with "correct"; a full CRUD review found documented gaps. A 2026-12-12 Account re-check removed the incorrect registration/2FA gap claims and narrowed RSK-11 to the logout redirect. Impact: no code, scope, time or cost change; status values now reflect code as-is; verification is unchanged (51 passing tests). Requester: Engineering. Approvers: Product Owner / Engineering Lead (signature table above).

**CR-002 (2026-12-12, documentation-only, pending sign-off).** Affected: §7.9 (all 11 sub-sections), BLOG-06, §13 risk status, §15 traceability, §16. Reason: §7.9 in v1.1 described the current behaviour including its defects; the requirement is to specify the correct target process with the defects listed separately. Impact: no code or behaviour change; the defects remain open and are marked **Proposed**; FR statuses are unchanged except BLOG-06, which now matches its implemented cascade soft delete. Requester: Engineering. Approvers: Product Owner / Engineering Lead (signature table above).

**CR-003 (2026-12-12, behaviour fix, pending sign-off).** Affected: AUTH-02, RSK-11, §7.9.1, §13, §15, §16. Reason: the account-process review confirmed that logout redirected back to itself. Change: `AccountController.Logout` honours only local return URLs via `Url.IsLocalUrl` and otherwise redirects to `Home/Index`; added `Logout_WithoutReturnUrl_RedirectsHomeAndClearsSession`. Impact: logout behaviour only; no schema or configuration change; `dotnet test BlogSite.slnx` → **52 passed / 0 failed** (42 unit + 10 integration). Requester: Engineering. Approvers: Product Owner / Engineering Lead (signature table above).

**CR-004 (2026-12-12, behaviour addition, pending sign-off).** Affected: AUTH-07, §7.9.1, §15, §16. Reason: views linked to `/Account/Manage` but no page existed. Change: added `ProfileModel`, GET/POST `AccountController.Manage` and `Views/Account/Manage.cshtml` with anti-forgery, validation, duplicate-email rejection and a `TempData` success message; registration date is display-only. Impact: new authenticated feature only; no schema or configuration change; `dotnet test BlogSite.slnx` → **54 passed / 0 failed** (42 unit + 12 integration). Requester: Engineering. Approvers: Product Owner / Engineering Lead (signature table above).

**CR-005 (2026-12-12, navigation fix, pending sign-off).** Affected: §7.9.1, §15, §16. Reason: `Views/Shared/_NavbarPartial` and `_LoginPartial` still targeted unmapped Identity Razor Pages, so the Profile link (and Login/Register/Logout) could not resolve. Change: both partials now use MVC `asp-controller`/`asp-action` for `Account/Manage`, `Account/Login`, `Account/Register` and `Account/Logout` (POST with anti-forgery); added `RootNavbar_ForSignedInUser_LinksToProfilePage`. Impact: navigation only; no schema or configuration change; `dotnet test BlogSite.slnx` → **55 passed / 0 failed** (42 unit + 13 integration). Requester: Engineering. Approvers: Product Owner / Engineering Lead (signature table above).

---

## 3. Problem statement and opportunity

### 3.1 Problem
- Readers have no single place to discover multiple independent blogs and filter them by topic (tags/categories).
- Would-be authors face friction: there is no clear, self-service path from reader to blog owner (the current promotion flow exists but is not prominent or documented as a product journey).
- Platform operators lack a consistent moderation and oversight workflow spanning posts, comments, reports, users, and roles.
- Engineering has no formal, traceable requirements process; behaviour is implicit in code and tests, making change risky.

### 3.2 Opportunity
Formalise the existing platform as a product with a documented baseline, close the security/quality gaps, then grow engagement (comments, saved posts, support conversations) and scale discovery.

### 3.3 Success measures (see also Section 12)
Adoption of the documented process, reduction of escaped defects, faster onboarding of new bloggers, and increased reader engagement — each with a measurable target agreed at release planning.

---

## 4. Stakeholders and personas

| Persona | Description | Primary needs |
|---|---|---|
| **Anonymous visitor** | Unauthenticated reader arriving from a link or blog list | Browse active blog sites and published posts; filter by tag/category; read post detail; submit a comment/report |
| **Reader** | Registered user, default role on registration | Save posts to library, contact support, request Blogger role, comment |
| **Blogger** | Reader promoted to author; owns exactly one blog site | Manage blog profile, categories, tags, and posts (draft/publish), moderate comments, view own post list |
| **Support** | Staff role (`Support`) | Access Admin area: view/manage blogs, posts, categories, tags, reports, messages, users and roles; block users |
| **Admin** | Staff role (`Admin`) | Same operational surface as Support, plus full administrative control |
| **Product Owner / QA / Ops** | Internal stakeholders | Traceability, acceptance evidence, observability, and safe releases |

**Role capability summary (as implemented):**

| Capability | Anonymous | Reader | Blogger | Support | Admin |
|---|---|---|---|---|---|
| Browse published content | Yes | Yes | Yes | Yes | Yes |
| Comment / report | Yes | Yes | Yes | Yes | Yes |
| Library (saved posts) | No | Yes | No* | No* | No* |
| Support messaging | No | Yes | No* | No* | No* |
| Request Blogger role | No | Yes | — | — | — |
| Create / manage own blog & posts | No | No | Yes | — | — |
| Moderate comments on own blog | No | No | Yes | — | — |
| Admin area (dashboard, reports, users, roles, messages, content oversight) | No | No | No | Yes | Yes |
| Add / remove user roles | No | No | No | Yes | Yes |

\* These endpoints are authorized for the `Reader` role; a user promoted to Blogger who no longer holds `Reader` may lose access — see RSK-05 and NFR-04.

---

## 5. Scope

### 5.1 In scope (baseline release — implemented)
- Identity: registration, login/logout, role assignment, role-based area authorization.
- Public discovery: blog list, blog-by-slug, about page, post detail, tag/category filters, "load more" paging.
- Blogger workspace: blog profile, categories, tags, posts, comments moderation.
- Reader engagement: comments, reports, library, support messages.
- Admin/Support workspace: dashboard KPIs, blog/post/category/tag/report/message/user/role management, blocked-user list.
- Non-functional baseline: Clean Architecture layering, EF Core migrations, sequential GUID IDs, soft-delete via `Status`, Serilog daily file logs, unit tests for handlers.

### 5.2 Out of scope / deferred (Won't this release)
- Email/SMS delivery, external login providers, two-factor enrolment UI.
- REST API, SPA/mobile clients, real-time chat transport (current messaging is request/response).
- Search engine, CDN, image storage beyond local file upload, containerisation, CI/CD pipeline (proposed in Phase 1/3).

### 5.3 Release slicing

| Release | Theme | Requirements | Exit criteria |
|---|---|---|---|
| **R0 — Baseline** | Document and stabilise what exists | All Section 7 items marked Implemented | PRD approved; all unit tests pass; UAT on core journeys |
| **R1 — Hardening** | Security, config, quality | AUTH-03, AUTH-04, NFR-01, NFR-02, NFR-04, RSK-01..05 | No secrets in repo; lockout enforced; integration tests added |
| **R2 — Engagement** | Discoverability and reader experience | DISC-07, COM-04, NFR-06, UX polish | Agreed adoption/engagement KPIs met in UAT |
| **R3 — Scale & operations** | Performance, CI/CD, observability | NFR-03, NFR-07, NFR-08, RSK-06 | Pipeline green; dashboards/alerts in place |

---

## 6. User journeys

**JRN-01 — Registration and reader onboarding.** Visitor opens Register → submits name, email, date of birth, password → account created in `Reader` role → signed in and redirected home. *Alternate:* duplicate email/weak password → validation errors shown.

**JRN-02 — Reader becomes a blogger.** Signed-in Reader opens "Start own blog" → submits blog name/description → slug generated (Slugify) and uniqueness validated → blog site created → user added to `Blogger` role → blogger workspace available.

**JRN-03 — Authoring and publishing.** Blogger opens Create Post → enters title/body, uploads thumbnail, selects categories and tags, chooses `Draft` or `Publish` → command creates post + join records with sequential GUID → success message via TempData → post appears in own DataTables list (and in public feeds only when Published/Active).

**JRN-04 — Public discovery.** Visitor opens `/blog-list` → sees active blog sites and active tags → opens a blog by slug → sees its categories and used tags → filters posts by category/tag → clicks "load more" (5 per page) → opens post detail with tags and approved comments.

**JRN-05 — Comment and moderation.** Visitor/reader submits name, email, comment on a post → comment stored → blogger sees comments for managed blog sites and approves/deletes them → only active comments appear on the public post.

**JRN-06 — Report and review.** Reader submits a report against a post → Admin/Support sees it in the reports list → staff deletes/resolves it.

**JRN-07 — Library and support.** Reader saves a post to library (de-duplicated by unique `(user, post)` index) → views `/user/library` → removes a saved post. Separately, Reader sends a support message → Admin/Support sees it in the message list and replies; reader retrieves the conversation.

**JRN-08 — Administration.** Admin/Support opens dashboard → sees totals for users, blog sites, categories, tags, posts, comments → searches users (including blocked), adds/removes roles, blocks users → manages restricted/inactive blog sites.

---

## 7. Functional requirements

Status legend: **Implemented** (verified in code) · **Partial** (gap documented) · **Proposed** (planned).

### 7.1 Authentication, accounts and authorization (AUTH)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| AUTH-01 | Register with first/last name, date of birth, email and password; default to `Reader` role | Must | Implemented | Unique email enforced; password rules applied; user auto-signed-in on success; errors shown on failure. Verified by `AuthIntegrationTests.Register_AssignsReaderRole` — anonymous POST returns 302 and assigns `Reader` |
| AUTH-02 | Login/logout with optional "remember me" and safe return URL | Must | Implemented | Valid credentials sign in; invalid shows error; logout clears the session and redirects Home when no safe local return URL is supplied; the 2FA branch is unreachable in this release. Verified by `AuthIntegrationTests.Logout_WithoutReturnUrl_RedirectsHomeAndClearsSession` (RSK-11 resolved) |
| AUTH-03 | Enforce lockout after repeated failed logins | Should | Partial | Identity options configure 5 attempts / 5 minutes, but `PasswordSignInAsync` currently passes `lockoutOnFailure: false`; must be enabled and tested |
| AUTH-04 | Email verification before full access | Should | Proposed | Confirmation token generated but no sender is wired and `RequireConfirmedEmail = false`; decision required |
| AUTH-05 | Promote a Reader to Blogger on creating a blog | Must | Implemented | `BlogController` adds `Blogger` role after successful blog creation; role visible in user roles |
| AUTH-06 | Role-based access to areas and actions | Must | Implemented | Admin/Support → Admin area; Blogger → Blogger area; Reader → Reader-only endpoints; unauthorized → AccessDenied |
| AUTH-07 | Store profile metadata (name, DOB, registration date) | Should | Implemented | Values persisted on `ApplicationUser`; viewable and editable at `/Account/Manage`, with registration date read-only (CR-004) |

### 7.2 Blog site management (BLOG)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| BLOG-01 | Blogger creates a single blog with name, description and unique slug | Must | Implemented | Slug lower-cased, dashes collapsed, unique index enforced; duplicate slug rejected |
| BLOG-02 | Blogger updates blog profile | Must | Implemented | Change persisted; slug uniqueness preserved; timestamps updated |
| BLOG-03 | Public "About" page for a blog | Should | Implemented | `/blog/{slug}/about` shows blog data for the matched slug |
| BLOG-04 | Admin/Support lists all blog sites, including restricted/inactive | Must | Partial | Admin list and inactive/restricted views return correct status-filtered sets. **Gap:** paged query arguments are swapped and the restricted endpoint returns the raw request model instead of rows (RSK-09/RSK-10; see §7.9.2) |
| BLOG-05 | Activate/deactivate a blog site | Must | Implemented | Status change persisted; public list includes only Active sites |
| BLOG-06 | Delete a blog site | Should | Implemented | Delete command applies the documented cascade soft delete: site, posts and categories become `Inactive`, already-inactive categories are physically removed, and `Active` restores them. See §7.9.2 |

### 7.3 Post authoring and management (POST)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| POST-01 | Create a post with title, body, thumbnail upload, blog, categories and tags | Must | Implemented | Post gets sequential GUID; join records created for every selected category/tag; file saved via `SaveImageFile` |
| POST-02 | Draft / Publish states | Must | Implemented | `BlogStatus` stored; only `Publish` + `Active` posts appear in public queries |
| POST-03 | Edit and delete own posts | Must | Partial | Update preserves relations; delete returns deleted ID; unauthorized access blocked by area role. **Gap:** Blogger `Update`/`Delete` do not verify that the post belongs to the caller's blog (RSK-12) |
| POST-04 | Blogger post list with DataTables search/sort/paging | Must | Implemented | Returns `recordsTotal`, `recordsFiltered`, HTML-encoded row data; sort expression built from allowed columns |
| POST-05 | Admin/Support post list and delete | Must | Implemented | Admin query returns active posts with blog name; delete available |
| POST-06 | Post detail with tags and comments | Must | Implemented | Public DTO includes active tags and active comments ordered by date |
| POST-07 | Image upload validation (type/size) | Should | Proposed | Only allowed image types and bounded sizes accepted; reject with a user-facing error |

### 7.4 Taxonomy: categories and tags (TAX)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| TAX-01 | Blogger CRUD categories scoped to own blog | Must | Partial | Category belongs to blog site; duplicate name per blog rejected by filtered unique index. **Gap:** create/list are scoped to the caller's blog, but update/delete accept any category id (RSK-12) |
| TAX-02 | Blogger CRUD tags | Must | Implemented | Tag names globally unique among active rows; create/update/delete commands available |
| TAX-03 | Existence checks and search for categories/tags | Should | Implemented | Queries return boolean/search results used by validation and Select2-style pickers |
| TAX-04 | Admin/Support can manage categories and tags platform-wide | Must | Implemented | Admin area lists (with totals) and update/delete flows available |
| TAX-05 | Show only tags actually used under a blog site | Should | Implemented | `GetTagsUsedInBlogPostUnderBlogSiteQuery` filters to used, active tags |

### 7.5 Public discovery and reading (DISC)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| DISC-01 | Blog list of active sites and tags (`/blog-list`) | Must | Implemented | Only active sites/tags returned; mapped to public view models |
| DISC-02 | Blog detail by slug with categories and tags | Must | Implemented | Unknown slug handled gracefully (gap: null handling — see RSK-04); categories/tags populated |
| DISC-03 | Filter posts by blog + category and by blog + tag | Must | Implemented | Only active/published posts with active join rows returned |
| DISC-04 | Filter posts globally by tag | Should | Implemented | Returns active/published posts for the tag |
| DISC-05 | Incremental "load more" paging (5 items/page) | Must | Implemented | Endpoint returns `{ data, hasMore }`; `hasMore` correct via `Take(pageSize + 1)` |
| DISC-06 | SEO-friendly routes `/blog/{slug}`, `/blog/{slug}/post/{id}`, `/blog/{slug}/about` | Should | Implemented | Routes resolve to expected actions; slugs lower-case and hyphenated |
| DISC-07 | Full-text / keyword search across posts | Could | Proposed | Search returns ranked results within acceptable latency (target in NFR-03) |

### 7.6 Comments (COM)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| COM-01 | Anonymous/reader comment with name, email, text on a published post | Must | Implemented | Validation: name 2–150, valid email, text ≥ 2 (message says 5); anti-forgery token required; 200 on success |
| COM-02 | Threaded replies via `ParentCommentId` | Should | Partial | Self-referencing relation with Restrict delete; replies visible under parent. **Gap:** the command accepts `ParentCommentId` but no endpoint or view submits it — replies are rendered client-side only (RSK-13) |
| COM-03 | Blogger moderation: list, approve, delete comments for managed blog | Must | Implemented | Blogger sees only own blog's comments; approve changes status; delete removes row |
| COM-04 | Spam protection (rate limiting / CAPTCHA) | Should | Proposed | Repeated submissions from one source throttled; no automated spam accepted |

### 7.7 Library, reports and support (ENG)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| ENG-01 | Reader saves a post to a personal library | Must | Implemented | Duplicate check prevents second row; unique `(user, post)` index enforced |
| ENG-02 | Reader lists and removes saved posts | Must | Implemented | `/user/library` lists titles; delete removes by user+post |
| ENG-03 | Reader/visitor reports a post | Must | Implemented | Validated text (≤1000), stored with post reference; 200 on success |
| ENG-04 | Admin/Support reviews and deletes reports | Must | Implemented | Admin report list + delete command available |
| ENG-05 | Reader sends support message; staff sees and replies | Should | Implemented | Message persisted with sender/recipient IDs; `GetUserMessagesQuery` retrieves conversation |

### 7.8 Administration and operations (ADM)

| ID | Requirement | Priority | Status | Acceptance criteria |
|---|---|---|---|---|
| ADM-01 | Dashboard KPIs: users, blog sites, categories, tags, posts, comments | Must | Implemented | Counts use active-status filters (users: not blocked); failures logged and view still rendered |
| ADM-02 | User list with paging, search and blocked-user view | Must | Partial | DataTables payload; blocked users query available. **Gap:** `GetUserData` returns `Json(model)` instead of the built rows; role badges are HTML-encoded so they display as literal markup (RSK-10) |
| ADM-03 | Add/remove roles for a user | Must | Implemented | Role changes persisted via `UserManager`; allowed roles surfaced from role manager |
| ADM-04 | Block / unblock users | Must | Implemented | Status reflected in user list and counted as blocked on dashboard |
| ADM-05 | Manage messages, reports and content from one area | Must | Implemented | Controllers present for each entity in Admin area |
| ADM-06 | Audit trail of administrative actions | Should | Proposed | Who/what/when recorded for role, status and delete actions |

---

### 7.9 CRUD operation catalogue (target process — 2026-12-12)

This catalogue defines the **intended correct process** for every Create/Read/Update/Delete operation. Where the implementation differs, the last column records the gap and marks the fix **Proposed**; it is not a claim that the code already behaves this way. This is a documentation-only change (CR-002) — no behaviour was altered. Each `Proposed` item must pass the Definition of Done in §2.4 before its FR status changes to **Implemented**. Risk markers (`RSK-09`…`RSK-13`) are in Section 13.

**Target chain for every mediated CRUD operation:**
1. Controller binds/maps the web model, stamps timestamps from `IServerTime`, and sends the message through `IMediator` (Cortex.Mediator).
2. **Authorize the resource, not just the area:** derive the owning blog/user from the authenticated principal; never trust a posted id for ownership; reject foreign resources with `NotFound()` / `Forbid()`.
3. **Anti-forgery on every state-changing POST**, including AJAX endpoints (global `AutoValidateAntiforgeryToken`, or `[ValidateAntiForgeryToken]` plus a request-verification header in client scripts).
4. **Validate before mutation:** ModelState, uniqueness (`*ExistCheckQuery`, `CheckLibraryQuery`) and image type/size (POST-07); return 400 with field-level errors.
5. **Handler:** assign a sequential GUID for new aggregates, load the tracked entity for updates, return a not-found result instead of dereferencing null, and call `SaveAsync(ct)` exactly once. Soft-deletable entities set `Status.Inactive` and **do not** call `RemoveAsync`.
6. **Respond** with a View, a DataTables payload (`recordsTotal`, `recordsFiltered`, `data`), `{ data, hasMore }`, or a JSON status; set `TempData["ResponseMessage"]` only on genuine success and log failures with `ILogger`.
7. **Read endpoints** filter by `Status.Active`, `PostStatus.Publish`, active join rows and approved comments; they return 404 for unknown slugs/ids and pass paging arguments in the order `(pageIndex, pageSize, searchText, sortOrder)`.

#### 7.9.1 Account / `ApplicationUser` — AUTH-01/02/07, ADM-03/04

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | 1. GET `/Account/Register` renders the form. 2. POST validates name/DOB/email/password → `UserManager.CreateAsync` → `AddToRoleAsync(user, "Reader")` → `SignInAsync` → local redirect. If AUTH-04 is later enabled, redirect to a **mapped** confirmation page. | Anonymous (no global authorize filter) | User + `Reader` role; signed in | **Implemented** — verified by `AuthIntegrationTests.Register_AssignsReaderRole`. Email sender remains Proposed |
| **Session** | Login uses `PasswordSignInAsync` with lockout; logout signs out and redirects Home unless a safe local return URL is supplied. | Anonymous / Authenticated | Session cleared; user lands on Home | **Implemented** (CR-003; RSK-11 resolved) |
| **Read** | `/Account/Manage` shows the signed-in user's name, DOB, email and registration date. Admin `GetUserData` / `GetBlockedUserData` still need the built DataTables payload with encoded role text. | Owner / Admin, Support | Profile view; correct admin rows | **Implemented** for the profile page and its navigation links (CR-004/CR-005); admin payload remains **Proposed** (RSK-10) |
| **Profile update** | POST `/Account/Manage` with AF validates fields and email uniqueness, updates first/last name, DOB and email (keeping `UserName` in sync), flashes success and redirects to the same page. | Owner | Updated profile | **Implemented** (CR-004) |
| **Update** | `AddUserRole` / `RemoveUserRole` / `Block` / `UnBlock` validate AF and user existence, then call the Identity managers; flash text matches the action. | Admin, Support | Correct role/block state | **Proposed:** `RemoveUserRole` has no AF; AddUserRole says "removed role"; no null guards (RSK-12) |
| **Delete** | No user deletion; blocking is the reversible equivalent (`IsBlocked`, `LockoutEnd`) and unblocking restores access. | Admin, Support | Account retained | **Implemented** |

#### 7.9.2 Blog site / `Blogsite` — BLOG-01…06, AUTH-05

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | GET `/blog/start-own-blog` shows the form; POST sends `BlogSiteAddCommand`, checks slug uniqueness before insert, generates the slug and promotes the user to `Blogger` in the same logical operation. A duplicate slug produces a clear field error. | Reader | Blog created; `Reader` role retained | **Proposed:** uniqueness relies on the DB index with no friendly duplicate error |
| **Read** | Public `/blog-list`, `/blog/{slug}` and `/blog/{slug}/about`; owner queries derive the blog from the current user; admin lists pass `(pageIndex, pageSize, searchText, sortOrder)` in that order and return the projected rows; unknown slugs return 404. | Anonymous / Blogger / Admin, Support | Views + correct DataTables payloads | **Proposed:** swapped arguments (RSK-09), restricted endpoint returns `Json(model)` (RSK-10), `BlogSiteAbout` has no null guard |
| **Update** | Blogger derives the blog from the current user (client-supplied id ignored); Admin loads by id and returns `NotFound()` when absent; both revalidate slug uniqueness and stamp `UpdatedAt`. | Blogger / Admin, Support | Only the owned blog is updated | **Proposed:** Blogger update trusts the model id; ownership is not enforced (RSK-12) |
| **Delete / status** | Soft-delete cascade: site, posts and categories become `Inactive` and inactive categories may be physically removed; `Active` restores all three. If physical deletion is chosen instead, honour `Restrict` foreign keys with a clear error. | Admin, Support | Reversible status change | **Implemented** — target is the existing cascade soft delete; BLOG-06 wording corrected to match |

#### 7.9.3 Blog post / `BlogPost` — POST-01…06

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | GET EditorJS form; POST resolves the blog from the current user, validates image type/size and sanitizes the filename, writes the thumbnail, then sends `BlogPostAddCommand` with its category/tag joins. | Blogger | New post in `Draft` or `Publish` | **Proposed:** no image validation / filename sanitization (RSK-08, POST-07) |
| **Read** | Owner and admin DataTables use encoded rows and an allowlist of sort columns; advanced search uses a deployed `GetBlogPostSp` (or an equivalent EF query); public detail/feeds filter active/published rows, approved comments and active joins, and return 404 for unknown ids. | Blogger / Admin, Support / Anonymous | Correct lists and `PublicBlogPostDto` | **Proposed:** stored procedure absent (§14 P-01); no sort-column allowlist |
| **Update** | Load the post, verify its `BlogsiteId` belongs to the current blogger (staff may edit any), validate an optional replacement thumbnail, then replace category/tag joins while preserving original timestamps. | Blogger / Admin, Support | Only the owned post changes | **Proposed:** no ownership check (RSK-12) |
| **Delete** | Load the post, verify ownership, set `Status.Inactive` and save — **do not** call `RemoveAsync`; return the deleted id. | Blogger / Admin, Support | Soft-deleted post hidden from public feeds | **Proposed:** handler calls `RemoveAsync` → physical delete (RSK-13) |

#### 7.9.4 Category / `Category` — TAX-01/03/04

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF on both form and Select2 paths; resolve the blog from the current user; duplicate check scoped to that blog; inline creation returns `{ id, text }`. | Blogger / Admin, Support | Category scoped to its blog | **Proposed:** Blogger `Select2Create` has no AF (RSK-12) |
| **Read** | Blogger list scoped to owned blog; staff list platform-wide; search for pickers; public blog page uses active categories with post counts. | Blogger / Admin, Support / Anonymous | Correct DataTables rows / `CategoryDto` | **Implemented** |
| **Update** | Load the category, verify it belongs to the current blogger's blog (staff may edit any), duplicate-check excluding the current id, map onto the tracked entity preserving `BlogsiteId`. | Blogger / Admin, Support | Only the owned category changes | **Proposed:** no ownership check/null guard and wrong flash type (RSK-12) |
| **Delete** | Verify ownership, set `Status.Inactive`, save without `RemoveAsync`, and flash `Success`. | Blogger / Admin, Support | Soft-deleted category | **Proposed:** physical delete and `Danger` flash on success (RSK-13) |

#### 7.9.5 Tag / `Tag` — TAX-02/03/04/05

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF on Blogger and Admin create paths; the duplicate check treats an absent `Id` as a create; inline creation returns `{ id, text }`. | Blogger / Admin, Support | Tag unique among active rows | **Proposed:** Blogger create has no AF; nullable `Id` compared to `Guid.Empty` (RSK-12) |
| **Read** | Provide a working Blogger Tag index view (or remove the action); staff DataTables/search; public active tags and tags used under a blog. | Blogger / Admin, Support / Anonymous | Correct lists and pickers | **Proposed:** `Blogger/TagController.Index()` has no view |
| **Update** | Admin loads the tracked `Tag` and maps onto it (preserving `Status` and timestamps), then duplicate-checks excluding the current id. | Admin, Support | Correct tag update | **Proposed:** handler maps a new entity and calls `EditAsync`; nullable `Id` check (RSK-13) |
| **Delete** | Set `Status.Inactive`, save without `RemoveAsync`. | Admin, Support | Soft-deleted tag | **Proposed:** physical delete (RSK-13) |

#### 7.9.6 Comment / `Comment` — COM-01…03

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF; validate name/email/text; persist `ParentCommentId` through the endpoint; default to `Inactive` pending; rate-limit repeated submissions. | Anonymous / Reader | Pending comment with real threaded replies | **Proposed:** replies are client-side only; no anti-spam (COM-02/COM-04, RSK-13) |
| **Read** | Public detail returns only approved/active comments ordered by date; the blogger list is scoped to the owner's blog. | Anonymous / Blogger | Correct comment lists | **Implemented** |
| **Update (moderate)** | AF; verify the comment belongs to a blog owned by the caller; set `Status.Active` and save. | Blogger | Approved comment becomes visible | **Proposed:** no AF or ownership check (RSK-12) |
| **Delete** | Verify ownership, then explicitly hard-delete the comment (or introduce a `Deleted` status if moderation history must be retained). | Blogger | Comment removed | **Proposed:** no ownership check (RSK-12) |

#### 7.9.7 Report / `Report` — ENG-03/04

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF; validate report text (≤ 1000) and post reference; send `AddReportCommand`. | Anonymous / Reader | Stored report | **Proposed:** no AF (RSK-12) |
| **Read** | Staff DataTables payload with report text, post title, blog name and date. | Admin, Support | Correct rows | **Implemented** |
| **Update** | None — reports are resolved by deletion only. | — | — | **Implemented (N/A)** |
| **Delete** | Set `Status.Inactive`, save without `RemoveAsync`. | Admin, Support | Soft-deleted report | **Proposed:** physical delete (RSK-13) |

#### 7.9.8 Message / `Message` — ENG-05

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF on both endpoints; `SenderId` from Identity; `RecipientId` derived server-side from the support role rather than accepted from the client. | Reader / Admin, Support | Stored message | **Proposed:** Admin endpoint has no AF and trusts the posted recipient (RSK-12) |
| **Read** | Reader endpoint derives the user from `ClaimsPrincipal` and validates AF; staff endpoint validates a role-authorized `userId`; remove the stale `userId` field from `chat.js`. | Reader / Admin, Support | Only the permitted conversation | **Proposed:** reader endpoint has no AF; stale client field |
| **Update / Delete** | None — conversations are append-only. | — | — | **Implemented (N/A)** |

#### 7.9.9 Library / `Library` — ENG-01/02

| Operation | Target process | Access | Expected result | Current gap / status |
|---|---|---|---|---|
| **Create** | AF; derive `ApplicationUserId` from Identity (ignore any posted value); de-duplicate with `CheckLibraryQuery` and the unique `(ApplicationUserId, BlogPostId)` index. | Reader | Saved post for the signed-in reader | **Proposed:** no AF and caller-supplied user id accepted (RSK-12) |
| **Read** | `/user/library` lists only the signed-in reader's saved posts. | Reader | Correct library view | **Implemented** |
| **Update** | None — membership is add/remove only. | — | — | **Implemented (N/A)** |
| **Delete** | AF; derive the user from Identity, delete by `(user, post)`, and treat a missing row as a no-op. | Reader | Row removed; second delete harmless | **Proposed:** no AF (RSK-12) |

#### 7.9.10 Post–category / post–tag join entities — POST-01/03

**Target process:** no standalone CRUD endpoints. Rows are created by `BlogPostAddCommandHandler` and replaced by `BlogPostUpdateCommandHandler` only after validating that each selected category/tag belongs to the post's blog; both join tables cascade on post/category/tag deletion (§9, `ApplicationDbContext.cs:136-171`). **Proposed:** no cross-blog validation of selected ids today.

#### 7.9.11 Roles and administrative read models — ADM-01/03/05

**Target process:** `Admin/Role/Index` remains read-only; role membership is changed only through AF-protected `UserManagement` actions with user-existence checks and accurate flash text; `Admin/Dashboard/Index` executes the six count queries and still renders a partially filled model when a query fails. **Proposed:** `RemoveUserRole` lacks AF, `AddUserRole` reports the wrong action, and the user-list payload is broken (RSK-10/RSK-12).

---

## 8. Non-functional requirements

Targets below are **proposed** and must be validated in R1–R3; they are not claims of current measured performance.

| ID | Category | Requirement | Proposed target / measure | Status |
|---|---|---|---|---|
| NFR-01 | Security | No credentials or secrets committed to source control | Connection string moved to user-secrets/env/vault; secret scanning in CI | Proposed |
| NFR-02 | Security | Enforce anti-forgery on all state-changing POSTs | All mutating controller actions decorated; automated check in CI | Partial |
| NFR-03 | Performance | Public list/detail pages remain responsive under load | p95 < 500 ms for read endpoints at agreed concurrency; measure before fixing target | Proposed |
| NFR-04 | Security | Consistent authorization across role transitions | Role changes do not strand users without access to their own features; automated role-matrix tests | Proposed |
| NFR-05 | Reliability | Data integrity via migrations and transactional saves | All schema changes through EF Core migrations; `SaveAsync` after each command | Implemented |
| NFR-06 | Usability | Accessible, consistent UI across three areas | WCAG 2.1 AA for critical flows; keyboard navigation and labelled forms | Proposed |
| NFR-07 | Observability | Structured logs with correlation and error detail | Serilog rolling daily file logs; add request IDs and alerting on error spikes | Partial |
| NFR-08 | Maintainability | Clean layering and automated verification | Domain/Application never reference Infrastructure/Web; handler unit tests pass; add integration tests | Partial |
| NFR-09 | Compatibility | Modern browsers, responsive layouts | Latest two versions of major browsers; mobile breakpoints verified | Proposed |
| NFR-10 | Privacy | Handle commenter/report emails responsibly | Document retention and display policy; avoid exposing emails publicly | Proposed |

---

## 9. Domain model (summary)

| Entity | Key | Important fields / relations |
|---|---|---|
| `ApplicationUser` | Guid | First/last name, DOB, registration date; one `Blogsite`; sent/received `Message`s; roles via Identity |
| `Blogsite` | Guid | Name, Description, unique Slug, AuthorId, Status, timestamps; has `Category`s and `BlogPost`s |
| `BlogPost` | Guid | Title, Body, ThumbnailPath, `BlogStatus`, `Status`, timestamps, `BlogsiteId`; has `BlogPostCategory`, `BlogPostTag`, `Reports`, `Comments` |
| `Category` | Guid | Name (unique per blog among active), `BlogsiteId`, `Status`; join rows to posts |
| `Tag` | Guid | Name (unique among active), `Status`; join rows to posts |
| `BlogPostCategory` / `BlogPostTag` | composite | Post–category/tag links with timestamps and `Status` |
| `Comment` | Guid | Name, Email, Text, `BlogPostId`, `ParentCommentId`, `Status`, `CreateAt` |
| `Report` | Guid | ReportText, `BlogPostId`, timestamps |
| `Message` | Guid | Text, `SenderId`, `RecipientId`, CreatedAt |
| `Library` | Guid | `ApplicationUserId`, `BlogPostId` (unique pair), `Status`, CreatedAt |

Enums: `Status` (Active/Inactive-style soft delete), `BlogStatus` (Draft/Publish), `UserType` (Blogger/Reader/Admin/Support). IDs use `IdentityGenerator.NewSequentialGuid()`. Schema evolves only through EF Core migrations in `src/BlogSite.Infrastructure/Data/Migrations`.

**Delete semantics as implemented (2026-12-11):** only `BlogSiteRepository.DeleteAsync` is a genuine soft-delete cascade (site, posts and categories become `Inactive`; already-inactive categories are physically removed; `ActiveAsync` restores them). `BlogPostDeleteCommandHandler`, `CategoryDeleteCommandHandler`, `TagDeleteCommandHandler` and `ReportDeleteCommandHandler` set `Status = Inactive` and then call `RemoveAsync`, which marks the tracked entity `Deleted`; EF Core therefore issues a physical `DELETE`. `CommentDeleteCommandHandler` hard-deletes by predicate and `Library` deletion removes the row outright. This divergence is tracked as RSK-13 and detailed in §7.9.

---

## 10. Technical architecture and engineering process

### 10.1 Layering (dependency rule: inward only)

```
Web (Areas: Admin / Blogger / Reader; MVC controllers, models, Razor views)
   ↓ uses IMediator, IMapper, Identity
Application (CQRS commands/queries + handlers; repository contracts; IApplicationUnitOfWork)
   ↓ depends on
Domain (entities, enums, DTOs, contracts, utilities)   ← no outward dependencies
   ↑ implemented by
Infrastructure (EF Core DbContext, repositories, UnitOfWork, Identity, seeds, migrations, ServerTime)
```

### 10.2 Request flow (typical)
Controller → build command/query (Mapster where applicable) → `IMediator.SendCommandAsync/SendQueryAsync` → handler → `IApplicationUnitOfWork` repository → EF Core → entity/DTO → view/JSON. Cross-cutting: Serilog logging, TempData `ResponseModel` flash messages, anti-forgery tokens, role authorization attributes.

### 10.3 Key technology decisions
- **Cortex.Mediator** for CQRS dispatch (assemblies scanned from `Program` + `BlogPostAddCommand`).
- **Mapster** for object mapping; **Slugify** for stable slugs.
- **EF Core + SQL Server** with dynamic LINQ paging (`System.Linq.Dynamic.Core`) and `Take(pageSize + 1)` for `HasMore`.
- **ASP.NET Identity** (Guid keys, custom managers, seeded roles/users).
- **Serilog** rolling daily file logs; **DataTables**-shaped JSON for admin lists.

### 10.4 Development workflow (professional practice to enforce)
1. Work from an approved requirement ID; branch per change (`feature/FR-XXX`, `fix/BUG-XXX`).
2. Implement in the correct layer; keep handlers thin and repositories responsible for query shape.
3. Add/update NUnit handler tests; run `dotnet test BlogSite.slnx` locally.
4. Add EF Core migration for every schema change; never hand-edit the database.
5. Open a pull request referencing the requirement ID; code review checks layering, tests, security and traceability.
6. Merge only when the Definition of Done (2.4) is satisfied; update PRD status and traceability.
7. Release through the gate in 2.1 phase 7; record release notes and monitor logs/KPIs.

### 10.5 Configuration and environments
- `appsettings.json` / `appsettings.Development.json`; connection string `DefaultConnection`; Serilog path `Logs/web-log-.log`.
- Development uses `UseMigrationsEndPoint`; production uses exception handler + HSTS; HTTPS redirection, static files and area routing configured in `Program.cs`.
- **Configuration status (2026-12-10):** credentials were removed from `appsettings.json`, which now ships an empty connection string; local setup uses `dotnet user-secrets` or the `ConnectionStrings__DefaultConnection` environment variable (see `README.md`). The SQL `developer` password was rotated on 2026-12-10 (P-05) with `sysadmin` rights; the new value lives only in local user-secrets. No credentials are present in tracked files.

---

## 11. Delivery roadmap

| Phase | Focus | Deliverables | Exit criteria |
|---|---|---|---|
| **Phase 0 — Baseline sign-off** | Approve this PRD; confirm scope and priorities | Approved PRD v1.0; UAT scripts for JRN-01..08 | Sign-off table completed |
| **Phase 1 — Hardening (R1)** | Security and test coverage | Secrets removed; lockout enforced; role-matrix tests; integration test project | NFR-01/02/04 pass; security review signed off |
| **Phase 2 — Engagement (R2)** | Reader experience | Comment anti-spam; keyword search; accessibility pass; UX polish | KPI targets met in UAT |
| **Phase 3 — Scale & Ops (R3)** | Performance and delivery | CI/CD pipeline, load test results, alerting, audit trail | NFR-03/07/08 verified; release process repeatable |

---

## 12. Success metrics / KPIs

| Metric | Definition | Baseline | Target | Owner |
|---|---|---|---|---|
| Requirements traceability | % of approved FRs with code + test links | 0% (no PRD) | 100% at each release | Product Owner |
| Test pass rate | % of automated tests green on main | To be measured | 100% | QA Lead |
| Escaped defects | Sev-1/2 defects found post-release | To be measured | 0 per release | QA Lead |
| Blogger activation | Registered readers who publish a blog within 30 days | To be measured | Agreed at R2 planning | Product Owner |
| Engagement | Comments + library saves per published post | To be measured | Agreed at R2 planning | Product Owner |
| Read latency | p95 of public read endpoints | To be measured | < 500 ms (provisional) | Engineering Lead |

---

## 13. Risks, assumptions and dependencies

| ID | Risk | Likelihood / Impact | Mitigation | Owner |
|---|---|---|---|---|
| RSK-01 | Credentials committed in `appsettings.json` | High / High | Move to user-secrets/environment/vault; rotate the account; add secret scanning | Eng. Lead |
| RSK-02 | Login lockout configured but not enforced (`lockoutOnFailure: false`) | Medium / Medium | Enable and add AUTH-03 tests | Developer |
| RSK-03 | No integration/UAT automation; handler tests only | High / Medium | Add integration test project in R1; UAT scripts per journey | QA Lead |
| RSK-04 | Null/not-found handling for invalid slugs and post IDs may throw | Medium / Medium | Add explicit 404 flows; UAT negative cases | Developer |
| RSK-05 | Role transition Reader → Blogger may remove Reader-only access (library/support) | Medium / Medium | Define role matrix (NFR-04) and test promotion flows | Product Owner |
| RSK-06 | No CI/CD pipeline or deployment runbook in repository | Medium / Medium | Implement pipeline and runbook in R3 | Operations |
| RSK-07 | Comment text validation message (≥5) disagrees with `MinimumLength = 2` | Low / Low | Align model validation and copy | Developer |
| RSK-08 | Local file uploads have no type/size limits | Medium / Medium | Implement POST-07 validation before production | Developer |
| RSK-09 | `GetAllBlogSitesQueryHandler` passes paging/sort arguments in the wrong order; its test mirrors the swap | Medium / Medium | Correct the handler call order, fix the test to assert the real order, and verify the admin list with an HTTP test | Developer |
| RSK-10 | `UserManagement.GetUserData` and `Admin/BlogSite.GetBlogSiteRestrictedData` return `Json(model)` instead of the projected DataTables payload | Medium / Medium | Return the built payload and add HTTP tests for both endpoints | Developer |
| RSK-11 | With no return URL, `Logout` redirected back to `Logout`; the authorization challenge then landed the user on Login instead of Home | Medium / Low | **Resolved 2026-12-12:** `Logout` validates the return URL with `Url.IsLocalUrl` and falls back to `Home/Index`; HTTP test added (CR-003) | Developer |
| RSK-12 | Anti-forgery is inconsistent and Blogger update/delete actions do not verify post/category/comment ownership | High / High | Add a global anti-forgery convention or decorate all mutating POSTs; scope commands by the caller's blog; add role-matrix and cross-user tests | Security / Ops |
| RSK-13 | Several "soft delete" handlers set `Status.Inactive` then call `RemoveAsync`, producing a physical delete; `ParentCommentId` replies are client-side only | Medium / Medium | Decide and implement consistent delete semantics; persist replies through an endpoint; align §9 with the implementation | Developer |

**Risk status (2026-12-10, after implementation phases):**
- **Resolved:** RSK-02 (lockout enforced + integration test), RSK-03 (integration tests in the existing test project + CI), RSK-04 (404 guards + nullable contracts), RSK-05 (promotion adds Blogger without removing Reader; covered by test), RSK-06 (CI workflow added; deployment runbook still to be written by Operations), RSK-07 (validation copy aligned).
- **Resolved:** RSK-01 — credentials removed from source, secret setup documented, and the shared SQL password rotated (P-05). Re-check any other local applications that used the old password.
- **Open:** RSK-08 — uploaded image type/size validation (POST-07) is still proposed.
- **Open (found 2026-12-11 during the CRUD catalogue review, §7.9):** RSK-09 — swapped paging/sort arguments in the admin blog-site list; RSK-10 — two admin JSON list endpoints return the raw request model; RSK-12 — inconsistent anti-forgery and missing ownership checks; RSK-13 — delete semantics and client-only comment replies. All four affect FRs still marked **Partial** in Section 7.
- **Target process (2026-12-12, CR-002):** §7.9 now specifies the correct process for every operation; each current deviation is marked **Proposed** and remains an open risk until fixed and verified through the Definition of Done (§2.4).
- **Resolved (2026-12-12, CR-003):** RSK-11 — `Logout` now redirects Home or to a safe local URL; AUTH-02 restored to Implemented; covered by `Logout_WithoutReturnUrl_RedirectsHomeAndClearsSession` (52 tests passing).
- **Newly found and fixed during testing:** add-command handlers did not persist `BlogSiteId` into the entities' `BlogsiteId` (blog posts, categories and comments), causing FK constraint violations on insert; `ApplicationUnitOfWork` called a relational-only API eagerly. All fixed and covered by integration tests.

**Assumptions:** SQL Server is available; single-tenant deployment; one blog per author; roles are seeded at deployment; English-language UI for this release.

**Dependencies:** SQL Server instance and migration execution; Identity role seeding; nominated Product Owner and QA owner; secret store for R1.

---

## 14. Open questions

1. Should email confirmation be mandatory before publishing (AUTH-04)?
2. Is one blog per author a hard business rule, or should multiple blogs be supported?
3. Who owns comment approval — blogger only, or staff override as well?
4. What is the data retention policy for comment/report emails (NFR-10)?
5. Are Admin and Support intended to have identical permissions, or should Support be read-only for some operations?
6. What are the agreed numeric targets for adoption and engagement KPIs at R2 planning?
7. **RESOLVED (2026-12-10, P-01) — `GetBlogPostSp` sort parameter name: `@OrderBy`.** Decision basis: no stored-procedure definition exists in the repository, in any git revision, or in any local SQL Server database (the `Blog` database contains zero procedures); the only executable contract is `Test/Blog.Application.Tests/Features/BlogPosts/Queries/GetBlogPostsAdvanceSearchQueryHandlerTest.cs:82`, which expects the key `OrderBy`. P-02 applied the decision by changing the handler key from `SortOrder` to `OrderBy`. This decision is provisional: re-open it if a DBA supplies a conflicting procedure definition. Note that the procedure itself must also be created before advanced search can work at runtime.

---

## 15. Traceability matrix (requirement → evidence)

| Requirement | Primary source(s) |
|---|---|
| AUTH-01/02/07 | `src/BlogSite.Web/Controllers/AccountController.cs`; `src/BlogSite.Web/Models/{RegisterModel,ProfileModel}.cs`; `src/BlogSite.Web/Views/Account/{Login,Register,Manage}.cshtml`; `src/BlogSite.Web/Views/Shared/{_LoginPartial,_NavbarPartial}.cshtml`; `src/BlogSite.Infrastructure/Extensions/IdentityConfiguration.cs`; `Test/Blog.Application.Tests/IntegrationTests/AuthIntegrationTests.cs` |
| AUTH-03/04 | `src/BlogSite.Web/Controllers/AccountController.cs`; `src/BlogSite.Infrastructure/Extensions/IdentityConfiguration.cs` |
| AUTH-05/06 | `src/BlogSite.Web/Areas/Blogger/Controllers/BlogController.cs`; role attributes across `Areas/*/Controllers` |
| BLOG-01..06 | `src/BlogSite.Application/Features/BlogSites/**`; `src/BlogSite.Infrastructure/Data/Repositories/BlogSiteRepository.cs`; `Areas/Admin/Controllers/BlogSiteController.cs`; `Areas/Blogger/Controllers/BlogController.cs` |
| POST-01..07 | `src/BlogSite.Application/Features/BlogPosts/**`; `src/BlogSite.Infrastructure/Data/Repositories/BlogPostRepository.cs`; `Areas/Blogger/Controllers/PostController.cs`; `Areas/Admin/Controllers/BlogPostController.cs` |
| TAX-01..05 | `src/BlogSite.Application/Features/Categories/**`, `Features/Tags/**`; corresponding repositories and controllers in Admin/Blogger areas |
| DISC-01..07 | `Areas/Reader/Controllers/HomeController.cs`; `GetPublicBlogPosts*` queries/handlers; `BlogPostRepository.cs` |
| COM-01..04 | `Areas/Reader/Controllers/CommentController.cs`; `Areas/Blogger/Controllers/CommentController.cs`; `AddCommentCommandHandler.cs`; `CommentRepository.cs` |
| ENG-01..05 | `Areas/Reader/Controllers/{Library,Report,Support}Controller.cs`; `Features/Librarys/**`, `Features/Reports/**`, `Features/Messages/**` |
| ADM-01..06 | `Areas/Admin/Controllers/**`; `Areas/Admin/Models/DashboardModel.cs`; `Features/Users/Queries/**` |
| NFR-05 | `src/BlogSite.Infrastructure/Data/ApplicationDbContext.cs`; `Data/Migrations/**`; `Features/*/Commands/*Handler.cs` |
| NFR-07/08 | `src/BlogSite.Web/Program.cs`; `src/BlogSite.Web/BlogSiteWebApplicationFactory.cs`; `Test/Blog.Application.Tests/**` (including `IntegrationTests/`); `.github/workflows/ci.yml` |
| Implementation tracking | `docs/IMPLEMENTATION_PLAN.md` — P-01…P-27 status, evidence, commit history |
| CRUD operation catalogue (§7.9) | `src/BlogSite.Web/Controllers/**`; `src/BlogSite.Web/Areas/{Admin,Blogger,Reader}/Controllers/**`; `src/BlogSite.Application/Features/**/{Commands,Queries}/**`; `src/BlogSite.Infrastructure/Data/Repositories/**`; `src/BlogSite.Infrastructure/Data/ApplicationDbContext.cs` |

---

## 16. Implementation status (2026-12-10)

| Item | Status |
|---|---|
| Requirements lifecycle, RACI, DoR/DoD, change control | Documented in §2 and applied by the implementation plan |
| P-01…P-04 (contract decision, test fix, secret removal, setup docs) | Done |
| P-05 (rotate shared SQL `developer` password) | Done — rotated with `sysadmin` rights; new value stored only in user-secrets |
| P-06…P-27 (security, null-safety, data layer, tests, CI) | Done |
| Automated verification | `dotnet test BlogSite.slnx` → 55 passed / 0 failed in the single test project (42 unit + 13 integration); build → 0 errors / 212 warnings (recorded baseline) |
| CI | `.github/workflows/ci.yml` runs restore/build/test on push and PR |
| CRUD catalogue | §7.9 rewritten 2026-12-12 as the target process (CR-002); current deviations marked **Proposed**; RSK-11 resolved, RSK-09/10/12/13 open |
| AUTH-02 logout fix | 2026-12-12 (CR-003): `AccountController.Logout` redirects Home or to a safe local URL; HTTP integration test added; AUTH-02 restored to Implemented |
| Profile page (AUTH-07) | 2026-12-12 (CR-004): `/Account/Manage` view + edit with AF, validation and email uniqueness; navigation links fixed in CR-005; three integration tests added |
| Remaining product work | POST-07 image upload validation, AUTH-04 email confirmation, NFR targets, RSK-08/09/10/12/13, and open questions §14 |

All phases were executed as small, individually committed changes; the authoritative per-phase evidence and commit trail are in `docs/IMPLEMENTATION_PLAN.md`.

---

## Appendix A — Glossary

| Term | Meaning |
|---|---|
| **Area** | MVC module (`Admin`, `Blogger`, `Reader`) with its own controllers/views and route prefix. |
| **Command / Query** | CQRS message handled by a single handler via Cortex.Mediator; commands mutate, queries read. |
| **Soft delete** | Setting `Status` to an inactive value instead of physically removing a row. |
| **DataTables payload** | JSON `{ recordsTotal, recordsFiltered, data }` consumed by jQuery DataTables. |
| **Sequential GUID** | Time-ordered GUID from `IdentityGenerator`, used for all aggregate IDs. |
| **HasMore** | Flag computed by fetching `pageSize + 1` rows to drive "load more" buttons. |
| **PRD gate** | Approval point in the lifecycle (Section 2.1) that must be passed before proceeding. |

## Appendix B — Reference documents

- `BlogSite.slnx` — solution/project inventory.
- `src/BlogSite.Web/Program.cs` — startup, DI, mediator, Serilog, routing.
- `src/BlogSite.Infrastructure/Data/ApplicationDbContext.cs` — schema and seeding.
- `Test/Blog.Application.Tests/` — handler unit-test baseline.
- Requirement change requests and UAT scripts — to be created in Phase 0.
