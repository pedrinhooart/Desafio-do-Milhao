using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace DesafioDoMilhao.Editor
{
    public static class ProjectValidator
    {
        /// <summary>
        /// Valida catálogo, regras de progressão, persistência JSON, cena no Build Settings, recursos do
        /// TextMeshPro e cobertura de glifos da fonte. Também pode ser executado em batch mode:
        /// Unity -batchmode -quit -projectPath . -executeMethod DesafioDoMilhao.Editor.ProjectValidator.Run
        /// </summary>
        [MenuItem("Desafio do Milhão/Validar projeto")]
        public static void Run()
        {
            var failures = GameRulesChecks.Run();

            var questionCount = 0;
            foreach (var category in GameCatalog.Categories) questionCount += category.questions?.Length ?? 0;

            // Persistência: ida e volta pelo JsonUtility, o mesmo serializador do SaveService.
            var original = new SavedGame { started = true, avatar = new AvatarAppearance { nickname = "Teste", hair = 3 }, coins = 42 };
            original.completed = new bool[GameCatalog.TotalQuestions];
            original.completed[0] = true;
            original.openedChests = new List<string> { "chest-610" };
            original.EnsureIntegrity();
            var restored = JsonUtility.FromJson<SavedGame>(JsonUtility.ToJson(original));
            restored.EnsureIntegrity();
            if (restored.completed.Length != GameCatalog.TotalQuestions || !restored.completed[0]) failures.Add("Persistência de fases inválida.");
            if (restored.avatar.nickname != "Teste" || restored.avatar.hair != 3 || restored.coins != 42) failures.Add("Persistência do avatar/moedas inválida.");
            if (!restored.openedChests.Contains("chest-610") || restored.correctCount != 1) failures.Add("Persistência de baús/acertos inválida.");

            if (EditorBuildSettings.scenes.Length == 0 || !EditorBuildSettings.scenes[0].enabled) failures.Add("Main.unity não está no Build Settings.");

            if (!TmpEssentialsInstaller.ResourcesPresent)
                failures.Add("TMP Essential Resources ausentes (menu Desafio do Milhão > Importar recursos do TextMeshPro).");
            else
                CheckGlyphs(failures);

            if (failures.Count > 0)
                throw new Exception("VALIDAÇÃO REPROVADA:\n- " + string.Join("\n- ", failures));
            Debug.Log($"VALIDAÇÃO APROVADA: {GameCatalog.Categories.Length} categorias, {questionCount} perguntas, regras de progressão, JSON local, cena principal e fonte configurados.");
        }

        private static void CheckGlyphs(List<string> failures)
        {
            var font = TMP_Settings.defaultFontAsset;
            if (font == null) { failures.Add("TMP Settings sem fonte padrão."); return; }
            // Procura também nas fontes de fallback (LiberationSans SDF - Fallback é dinâmica e gera os glifos sob demanda).
            if (font.HasCharacters(GameRulesChecks.InterfaceGlyphs(), out uint[] missing, true, true) || missing == null || missing.Length == 0) return;
            var text = new System.Text.StringBuilder();
            foreach (var unicode in missing) text.Append(char.ConvertFromUtf32((int)unicode)).Append(' ');
            failures.Add("Glifos ausentes na fonte padrão: " + text);
        }
    }
}
