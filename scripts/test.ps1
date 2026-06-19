$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

dotnet test .\Sasd.BiblicalResearchNotebook.sln --configuration Debug
