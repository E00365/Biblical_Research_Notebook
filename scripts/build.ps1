$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

dotnet restore .\Sasd.BiblicalResearchNotebook.sln
dotnet build .\Sasd.BiblicalResearchNotebook.sln --configuration Debug --no-restore
