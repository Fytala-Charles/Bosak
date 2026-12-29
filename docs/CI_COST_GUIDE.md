# Fytala CI cost guide

Run fast checks locally while editing. Before publishing, identify which events will start jobs and which results protect the target branch. A documentation change can still trigger a full Windows build.

## Work locally between review milestones

- **While editing**, run focused tests for each change and fix failures locally. Keep a short record of the checks, outcomes and remaining gaps. A local checkpoint does not require a push.
- **At a review milestone**, group related code, tests and documentation. Inspect the combined diff against the target branch and run the applicable suite below. Keep unrelated work separate. During rapid iteration, review progress about every 30 minutes if useful. This is an optional reminder, never an automatic push or a minimum wait. Handle urgent fixes, required integration checks and releases when due.
- **When authorized to publish**, send the reviewed changes in one push where practical. Respect explicit delivery requests and repository Git rules. If authorization is missing, leave the changes local and report what is ready. Do not suppress required checks or add skip directives to save minutes.
- **After publishing**, record the revision, event, checks and runner time. Compare similar jobs and separate jobs refused before startup from jobs that used a runner. If billing blocks a run, report the missing verification and continue local work. Leave spending limits unchanged unless the billing owner requests a change.

## Choose the checks

| Change | Local verification | Hosted work to retain |
|---|---|---|
| Prose or diagram only | Links, anchors, rendering and documentation contract | Documentation checks and every required status |
| Executable examples, generated files, build scripts or workflow changes | Test the affected generation, build and failure paths | Relevant integration checks and every required status |
| Runtime or dependency change | Focused tests followed by the project suite | Required platform, compatibility and conformance jobs |
| Release or publication | Validate version, inputs and package contents | Approved release checks, provenance and publication controls |

If a change mixes categories or its impact is uncertain, run the broader checks. A successful local test does not replace required hosted verification.

## Before pushing

1. Inspect the diff, workflow triggers, branch filters and required checks. Include matrix jobs, reusable workflows and scheduled work. Record unknown protections and confirm them before changing triggers.
2. Run the relevant local checks. Fix failures before publishing. Group related edits into one reviewed push when the project's Git rules permit it.
3. Estimate the work created by the push, PR update and eventual merge. Count each runner job separately. For local-only work, stop before a push, dispatch or rerun.
4. On failure, read the annotations first. Retry only affected jobs after a transient fault clears. Resolve billing blocks and missing runners before retrying. Keep the original logs and explain the retry.

## Reduce repeated work

| Check | Preferred design |
|---|---|
| Same commit triggers both push and PR builds | Validate the PR and keep only necessary branch, integration, tag and release triggers. Preserve coverage for permitted direct pushes. |
| A new PR revision supersedes a running one | Scope cancellation to the same workflow and PR. Keep main, release, deployment and evidence jobs isolated. |
| Documentation invokes the full build | Keep the required workflow running. Classify changes inside it, run the appropriate checks and fail if classification or required validation fails. A workflow-level path filter can leave a required status pending. |
| Long-running or matrix jobs | Measure each job. Set a timeout above normal successful runs with a margin. Keep existing stricter watchdogs and platform-specific checks. |
| Repeated restores and large artifacts | Key dependency caches by platform, SDK and lock files. Measure whether caching saves time. Consider 3–7 days for disposable diagnostics. Preserve required test evidence, release artifacts and provenance. |

Use standard Linux runners for portable workloads after proving parity. Keep Windows for Windows-specific rendering, native behavior and qualification. Restrict self-hosted runners to isolated, trusted workloads. Never run untrusted PR code on a persistent privileged host.

## Measure the result

Compare equivalent periods before and after a pilot. Record repository, event, job, runner, executions, billed minutes, storage, net charge and time to receive required checks. Separate jobs that never started from jobs that used a runner. Confirm the same acceptance criteria, release behavior and failure handling. Revert the optimization if a required check disappears or a regression passes undetected.

The billing owner should review [Actions usage](https://docs.github.com/en/billing/concepts/product-billing/github-actions) and [runner rates](https://docs.github.com/en/billing/reference/actions-runner-pricing). Standard hosted compute for public repositories is free. Private hosted jobs draw on included usage before overage. Self-hosted machines still have operating costs. Run counts alone cannot establish charges.

Use [budgets and alerts](https://docs.github.com/en/billing/how-tos/set-up-budgets) to set an agreed spending limit. Alerts alone do not stop usage. Review overlapping budgets and the effect of a hard stop on required checks before enabling it.

## Maintenance

Prime maintains the shared wording. Templates distributes a project-owned copy to new projects. Keep both sources aligned. Record project-specific exceptions and evidence in the project's own guidance. Existing projects adopt changes explicitly.
