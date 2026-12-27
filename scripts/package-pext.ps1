$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot
$PluginProj = Join-Path $Root "src/RecompLauncherLibrary.Plugin/RecompLauncherLibrary.Plugin.csproj"
$OutDir = Join-Path $Root "src/RecompLauncherLibrary.Plugin/bin/Release"
$Stage = Join-Path $Root "artifacts/pext-stage"
$Pext = Join-Path $Root "artifacts/RecompLauncherLibrary.pext"

dotnet build $PluginProj -c Release
if ($LASTEXITCODE -ne 0) { throw "Release build failed." }

if (Test-Path $Stage) { Remove-Item $Stage -Recurse -Force }
New-Item -ItemType Directory -Path $Stage | Out-Null
New-Item -ItemType Directory -Path (Join-Path $Root "artifacts") -Force | Out-Null

$Include = @(
    "extension.yaml",
    "icon.png",
    "RecompLauncherLibrary.dll",
    "RecompLauncherLibrary.Core.dll",
    "System.Text.Json.dll",
    "System.Text.Encodings.Web.dll",
    "System.Memory.dll",
    "System.Buffers.dll",
    "System.Runtime.CompilerServices.Unsafe.dll",
    "System.Threading.Tasks.Extensions.dll",
    "Microsoft.Bcl.AsyncInterfaces.dll",
    "System.Numerics.Vectors.dll",
    "System.ValueTuple.dll"
)

foreach ($name in $Include) {
    $source = Join-Path $OutDir $name
    if (-not (Test-Path $source)) {
        throw "Missing required package file: $name"
    }
    Copy-Item $source (Join-Path $Stage $name)
}

if (Test-Path $Pext) { Remove-Item $Pext -Force }
Compress-Archive -Path (Join-Path $Stage "*") -DestinationPath $Pext
Write-Host "Created $Pext"
