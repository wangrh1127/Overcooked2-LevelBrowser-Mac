#!/bin/zsh
set -eu
if (( $# != 1 )); then
  print -u2 'Usage: zsh build-macos.zsh /path/to/Overcooked2-LevelBrowser/src'
  exit 2
fi
source_dir="${1:A}"
cd "${0:A:h}"
game="${OC2_GAME_DIR:-$HOME/Library/Application Support/Steam/steamapps/common/Overcooked! 2}"
managed="$game/Overcooked2.app/Contents/Resources/Data/Managed"
be="${OC2_BEPINEX:-$game/OC2-Mods/BepInEx}"
csc="${OC2_CSC:-}"
if [[ -z "$csc" ]]; then
  sdk=$(dotnet --list-sdks | tail -n 1)
  version="${sdk%% *}"
  folder="${sdk#*\[}"
  csc="${folder%\]}/$version/Roslyn/bincore/csc.dll"
fi
[[ -f "$csc" ]] || { print -u2 'Install .NET SDK or set OC2_CSC to the absolute path of csc.dll.'; exit 1; }
dlls=("$managed"/{mscorlib,System,System.Core,Assembly-CSharp,Assembly-CSharp-firstpass,UnityEngine}.dll "$managed"/UnityEngine.*.dll(N) "$be/core/"{BepInEx,0Harmony}.dll)
refs=()
for f in "$dlls[@]"; do
  [[ -f "$f" ]] || { print -u2 "Missing reference: $f"; exit 1; }
  refs+=("-reference:$f")
done
mkdir -p .build bin
work=$(mktemp -d .build/run.XXXXXXXX)
python3 apply.py "$source_dir" "$work/src"
dotnet "$csc" -nologo -target:library -noconfig -nostdlib -langversion:7.3 -optimize+ -deterministic+ \
  -out:"$work/LevelBrowser.dll" "${refs[@]}" AssemblyInfo.Mac.cs "$work"/src/**/*.cs
mv "$work/LevelBrowser.dll" bin/LevelBrowser.dll
print "Built $PWD/bin/LevelBrowser.dll"
