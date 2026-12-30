## Maintaining the visual architecture

Update [the current design](docs/ARCHITECTURE.md) and its linked subsystem pages when responsibilities, data flow, dependencies or lifetime rules change. Edit the existing explanation. Put dated deliveries, test counts and publication receipts in [the development record](docs/DEVELOPMENT_HISTORY.md) or a linked dossier. Preserve the architecture archive. Keep proposals in the request registry or decision records.

Follow the [diagram guidance](docs/ARCHITECTURE_GUIDE.md). Run `python tools/check-architecture.py` and inspect rendered diagrams after edits.

## Core 1.86.0 published - 25 November 2026

All ten packages are now published and verified from the approved preparation artifacts without rebuilding. Repository signatures and exact payloads pass, as do fresh NuGet.org-only consumers: 53 smoke checks, 73 guarded calendar checks and two packaged examples. See the [publication record](docs/release-1.86.0-publication/README.md). This supersedes earlier unpublished calendar candidate notices. Native Schema admission/pin migration and C45 acceptance remain separate; the extension still bundles 1.81.17. Historical qualification packets remain unchanged.

# Agent Instructions — Bosak XPath

## File Headers

**Every `.cs` source file** (excluding generated files in `obj/`) must begin with the following header template:

```csharp
// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : <dd MMMM yyyy>
// PURPOSE              : <One-line description of the file's responsibility>
// SPECIAL NOTES        : <Layer-specific note or "Part of the Bosak XPath 3.1 implementation.">
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | <dd-MM-yyyy>   | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================
```

### Rules

1. **PURPOSE** — Derive from the XML `<summary>` of the primary type when possible. Keep it under 100 characters.
2. **SPECIAL NOTES** — Use layer-specific guidance:
   - `src/Bosak.XPath.Core/Xdm/*` → "Foundation types for the XQuery Data Model; used by all higher layers."
   - `src/Bosak.XPath.Runtime/Vm/*` → "Part of the register-based virtual machine execution engine."
   - `src/Bosak.XPath.Parser/*` → "Part of the hand-written recursive-descent parser pipeline."
   - `src/Bosak.XPath.Compiler/*` → "Part of the AST-to-IR compilation pipeline."
   - `src/Bosak.XPath.Standard/*` → "Part of the standard XPath / XQuery function library."
   - `src/Bosak.XPath.Api/*` → "Public surface API for compiling and evaluating XPath 3.1 expressions."
   - `tests/*` → "Unit tests verifying correctness of the underlying implementation."
3. **Change History** — When modifying an existing file, append a new row to the change history table with the current date, a bumped version number, and a brief note.
4. **License reference** — The `SPDX-License-Identifier: Apache-2.0` line and the COPYRIGHT notice must never be removed; downstream redistributors are required to retain them (Apache-2.0 §4.4).
5. **Generated files** — Skip `obj/`, `bin/`, and any file containing "Generated" or "Auto-generated" in the first 200 characters.

## Build & Test

```bash
dotnet build Bosak.sln
dotnet test Bosak.sln
```

Target framework: `net10.0`. All tests must pass before considering a task complete.

> **Note — Application Control workaround on the development machine**
> Windows Application Control blocks the rebuilt `Bosak.Xslt.Tests` assembly in its
> normal `bin\Release\net10.0` directory. If `dotnet test` fails with
> `0x800711C7` for that project, use the provided script instead:
> ```powershell
> powershell -ExecutionPolicy Bypass -File .\run-xslt-tests.ps1 -Configuration Release
> ```
> The script copies the build output to `%TEMP%` and runs `dotnet vstest` from there,
> which bypasses the policy. Other test projects run normally with `dotnet test`.

### Automation crash discipline

Use `tools/run-retained-foundation-caller.py` for retained foundation binary callers. For an isolated qualified candidate, supply its exact seven-assembly hash manifest with `--candidate-evidence`; the default remains the production admission receipt. It checks arguments and qualified binary/configuration hashes before launch, captures output with a watchdog, and scopes Windows error-mode flags to the runner/child process. Do not intentionally launch unhandled .NET negative cases; exercise refusal with a mocked launcher or catch failures inside the diagnostic. Do not change machine-wide Windows Error Reporting settings.

## Conformance Harnesses

