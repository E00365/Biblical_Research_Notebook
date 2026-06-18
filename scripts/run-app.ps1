<#
.SYNOPSIS
Starts the WPF application.
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

dotnet run --project .\src\Sasd.BiblicalResearchNotebook.App\Sasd.BiblicalResearchNotebook.App.csproj
