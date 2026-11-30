using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DesafioDoMilhao.Editor
{
    public static class ProjectGenerator
    {
        [MenuItem("Desafio do Milhão/Gerar cena principal")]
        public static void CreateProject()
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Desafio do Milhão");
            root.AddComponent<GameBootstrap>();
            const string scenePath = "Assets/Scenes/Main.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Desafio do Milhão: cena principal criada e adicionada ao Build Settings.");
        }
    }
}