The [date-018 fixture pin](docs/xslt30-date-018/README.md) applies to new gate and telemetry runs. Use the exact revision in `docs/xslt30-date-018/FIXTURE.json` with LF checkout. Preserve the original baseline for historical replay.

The adopted required [pinned standalone XSLT 3.0 CI gate](docs/xslt30-gate-adoption/README.md) runs `python tools/xslt30_gate.py --corpus <clean-pinned-LF-checkout> --output <fresh-external-packet>`. It requires exactly **10,221/0/4,380**, all original case/exclusion identities and unchanged fixture/runtime bytes. Windows bounds remain1,200 seconds /8 GiB; never reuse an existing receipt directory or silently change the baseline. This adds no engine semantics or full-conformance claim. The main ruleset requires `Standalone XSLT 3.0 (pinned basic profile)` from GitHub Actions; preserve all existing rules and exclusion explanations.

Two manual gate runners (not unit-test projects; run them before merging engine-touching slices):

- **QT3 (frozen 3.1 gate):** `dotnet run --project tests/Bosak.XPath.Conformance -c Release` — must stay exactly **31,397/0/424** (any engine-touching slice). The owner-approved [K01 two-case update](docs/conformance/k01-schema-list/BASELINE-ADOPTION.md) and K02 guarded-runner adoption supersede 31,142/0/679 and 31,144/0/677; original receipts remain historical evidence. The owner-approved K04 quote-routing update supersedes 31,145/0/676. The owner-approved K04 unsupported-sequence update supersedes 31,161/0/660. The owner-approved K04 CB-calendar update supersedes 31,162/0/659. The owner-approved K04 context-routing update supersedes 31,165/0/656; its 43 original admissions retain all remaining skip names and reasons. The owner-approved K04 copy-namespaces update supersedes 31,208/0/613; its 49 original admissions retain all 564 remaining skip names and reasons. The owner-approved K04 construction update supersedes 31,257/0/564; its 83 eligible original admissions retain all 481 remaining skip names and reasons, including four independent exact-XQ10 exclusions. The owner-approved K04 pragma update supersedes 31,340/0/481; its 55 eligible pragma admissions retain all 426 remaining skip names and reasons, including two independent exact-XQ10 pragma exclusions. The owner-approved K04 canonical xib update supersedes 31,395/0/426; only format-date-en151 and format-dateTime-en151 leave QT3 skips, retaining all 424 remaining names and reasons.
- **qt4tests (4.0 gate, REQ-123 S2):** `dotnet run --project tests/Bosak.XPath.Conformance40 -c Release -- tests/qt4tests` — exit code 2 only when a **GatedSets** member fails (exploratory failures are reported, not gated); `BOSAK_QT4_GATE_ONLY=1` runs just the gated sets for a fast verification pass; `BOSAK_QT4_TEST_TIMEOUT_SECS` tunes the per-test watchdog (default 120s — qt4tests contains pathological runaway evaluations). A 4.0 slice promotes its test-sets into `GatedSets` only when they are 100% green.

## Architecture Overview

This is a layered XPath 3.1 implementation:

| Layer | Project | Responsibility |
|-------|---------|----------------|
| XDM Core | `Bosak.XPath.Core` | `XdmValue`, `IXdmNode`, `XdmSequence`, axis/node kinds |
| Parser | `Bosak.XPath.Parser` | `XPathLexer`, `XPathParser`, AST nodes |
| Compiler | `Bosak.XPath.Compiler` | `XPathOptimizer`, `IrLowerer`, opcodes |
| Runtime | `Bosak.XPath.Runtime` | `VmEngine`, `EvaluationContext`, function dispatch |
| Standard | `Bosak.XPath.Standard` | `FunctionLibrary` — `fn:*`, `math:*`, `map:*`, `array:*`, JSON functions |
| API | `Bosak.XPath.Api` | `XPath31Expression` — public compile/evaluate surface |
| XSLT | `Bosak.Xslt` | `XsltCompiler`, `TransformEngine`, `fn:transform()` |
| XQuery | `Bosak.XQuery` | XQuery 3.1 processor — `XQueryCompiler`, `XQueryParser` (prolog), `XQueryStaticContext`, FLWOR, constructors, modules |
| Providers | `Bosak.XPath.Providers` | `IXdmNode` adapters (`XDocumentNode`), burst-mode streaming input (`XmlStreamingProvider`) |

