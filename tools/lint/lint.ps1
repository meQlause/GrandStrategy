$ErrorActionPreference = "Stop"
$Root = (Resolve-Path (Join-Path $PSScriptRoot "../..")).Path
$failed = $false
Push-Location $Root

function Invoke-Step($title, [scriptblock]$step) {
    Write-Host "== $title"
    & $step
    if ($LASTEXITCODE -ne 0) { $script:failed = $true }
}

Invoke-Step "format (CSharpier)" { dotnet tool restore | Out-Null; dotnet csharpier check . }
Invoke-Step "checker self-test" { python "$PSScriptRoot/test_check_rules.py" }
Invoke-Step "limits, names, comments, dead code, module references" { python "$PSScriptRoot/check_rules.py" $Root }
Invoke-Step "build (analyzers, warnings as errors)" { dotnet build GrandStrategy.sln -warnaserror --nologo -v q }
Invoke-Step "tests" { dotnet test GrandStrategy.sln --no-build --nologo -v q }

Pop-Location
if ($failed) { Write-Host "LINT FAILED"; exit 1 }
Write-Host "LINT OK"
