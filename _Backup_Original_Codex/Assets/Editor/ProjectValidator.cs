using System;
using UnityEditor;
using UnityEngine;

namespace DesafioDoMilhao.Editor
{
    public static class ProjectValidator
    {
        public static void Run()
        {
            if (GameCatalog.Categories.Length != GameCatalog.CategoryCount) throw new Exception("Quantidade de categorias inválida.");
            var questionCount = 0;
            foreach (var category in GameCatalog.Categories)
            {
                if (category.questions == null || category.questions.Length != GameCatalog.StagesPerCategory) throw new Exception("Categoria com número inválido de fases: " + category.name);
                foreach (var question in category.questions)
                {
                    if (question.answers == null || question.answers.Length != 4 || question.correctIndex < 0 || question.correctIndex > 3) throw new Exception("Questão inválida: " + question.prompt);
                    questionCount++;
                }
            }
            var serialized = JsonUtility.ToJson(new SavedGame { started = true, avatar = new AvatarAppearance { nickname = "Teste" } });
            var restored = JsonUtility.FromJson<SavedGame>(serialized);
            restored.EnsureIntegrity();
            if (restored.completed.Length != GameCatalog.TotalQuestions) throw new Exception("Persistência de fases inválida.");
            if (EditorBuildSettings.scenes.Length == 0 || !EditorBuildSettings.scenes[0].enabled) throw new Exception("Main.unity não está no Build Settings.");
            Debug.Log($"VALIDAÇÃO APROVADA: {GameCatalog.Categories.Length} categorias, {questionCount} perguntas, JSON local e cena principal configurados.");
        }
    }
}
