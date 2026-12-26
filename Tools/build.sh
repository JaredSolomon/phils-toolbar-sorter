#!/usr/bin/env bash
# Builds the mod on Linux with Mono's csc, against the DLLs of a KSP install.
#   Tools/build.sh             build into GameData/PhilsToolbarSorter/Plugins
#   KSP_DIR=/path/to/KSP Tools/build.sh
set -euo pipefail
repo="$(cd "$(dirname "$0")/.." && pwd)"
ksp="${KSP_DIR:-$HOME/.local/share/Steam/steamapps/common/Kerbal Space Program}"
managed="$ksp/KSP_x64_Data/Managed"
[ -d "$managed" ] || managed="$ksp/KSP_Data/Managed"
[ -d "$managed" ] || { echo "No KSP at $ksp. Set KSP_DIR." >&2; exit 1; }

refs=()
for dll in mscorlib System System.Core Assembly-CSharp Assembly-CSharp-firstpass UnityEngine UnityEngine.CoreModule \
    UnityEngine.ImageConversionModule UnityEngine.IMGUIModule UnityEngine.InputLegacyModule UnityEngine.AnimationModule UnityEngine.ScreenCaptureModule UnityEngine.PhysicsModule \
    UnityEngine.UI UnityEngine.UIModule UnityEngine.TextRenderingModule; do
    refs+=("-r:$managed/$dll.dll")
done
refs+=("-r:$ksp/GameData/000_Harmony/0Harmony.dll")
out="$repo/GameData/PhilsToolbarSorter/Plugins"
mkdir -p "$out"
csc -nologo -target:library -langversion:latest -optimize+ -deterministic -warn:4 -nostdlib -noconfig \
    "-out:$out/PhilsToolbarSorter.dll" "${refs[@]}" "$repo"/src/*.cs
echo "Built $out/PhilsToolbarSorter.dll"
