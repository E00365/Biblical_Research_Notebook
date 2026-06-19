$ErrorActionPreference = "Stop"

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$payloadRoot = Join-Path $repositoryRoot "_architecture_v0_3_payload"

if (-not (Test-Path $payloadRoot)) {
    throw "Payload directory not found: $payloadRoot"
}

Write-Host "Applying SASD Biblical Research Notebook architecture v0.3 clean rebuild..."
Write-Host "Repository: $repositoryRoot"

$pathsToReplace = @(
    "src",
    "tests",
    "Sasd.BiblicalResearchNotebook.sln",
    "Directory.Build.props"
)

foreach ($relativePath in $pathsToReplace) {
    $target = Join-Path $repositoryRoot $relativePath
    if (Test-Path $target) {
        Write-Host "Removing old $relativePath"
        Remove-Item $target -Recurse -Force
    }
}

Copy-Item (Join-Path $payloadRoot "src") (Join-Path $repositoryRoot "src") -Recurse
Copy-Item (Join-Path $payloadRoot "tests") (Join-Path $repositoryRoot "tests") -Recurse
Copy-Item (Join-Path $payloadRoot "Sasd.BiblicalResearchNotebook.sln") (Join-Path $repositoryRoot "Sasd.BiblicalResearchNotebook.sln")
Copy-Item (Join-Path $payloadRoot "Directory.Build.props") (Join-Path $repositoryRoot "Directory.Build.props")

$scriptPayload = Join-Path $payloadRoot "scripts"
if (Test-Path $scriptPayload) {
    Copy-Item (Join-Path $scriptPayload "build.ps1") (Join-Path $PSScriptRoot "build.ps1") -Force
    Copy-Item (Join-Path $scriptPayload "test.ps1") (Join-Path $PSScriptRoot "test.ps1") -Force
    Copy-Item (Join-Path $scriptPayload "run-app.ps1") (Join-Path $PSScriptRoot "run-app.ps1") -Force
    Copy-Item (Join-Path $scriptPayload "check-architecture-v0.3-clean.ps1") (Join-Path $PSScriptRoot "check-architecture-v0.3-clean.ps1") -Force
}

Write-Host "Clean architecture v0.3 code applied."
Write-Host "Now run:"
Write-Host "  .\scripts\check-architecture-v0.3-clean.ps1"
Write-Host "  dotnet restore .\Sasd.BiblicalResearchNotebook.sln"
Write-Host "  dotnet build .\Sasd.BiblicalResearchNotebook.sln --configuration Debug --no-restore"
Write-Host "  dotnet test .\Sasd.BiblicalResearchNotebook.sln --configuration Debug"
Write-Host "  .\scripts\run-app.ps1"
