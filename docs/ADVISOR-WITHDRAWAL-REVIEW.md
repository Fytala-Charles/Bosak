# Original-node delivery during advisor withdrawal

17 December 2026 | Owner-approved contract clarification

## Basis

Base Core 1.86.0 at [6a44484f](https://github.com/Fytala-Charles/Bosak/commit/6a44484fca7c04e5835dcb6bb30a3abd691fc587). Retain the [TA-17 basis](foundation-public-node-data/SPEC-BASIS.md) and [original-node policy](foundation-node-atomization-policy/POLICY.md#L30-L52). This clarifies provider authorization for the existing XPath original-node profile. No change to XPath or XDM semantics, adopted revisions, deviations, public signatures or execution logic.

## Decision

Allow one evaluation to return a complete immutable result or refuse when only container membership is withdrawn after its final required positive answer. Keep all existing delivery checks. A negative ownership answer prevents delivery. Fresh authorization is mandatory even on a cache hit within the same operation. Withdrawal cannot retract an earlier result.

The advisor can withdraw container recognition independently of assessment ownership. The host lease protects resources while the snapshot is admitted. It does not reserve the container. Callback code can observe a result before Run exits. Repeating the same Boolean question would move the last observation. A stricter guarantee would require a coordinated handoff with the provider and a rule for reentrant withdrawal. No such protocol is introduced here.

## Regression coverage

[AdvisorWithdrawalTests](../tests/Bosak.XPath.Runtime.Tests/AdvisorWithdrawalTests.cs) uses a custom public
advisor. Both XPath spellings run against elements and attributes on first and warmed access.
The 156 cases cover a scalar and the ordered list `[7, "member", 7]`.

| Interruption | Current evaluation | Retry in the same and a later operation |
|---|---|---|
| None | Complete | Complete |
| Membership absent or a negative answer before delivery | Refuse | Refuse while absent |
| Only membership withdrawn after the last positive answer | Complete or refuse | Refuse while absent |
| Withdrawal between evaluations | Already complete | Refuse while absent |
| Late cancellation or origin loss | Cancel or refuse respectively | Skipped |
| Withdrawal during enumeration or after a private slot is filled | Refuse without a prefix | Refuse while absent |

The fixture calibrates successful callback counts on another snapshot. The three delivery interruptions
depend on the current validation schedule. Recheck that mapping if the reader changes. Callback counts
are diagnostic, not contractual. These schedules do not establish coverage of arbitrary concurrent races.

Run the matrix from the repository root with
`dotnet test tests/Bosak.XPath.Runtime.Tests -c Release --filter FullyQualifiedName~AdvisorWithdrawalTests`.