The execution pipeline is:
```
Source XPath → Lexer → Parser → AST → Optimizer → IR Lowerer → VmEngine.Execute → XdmValue
```

## Collation Support

The implementation supports three collation URIs:
- **Codepoint**: `http://www.w3.org/2005/xpath-functions/collation/codepoint` (default)
- **HTML ASCII Case-Insensitive**: `http://www.w3.org/2005/xpath-functions/collation/html-ascii-case-insensitive`
- **UCA**: `http://www.w3.org/2013/collation/UCA?lang=XX;strength=Y;alternate=blanked`

`EvaluationContext.DefaultCollation` is used by 2-argument forms of `fn:compare`, `fn:contains`, `fn:starts-with`, `fn:ends-with`, `fn:substring-before`, and `fn:substring-after`.

UCA `alternate=blanked` maps to `CompareOptions.IgnoreSymbols`. Due to .NET `IsPrefix`/`IsSuffix` bugs with this flag, `StringStartsWith` and `StringEndsWith` use custom `IndexOf` / `LastIndexOf` + match-length verification.

## Known Limitations

- **Extended date/time years**: `XPathDateTime` stores extended years, and the 1.1.3 catalog review verifies year-zero date/dateTime and year-10000 date construction. Operations that convert to .NET `DateTimeOffset` remain limited to years 1–9999 (`ToDateTimeOffset` raises FODT0001 outside that range); `unix-dateTime` uses this bounded representation. Do not infer support for every extended-year operation from construction examples.
- **Decimal precision**: Legacy XPath/XQuery/XSLT numeric parsing and arithmetic retain the fixed .NET `decimal` precision (28-29 significant digits), so larger exact expectations remain unsupported on those routes. The opt-in [bounded exact arithmetic profile](docs/foundation-bounded-numeric/GUIDE.md) supports only primitive integer/decimal literals/variables, unary signs, +, - and * under explicit digit/scale limits. Do not infer full numeric, schema, comparison, map-key or serialization coverage from that profile.
- **Remote HTTP tests**: `fn-unparsed-text-054a` fetches `https://timeanddate.com`, which answers .NET `HttpClient` with a Cloudflare JS challenge (`Cf-Mitigated: challenge`, HTTP 403) regardless of request headers; the test cannot pass from this environment (its any-of accepts only assert-true).

## Documentation Style (Fytala Docs Kit)

Public-facing Markdown follows the Fytala branding contract in `docs/DOCUMENTATION_STYLE_GUIDE.md` (kit version recorded in `.fytala-docs.json`; canonical assets under `assets/`, renderer settings in `.vscode/settings.json` and `.crossnote/`). Verify rendered output with `docs/DOCUMENTATION_RENDERER_TEST.md`.

**Rules:**
- Keep `README.md` focused on the product, quick start, ecosystem/license boundaries and documentation links. Do not prepend implementation checkpoints, test-count logs, repository IDs or local workspace details. Put current engineering detail in `docs/IMPLEMENTATION_STATUS.md`, dated summaries in `docs/DEVELOPMENT_HISTORY.md`, and original receipts in their request-specific dossiers. Keep `ROADMAP.md` focused on current direction and upcoming work.
- Canonical docs (`README.md`, `docs/ARCHITECTURE.md`, `docs/FEATURE_REQUESTS.md`, `docs/INTEGRATION.md`) use the branded banner header with meaningful `alt` text; internal handover notes may use a compact heading.
- Mermaid diagrams embed the Fytala `classDef` palette (`current` / `platform` / `external` / `planned`) and use anchors + `fytala-figure-caption` captions when referenceable.
- Do not hand-edit kit-managed assets (`assets/css`, `assets/logos`, `assets/images/brand-swatches`, `.crossnote`); sync them from the Prime docs-kit and keep SHA-256 hashes matching its manifest.

## XML Documentation

All projects generate documentation files (`<GenerateDocumentationFile>true</GenerateDocumentationFile>`). Public APIs must have triple-slash XML comments.

**Rules:**
- Every `public` and `protected` type and member must have a `///` comment.
- Use `<summary>` for the primary description.
- Use `<param>` for every parameter.
- Use `<returns>` for methods with non-void return types.
- Use `<exception>` when a method throws documented exceptions.

---

## Testing Requirements

### Test Organization

