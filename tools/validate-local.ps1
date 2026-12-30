#Requires -Version 7
<#
.SYNOPSIS
    Validate Bosak locally. See docs/LOCAL_VALIDATION.md.
.EXAMPLE
    ./tools/validate-local.ps1 Quick -TestProject tests/Bosak.XPath.Core.Tests/Bosak.XPath.Core.Tests.csproj
.EXAMPLE
    ./tools/validate-local.ps1 Release
#>
[CmdletBinding()]
param(
    [Parameter(Position=0)]
    [ValidateSet('Quick','Full','Release')]
    [string]$Level = 'Quick',
    [ValidateNotNullOrEmpty()]
    [string]$TestProject,
    [ValidateNotNullOrEmpty()]
    [string]$Filter
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$root = Split-Path $PSScriptRoot -Parent
$pwsh = Join-Path $PSHOME $(if ($IsWindows) { 'pwsh.exe' } else { 'pwsh' })

function Invoke-ValidationStep([string]$Command, [string[]]$Arguments) {
    Write-Host "Running $Command $Arguments"
    $clock = [Diagnostics.Stopwatch]::StartNew()
    try { & $Command @Arguments }
    finally { Write-Host ('Elapsed {0:N1}s' -f $clock.Elapsed.TotalSeconds) }
    if ($LASTEXITCODE -ne 0) { throw "Validation failed ($LASTEXITCODE) running $Command $Arguments" }
}

function New-ValidationDirectory([string]$Purpose) {
    $name = "fytala-$Purpose-" + [guid]::NewGuid().ToString('N')
    return [IO.Directory]::CreateDirectory((Join-Path ([IO.Path]::GetTempPath()) $name)).FullName
}

function Test-LocalPackage([IO.FileInfo]$Package) {
    $zip = [IO.Compression.ZipFile]::OpenRead($Package.FullName)
    try {
        $spec = @($zip.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        if ($spec.Count -ne 1) { throw "Expected one root nuspec in $Package" }
        $stream = $spec[0].Open()
        try {
            $xml = [xml]::new()
            $xml.XmlResolver = $null
            $xml.Load($stream)
        } finally { $stream.Dispose() }
        $metadata = $xml.package.metadata
        if ([string]::IsNullOrWhiteSpace($metadata.id) -or [string]::IsNullOrWhiteSpace($metadata.version)) {
            throw "Missing package identity in $Package"
        }
        foreach ($entry in $zip.Entries) {
            $stream = $entry.Open()
            try { $stream.CopyTo([IO.Stream]::Null) } finally { $stream.Dispose() }
        }
        Write-Host "Verified $($metadata.id) $($metadata.version)"
    } finally { $zip.Dispose() }
}

Push-Location -LiteralPath $root
try {
    if ($Level -ne 'Quick' -and ($PSBoundParameters.ContainsKey('TestProject') -or $PSBoundParameters.ContainsKey('Filter'))) {
        throw 'TestProject and Filter are available only in Quick mode.'
    }
    $Solution = Join-Path $root 'Bosak.sln'
    if ($Level -eq 'Quick' -and !$TestProject -and !$Filter) { $TestProject = 'tests/Bosak.XPath.Core.Tests/Bosak.XPath.Core.Tests.csproj' }
    if ($TestProject) {
        if ($TestProject -notmatch '\.(cs|fs|vb)proj$' -or !(Test-Path -LiteralPath $TestProject -PathType Leaf)) {
            throw "Expected a test project at $TestProject"
        }
        $TestProject = (Get-Item -LiteralPath $TestProject).FullName
    }
    foreach ($file in 'README.md','docs/ARCHITECTURE.md','docs/INTEGRATION.md','docs/FEATURE_REQUESTS.md','docs/LOCAL_VALIDATION.md') {
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Required document missing: $file" }
    }
    if (Test-Path -LiteralPath 'docs/conformance/generate-summary.py') {
        Invoke-ValidationStep python @('-B','docs/conformance/generate-summary.py','--check')
    }
    if ($Level -eq 'Quick') {
        $target = if ($TestProject) { $TestProject } else { $Solution }
        $testArgs = @('test',$target)
        if ($Filter) { $testArgs += @('--filter',$Filter) }
        if ($Filter -or $TestProject) {
            $results = New-ValidationDirectory 'tests'
            Write-Host "Focused test results in $results"
            $testArgs += @('--logger','trx','--results-directory',$results)
        }
        Invoke-ValidationStep dotnet $testArgs
        if ($Filter -or $TestProject) {
            $executed = 0
            foreach ($file in Get-ChildItem -LiteralPath $results -Filter '*.trx' -File -Recurse) {
                $trx = [xml](Get-Content -LiteralPath $file.FullName -Raw)
                $executed += [int]$trx.TestRun.ResultSummary.Counters.executed
            }
            if (!$executed) { throw "No focused tests ran. Check the selection and TRX results in $results" }
        }
    } else {
        Invoke-ValidationStep dotnet @('restore',$Solution)
        Invoke-ValidationStep dotnet @('build',$Solution,'-c','Release','--no-restore')
        Invoke-ValidationStep dotnet @('test',$Solution,'-c','Release','--no-build')
        Invoke-ValidationStep dotnet @('test','tests/Bosak.LanguageServer.Tests','-c','Release')
        $log = Join-Path (New-ValidationDirectory 'qt3') 'summary.log'
        Write-Host "QT3 log in $log"
        Invoke-ValidationStep dotnet @('run','--project','tests/Bosak.XPath.Conformance','-c','Release','--no-build','--','tests/qt3tests') |
            Tee-Object -FilePath $log
        $summary = Get-Content -LiteralPath $log -Raw
        foreach ($expected in 'Passed: +31397','Failed: +0','Skipped: +424') {
            if (!$summary -or $summary -notmatch "(?m)^$expected\s*$") { throw "QT3 baseline mismatch in $log" }
        }
        $oldGate = $env:BOSAK_QT4_GATE_ONLY
        try {
            $env:BOSAK_QT4_GATE_ONLY = '1'
            Invoke-ValidationStep dotnet @('run','--project','tests/Bosak.XPath.Conformance40','-c','Release','--no-build','--','tests/qt4tests')
        } finally { $env:BOSAK_QT4_GATE_ONLY = $oldGate }
        if ($Level -eq 'Release') {
            $packages = New-ValidationDirectory 'pack'
            Write-Host "Local packages in $packages"
            Invoke-ValidationStep dotnet @('pack',$Solution,'-c','Release','--no-build','--output',$packages)
            $archives = @(Get-ChildItem -LiteralPath $packages -Filter '*.nupkg' -File |
                Where-Object { $_.Name -notlike '*.symbols.nupkg' })
            if (!$archives.Count) { throw 'Release requires at least one packable project.' }
            foreach ($archive in $archives) { Test-LocalPackage $archive }
        }
    }
    Write-Host "$Level validation passed."
} finally { Pop-Location }
