#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PLUGIN_PROJ="$ROOT/src/RecompLauncherLibrary.Plugin/RecompLauncherLibrary.Plugin.csproj"
OUT_DIR="$ROOT/src/RecompLauncherLibrary.Plugin/bin/Release"
STAGE="$ROOT/artifacts/pext-stage"
PEXT="$ROOT/artifacts/RecompLauncherLibrary.pext"

export PATH="${PATH}:${HOME}/.dotnet"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"

dotnet build "$PLUGIN_PROJ" -c Release

rm -rf "$STAGE"
mkdir -p "$STAGE" "$ROOT/artifacts"

# Ship the plugin, core, manifest, icon, and the System.Text.Json dependency set.
# Playnite.SDK and .NET Framework / NETStandard facade assemblies stay out of the package.
INCLUDE=(
  extension.yaml
  icon.png
  RecompLauncherLibrary.dll
  RecompLauncherLibrary.Core.dll
  System.Text.Json.dll
  System.Text.Encodings.Web.dll
  System.Memory.dll
  System.Buffers.dll
  System.Runtime.CompilerServices.Unsafe.dll
  System.Threading.Tasks.Extensions.dll
  Microsoft.Bcl.AsyncInterfaces.dll
  System.Numerics.Vectors.dll
  System.ValueTuple.dll
)

for name in "${INCLUDE[@]}"; do
  if [[ ! -f "$OUT_DIR/$name" ]]; then
    echo "Missing required package file: $name" >&2
    exit 1
  fi
  cp "$OUT_DIR/$name" "$STAGE/$name"
done

rm -f "$PEXT"
(
  cd "$STAGE"
  zip -X -r "$PEXT" .
)

echo "Created $PEXT"
unzip -l "$PEXT"
