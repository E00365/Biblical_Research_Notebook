$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$forbiddenPaths = @(
    "src\Sasd.BiblicalResearchNotebook.Domain\Entities",
    "src\Sasd.BiblicalResearchNotebook.Domain\ValueObjects",
    "src\Sasd.BiblicalResearchNotebook.Application\Services\SeedDataFactory.cs",
    "src\Sasd.BiblicalResearchNotebook.Application\Services\SeedWorkspaceFactory.cs",
    "src\Sasd.BiblicalResearchNotebook.Domain\Entities\Workspace.cs"
)

$failed = $false
foreach ($relativePath in $forbiddenPaths) {
    if (Test-Path (Join-Path $root $relativePath)) {
        Write-Host "Forbidden stale prototype path still exists: $relativePath" -ForegroundColor Red
        $failed = $true
    }
}

$forbiddenTerms = @(
    "Domain.Entities.ScriptureReference",
    "Domain.ValueObjects.ScriptureReference",
    "ScriptureReferenceRole",
    "PrincipleScriptureLink",
    "AddScriptureReference"
)

$files = Get-ChildItem -Path (Join-Path $root "src") -Filter "*.cs" -Recurse
foreach ($term in $forbiddenTerms) {
    $matches = $files | Select-String -Pattern $term -SimpleMatch
    if ($matches) {
        Write-Host "Forbidden stale term found: $term" -ForegroundColor Red
        $matches | ForEach-Object { Write-Host "  $($_.Path):$($_.LineNumber)" }
        $failed = $true
    }
}

if ($failed) {
    throw "Architecture v0.3 cleanup check failed. Old prototype files or terms are still present."
}

Write-Host "Architecture v0.3 cleanup check passed." -ForegroundColor Green
