<#
.SYNOPSIS
Builds and tests the first SASD Biblical Research Notebook code baseline.

.DESCRIPTION
Run this script from the repository root on Windows with the .NET 9 SDK installed.
The WPF project targets net9.0-windows and therefore requires Windows for the full solution build.
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Write-Host 'Restoring packages...' -ForegroundColor Cyan
dotnet restore .\Sasd.BiblicalResearchNotebook.sln

Write-Host 'Building solution...' -ForegroundColor Cyan
dotnet build .\Sasd.BiblicalResearchNotebook.sln --configuration Debug --no-restore

Write-Host 'Running tests...' -ForegroundColor Cyan
dotnet test .\Sasd.BiblicalResearchNotebook.sln --configuration Debug --no-build

Write-Host 'Done.' -ForegroundColor Green
