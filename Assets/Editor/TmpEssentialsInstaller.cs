using TMPro;
using UnityEditor;
using UnityEngine;

namespace DesafioDoMilhao.Editor
{
    /// <summary>
    /// Toda a interface do jogo usa TextMeshPro. Sem os "TMP Essential Resources" (TMP Settings, fonte
    /// LiberationSans SDF e shaders) o TMP lança NullReferenceException em todo texto e o jogo não inicia.
    /// Este instalador importa o pacote oficial que acompanha o com.unity.ugui assim que o projeto abre,
    /// e impede a entrada no Play Mode enquanto os recursos não existirem.
    /// </summary>
    [InitializeOnLoad]
    public static class TmpEssentialsInstaller
    {
        private const string SettingsAssetPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string SessionKey = "DesafioDoMilhao.TmpEssentialsImportRequested";

        static TmpEssentialsInstaller()
        {
            EditorApplication.delayCall += ImportIfMissing;
            EditorApplication.playModeStateChanged += BlockPlayWithoutResources;
        }

        public static bool ResourcesPresent =>
            AssetDatabase.LoadAssetAtPath<TMP_Settings>(SettingsAssetPath) != null ||
            Resources.Load<TMP_Settings>("TMP Settings") != null;

        [MenuItem("Desafio do Milhão/Importar recursos do TextMeshPro")]
        public static void ImportNow()
        {
            if (ResourcesPresent)
            {
                Debug.Log("Desafio do Milhão: os recursos essenciais do TextMeshPro já estão no projeto.");
                return;
            }
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            Debug.Log("Desafio do Milhão: importação dos TMP Essential Resources iniciada (Assets/TextMesh Pro).");
        }

        private static void ImportIfMissing()
        {
            // Pede a importação uma única vez por sessão do Editor, para não repetir durante recompilações.
            if (ResourcesPresent || SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            ImportNow();
        }

        private static void BlockPlayWithoutResources(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode || ResourcesPresent) return;
            EditorApplication.isPlaying = false;
            Debug.LogError("Desafio do Milhão: faltam os TMP Essential Resources. Use o menu 'Desafio do Milhão > Importar recursos do TextMeshPro' (ou Window > TextMeshPro > Import TMP Essential Resources) e pressione Play novamente.");
        }
    }
}
