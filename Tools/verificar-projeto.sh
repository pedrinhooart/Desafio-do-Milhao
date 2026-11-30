#!/bin/bash
# Verificação offline (sem licença do Unity): compila UGUI/TMP reais + scripts do jogo contra as DLLs
# do Unity 6000.6.3f1 instalado e roda as verificações de regras (Assets/Editor/GameRulesChecks.cs) no .NET 8.
# Uso (Git Bash): bash Tools/verificar-projeto.sh   — saída em Tools/.build
E="/c/Program Files/Unity/Hub/Editor/6000.6.3f1/Editor/Data"
U="$E/Resources/PackageManager/BuiltInPackages/com.unity.ugui"
P="$(cd "$(dirname "$0")/.." && pwd)"
B="$P/Tools/.build"; mkdir -p "$B"
DOTNET="$E/DotNetSdk/dotnet.exe"; CSC="$E/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll"
w() { cygpath -w "$1"; }
REFS=()
# Módulos internos desativados (com.unity.modules.* fora do packages-lock.json) não são referenciados,
# exatamente como no Unity: usar uma API de um módulo ausente deve falhar aqui também.
ACTIVE="$(cat "$P/Packages/manifest.json" "$P/Packages/packages-lock.json" 2>/dev/null)"
DISABLED=(); PKG_ONLY_REFS=()  # pacotes (UGUI/TMP) declaram seus módulos no asmdef e os veem sempre
for m in "$E/Resources/PackageManager/BuiltInPackages/com.unity.modules."*; do
  [ -d "$m" ] || continue; name="$(basename "$m")"
  echo "$ACTIVE" | grep -q "\"$name\"" || DISABLED+=("unityengine.${name#com.unity.modules.}module.dll")
done
for d in "$E/Managed/UnityEngine/"*.dll; do
  base="$(basename "$d")"; lower="$(echo "$base" | tr 'A-Z' 'a-z')"
  case "$base" in UnityEditor.*) continue;; esac
  skip=0; for x in "${DISABLED[@]}"; do [ "$lower" = "$x" ] && skip=1; done
  if [ $skip = 1 ]; then PKG_ONLY_REFS+=("-r:$(w "$d")"); else REFS+=("-r:$(w "$d")"); fi
done
echo "Módulos internos desativados no projeto: ${#DISABLED[@]}"
REFS+=("-r:$(w "$E/NetStandard/ref/2.1.0/netstandard.dll")")
COMMON=(-nologo -noconfig -nostdlib+ -langversion:9 -target:library -nowarn:0649,0169,0414,0067,0219,1701,1702 -unsafe+ "-define:UNITY_6000_0_OR_NEWER;UNITY_2023_1_OR_NEWER;UNITY_2023_2_OR_NEWER;UNITY_2022_1_OR_NEWER;UNITY_2021_2_OR_NEWER;UNITY_2020_2_OR_NEWER;UNITY_2019_4_OR_NEWER;UNITY_2019_3_OR_NEWER;UNITY_2018_3_OR_NEWER;TEXTCORE_FONT_ENGINE_1_5_OR_NEWER;UNITY_2022_3_OR_NEWER;UNITY_2021_3_OR_NEWER;UNITY_2020_1_OR_NEWER;UNITY_2019_1_OR_NEWER;UNITY_5_3_OR_NEWER;UNITY_STANDALONE;UNITY_STANDALONE_WIN;PACKAGE_PHYSICS;PACKAGE_PHYSICS2D;PACKAGE_UITOOLKIT;ENABLE_LEGACY_INPUT_MANAGER;$EXTRA_DEFINES")
build() { # name srcdir|filelist refs...
  local name="$1"; shift; local list="$B/$name.rsp"; : > "$list"
  while [ "$1" != "--" ]; do find "$1" -name "*.cs" | while read f; do echo "\"$(w "$f")\"" >> "$list"; done; shift; done; shift
  "$DOTNET" "$(w "$CSC")" "${COMMON[@]}" "${REFS[@]}" "$@" "-out:$(w "$B/$name.dll")" "@$(w "$list")" > "$B/$name.log" 2>&1
  local rc=$?; echo "[$name] exit=$rc errors=$(grep -c ' error ' "$B/$name.log") warnings=$(grep -c ' warning ' "$B/$name.log")"; return $rc
}
EDITOR_DLLS=(); for d in "$E/Managed/UnityEngine/UnityEditor."*.dll; do EDITOR_DLLS+=("-r:$(w "$d")"); done
if [ "$SKIP_PKG" != "1" ]; then
build Unity.InternalAPIEngineBridge.004 "$U/Runtime/InternalBridge" --
build UnityEngine.UI "$U/Runtime/UGUI" -- "${PKG_ONLY_REFS[@]}" -define:UNITY_EDITOR "${EDITOR_DLLS[@]}" "-r:$(w "$B/Unity.InternalAPIEngineBridge.004.dll")"
build Unity.TextMeshPro "$U/Runtime/TMP" -- "${PKG_ONLY_REFS[@]}" -define:UNITY_EDITOR "${EDITOR_DLLS[@]}" "-r:$(w "$B/UnityEngine.UI.dll")" "-r:$(w "$B/Unity.InternalAPIEngineBridge.004.dll")"
fi
PKG=("-r:$(w "$B/UnityEngine.UI.dll")" "-r:$(w "$B/Unity.TextMeshPro.dll")")
build Assembly-CSharp "$P/Assets/Scripts" -- "${PKG[@]}"
EREFS=("${EDITOR_DLLS[@]}" "-r:$(w "$B/Assembly-CSharp.dll")")
build Assembly-CSharp-Editor "$P/Assets/Editor" -- "${PKG[@]}" "${EREFS[@]}"
# --- Testes de regras no .NET 8 do Unity ---
T="$B/tests"; mkdir -p "$T"
cp "$B/Assembly-CSharp.dll" "$E/Managed/UnityEngine/UnityEngine.CoreModule.dll" "$T/"
cat > "$T/Program.cs" <<'CS'
public static class Program
{
    public static int Main()
    {
        var failures = DesafioDoMilhao.Editor.GameRulesChecks.Run();
        foreach (var f in failures) System.Console.WriteLine("FALHA: " + f);
        System.Console.WriteLine(failures.Count == 0 ? "TODAS AS VERIFICACOES DE REGRAS PASSARAM" : failures.Count + " falha(s)");
        return failures.Count == 0 ? 0 : 1;
    }
}
CS
"$DOTNET" "$(w "$CSC")" -nologo -noconfig -nostdlib+ -target:exe -langversion:9 "-r:$(w "$E/NetStandard/ref/2.1.0/netstandard.dll")" "-r:$(w "$T/Assembly-CSharp.dll")" "-r:$(w "$T/UnityEngine.CoreModule.dll")" "-out:$(w "$T/RulesTests.dll")" "$(w "$T/Program.cs")" "$(w "$P/Assets/Editor/GameRulesChecks.cs")" || exit 1
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"},"rollForward":"LatestMajor"}}' > "$T/RulesTests.runtimeconfig.json"
DOTNET_ROOT="$(w "$E/DotNetSdk")" "$DOTNET" "$(w "$T/RulesTests.dll")"
