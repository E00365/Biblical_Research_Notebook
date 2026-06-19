$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$exe = Join-Path $root "src\Sasd.BiblicalResearchNotebook.App\bin\Debug\net9.0-windows\Sasd.BiblicalResearchNotebook.App.exe"
if (-not (Test-Path $exe)) {
    dotnet build .\Sasd.BiblicalResearchNotebook.sln --configuration Debug
}

& $exe