| Test Project | Purpose |
|--------------|---------|
| `Bosak.XPath.Core.Tests` | XDM foundation types, pure logic |
| `Bosak.XPath.*.Tests` | One test project per source project |

### Test Patterns

- All tests must pass before a task is considered complete.
- New functionality needs at least one happy-path and one edge-case test.

---

## Versioning

- Use [Semantic Versioning](https://semver.org/) (`Major.Minor.Patch`).
- Bump `Minor` for new features; bump `Patch` for bug fixes.
- Record version bumps in file header change-history tables.

---

## Documentation Sync Checklist (Mandatory)

After **every** successful implementation step, update the following canonical documents before concluding the step or session:

| File | Purpose | When to Update |
|------|---------|----------------|
| `README.md` | Human-facing project overview | Structural or CLI changes |
| `docs/ARCHITECTURE.md` | Layer details, performance strategy, extensibility | New layers, projects, or public APIs |
| `docs/FEATURE_REQUESTS.md` | Living registry of all REQ items | Any REQ status change |
| `docs/INTEGRATION.md` | Consumer integration guide | New public APIs, behavioral changes |
| `docs/AGENT_HANDOVER.md` | Session state and canonical agent context | Major architectural shifts |

**Rule:** If a file was modified during the step, its documentation counterpart must be updated in the same step. No exceptions.

### Pre-Handover Checklist

```markdown
- [ ] `README.md` — Build/test commands and quick-start are current.
- [ ] `docs/ARCHITECTURE.md` — Status reflects current reality.
- [ ] `docs/FEATURE_REQUESTS.md` — Registry table is accurate; "Last updated" date is today.
- [ ] `docs/INTEGRATION.md` — Feature status matrix is accurate.
- [ ] `docs/AGENT_HANDOVER.md` — Date and commit hash match latest; "What Was Built" is complete.
- [ ] `AGENTS.md` — Coding conventions still match reality.
```

---

## Coding Style

- Use `file`-scoped namespaces when possible.
- Prefer `readonly struct` for small value types.
- Use `ArrayPool<T>` or struct enumerators for hot paths; avoid `IEnumerable<T>` boxing on critical loops.
- Keep the public API surface in `Bosak.XPath.Api` thin; delegate to the runtime layer.

## Specification Adoption Evidence (Mandatory)

Before a new implementation or semantic change, record the exact immutable specification source revision, affected sections, and intentional deviations. Keep historical adoption evidence separate from later review pins, test-fixture revisions, publication dates, and feature-origin PRs.

The owner-approved [legacy adoption policy](docs/xpath40-catalog/LEGACY-ADOPTION-POLICY-PROPOSAL.md) applies only to its original 28 records: 26 provenance exceptions and two non-adoptions. Preserve their original null adoption fields and receipts. This exception does not extend to future work, semantic acceptance, or engine defects.

## Upstream Test Contribution Base (Mandatory)

Prepare every upstream test correction or addition against the current upstream default branch. Fetch upstream before creating the contribution branch and again immediately before submission. Base the contribution on the refreshed default branch (rebase if it has advanced), record the exact base revision, and re-check the final diff against current upstream. Do not submit patches based only on an older contribution branch. This avoids the application/merge conflicts Michael Kay reported in qt4cg/xslt40-test issue #28. Preserve original submission and execution receipts; record corrections separately.

## Schema Repository and Licensing Boundary (29 October 2026)

The active Apache-2.0 schema engine is https://github.com/Fytala-Charles/Bosak.Schema at `D:/Development/Bosak.Schema.Public`. The original private repository/history is now Bosak.Licensing at `D:/Development/Bosak.Licensing`. The original locked `D:/Development/Bosak.Schema` directory remains a private licensing checkout, not the active public schema source. Never copy its credential, billing, deployment material or private history into the public repository. Licensing no longer requires a proprietary schema plug-in seam, but dependency direction, provenance/PSVI, compatibility and lifetime correctness still apply. C45/public core API acceptance remains pending. Bosak.Folio remains proprietary.

The native assessment candidate is a separate persistent public-repository worktree at `D:/Development/Bosak/.worktrees/Bosak.Schema.Assessment`, branch `feature/bounded-document-assessment`; `.worktrees/` is ignored by this core repository. Its original public checkout/pins remain unchanged. Read that worktree's AGENTS.md and current assessment guide before edits; its rule forbids commit/push unless explicitly requested. Preserve earlier sealed integration evidence; current candidate state belongs in `docs/schema-assessment` and the handover.

The reviewed whole-document checkpoint and delivery identities are in `docs/schema-document-bridge/api-review`; original sealed bridge and assessment dossiers remain historical evidence. Trusted-host attachment carries supplied state and does not perform schema validation.


## Exact calendar foundation candidate (25 November 2026)

See docs/exact-calendar-batch/README.md and ADOPTION.json. New bounded value objects are opt-in component carriers only; do not infer XdmValue/Schema/PSVI admission. Source version 1.82.0 is unpublished. Preserve signed 1.81.17 and Schema pins. The twenty-contract batch has no registry/tag authorization.

## Exact calendar transport candidate (25 November 2026)

See docs/exact-calendar-transport for the twenty-contract batch. New XdmValue payloads retain exact components and existing authority protocols. Legacy getters and map-key semantics refuse these payloads; general calendar execution and Schema datatype admissions are not implied. Source1.83.0 is unpublished; preserve historical seals and signed/Schema pins. No registry/tag publication authorized.

## Exact calendar comparison candidate (25 November 2026)

See docs/exact-calendar-comparison. Twenty contracts add explicit comparison/partial-order/exact-only CLR key APIs. Existing XdmValue maps, default expression operators, identity/authority binding and native Schema admissions remain unchanged. Source1.84.0 unpublished; no registry/tag or signed-pin migration. Preserve historical seals.

## Calendar interoperability candidate (25 November 2026)

Read docs/calendar-interop before extending plain legacy/exact conversion. All authority carriers refuse that adapter; guarded query projection remains separate. Existing map/operator and signed-pin semantics are unchanged.

## Guarded calendar query candidate (25 November 2026)

See docs/guarded-calendar-query. CompileCalendarComparison is a closed assessor-bound profile; use selected-authority actual type proof and existing raw lifetime checks. The plain interop adapter still refuses authority carriers. Source1.86.0 unpublished; no native Schema admission, C45, default operator/map or signed-pin change.

## Release candidate package guidance (25 November 2026)

Keep docs/NUGET_README.md aligned with the source Core version; it is packed as README.md. The release verifier checks exact bytes, installation version and nuspec metadata. Preserve immutable source/preparation/manifest identity; preparation does not authorize publication or tags. Current coverage audit lives in docs/specification-coverage-current; original matrix remains historical.

## Fytala architecture guidance

Follow the [shared visual architecture guide](docs/DOCUMENTATION_STYLE_GUIDE.md#visual-architecture-across-fytala-projects). Show the implemented boundaries and trace a real operation through success and failure. Keep dated activity in `docs/DEVELOPMENT_HISTORY.md`. Update shared files through the kit manifest and keep project conventions separate.

### README content policy

Keep the README as the product entry point: value, practical uses, a verified quick start, ecosystem availability and links to deeper guidance. The required FYTALA statement may sit in a collapsible block immediately after the banner so it remains intact without crowding the introduction.

Put chronological implementation checkpoints, run/commit receipts and approval history in operation-specific documents, release records, DEVELOPMENT_HISTORY.md or AGENT_HANDOVER.md. Update the README when user-facing capabilities, setup or product availability change; link to evidence rather than appending session logs. Historical snapshots must identify their base revision/date and retain functional relative links. Distinguish implemented profiles from planned builder features, and link public readers to accessible product information rather than private repositories.

[Earlier renderer checks](https://github.com/Fytala-Charles/Bosak/blob/2d0fae83352a1d065ec01a63b2fac89df76d37f7/docs/DOCUMENTATION_RENDERER_TEST.md) and [prior project guidance](https://github.com/Fytala-Charles/Bosak/blob/2d0fae83352a1d065ec01a63b2fac89df76d37f7/docs/DOCUMENTATION_STYLE_GUIDE.md).

## Local testing and CI costs

Follow the [Fytala CI cost guide](docs/CI_COST_GUIDE.md). Run focused tests while editing. At a review milestone, inspect the combined diff and run the applicable suite. Group related changes in one authorized push where practical. A checkpoint or elapsed time does not authorize publication. For local-only work, do not push, dispatch workflows or retry hosted jobs. Inspect failed jobs before retrying and preserve required checks, release controls and evidence. Record any validation that could not run.
