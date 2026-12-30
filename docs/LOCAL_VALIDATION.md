# Local validation for Bosak

From the repository root, use PowerShell 7. Commands stop on failure and print step timings.

| Command | Scope |
|---|---|
| `pwsh ./tools/validate-local.ps1` | Quick checks documentation and runs `Bosak.XPath.Core.Tests` by default. |
| `pwsh ./tools/validate-local.ps1 Full` | Restore, Release build, solution tests and project checks. |
| `pwsh ./tools/validate-local.ps1 Release` | Local package or release verification. |

For a different Quick target, pass `-TestProject tests/Bosak.XPath.Core.Tests/Bosak.XPath.Core.Tests.csproj` with the desired path. A `-Filter` without a project searches the solution. Quick requires at least one executed test in the TRX results.

Quick checks the canonical documents and verifies the conformance summary when the generator is present. Full also runs the language server tests, verifies the QT3 baseline of 31,397 passed, zero failed and 424 skipped, and runs gated qt4tests. Keep the two test corpora available. Follow AGENTS.md for any blocked XSLT assembly. Release adds local NuGet packaging. The independent XSLT sweep and publication checks remain separate.

Restore may contact configured package feeds. Local verification does not push, dispatch workflows or publish packages. Required independent checks still apply. Follow [project instructions](../AGENTS.md).
