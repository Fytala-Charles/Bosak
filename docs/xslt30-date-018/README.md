# XSLT date-018 fixture correction

The [original stylesheet](https://github.com/w3c/xslt30-test/blob/fddf1cf920087e791f13315d68dfbe874d97dc56/tests/type/date/date-018.xsl#L10-L16) compares two dates with the current time. On 29 December 2026 both dates had passed. The [two CI attempts](https://github.com/Fytala-Charles/Bosak/actions/runs/52486406171) for Bosak #513 and an isolated run on main `2d0fae83` returned true twice.

[W3C issue 91](https://github.com/w3c/xslt30-test/issues/91) tracks the expiry. The proposed [W3C change](https://github.com/w3c/xslt30-test/pull/92) uses 9999 for the future year and adds catalog provenance. It leaves the expected true/false assertion intact. This review pins [the exact PR commit](https://github.com/w3c/xslt30-test/commit/de5a32df90c7c3773eed7c62d833794ae59ca66c) independently of upstream acceptance. If that commit becomes unavailable, checkout fails. Review any successor pin separately.

## Scope of the pin

The required gate and optional telemetry job fetch the same immutable revision. [FIXTURE.json](FIXTURE.json) records the only two replacement file digests against the [original baseline](../xslt30-gate/BASELINE.json). The active gate also refreshes the date test-set digest in the run plan. It compares all 12,886 input paths and bytes before starting. The [original qualification](../xslt30-final-cases/ADOPTION.json), engine, clock, case selection, exclusion reasons, 1,200-second watchdog and 8 GiB limit remain unchanged. The change concerns test data only and adopts no new specification semantics.

## Local qualification

| Input | Passed | Failed | Excluded |
|---|---:|---:|---:|
| Original three date-related sets | 199 | 1 | 11 |
| Corrected three date-related sets | 200 | 0 | 11 |
| Corrected complete Legacy/Xslt30 catalog | 10,221 | 0 | 4,380 |

The full Windows run at `500e74ef57fd37088276d63a84df807b1202394d` took 863.407 seconds. All 14,601 outcomes in 234 sets match the original qualification, including date-018 and every exclusion with its reason. The input and runtime audits detected no changes. This covers the basic, non-schema-aware profile. The earlier preparation at `c8c74c27` retained an obsolete date set hash in its plan and is excluded from the qualification evidence.

Run `python docs/xslt30-date-018/verify.py` from the repository root to replay the [evidence](EVIDENCE.zip) and [receipt](RESULTS.json). Run `python -m unittest discover -s tools -p "test_xslt30*.py"` for the tooling controls. To reproduce the complete run, use the [gate workflow](../../.github/workflows/xslt30-gate.yml) on a clean Windows checkout with SDK 10.0.301.

Historical replay uses the original policy through `baseline()`. Run the original source-bound proposal verifier at its original revision because it also checks the historical workflow and tool bytes. The [hosted adoption verifier](../xslt30-gate-adoption/verify.py) can still run here.
