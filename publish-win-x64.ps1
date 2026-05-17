param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$FrameworkDependent
)

$ErrorActionPreference = "Stop"

$project = Join-Path $PSScriptRoot "WindowsSettingsClone.csproj"
$localDotnet = Join-Path $PSScriptRoot ".dotnet\dotnet.exe"
$dotnet = if (Test-Path $localDotnet) { $localDotnet } else { "dotnet" }
$output = Join-Path $PSScriptRoot "publish\$Runtime"
$selfContained = if ($FrameworkDependent) { "false" } else { "true" }

& $dotnet publish $project `
    --configuration $Configuration `
    --runtime $Runtime `
    --self-contained $selfContained `
    --output $output `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true
