using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lab8.EditorTools
{
    /// <summary>
    /// Agrega el menú "Lab 8" a la barra superior de Unity.
    /// "Crear escenario virtual" arma toda la escena, guarda los materiales como archivos
    /// y la deja lista para darle Play.
    /// </summary>
    public static class Lab8SceneMenu
    {
        const string Root = "Assets/Lab8";
        const string SceneFolder = Root + "/Scenes";
        const string MaterialFolder = Root + "/Materials";
        const string ScenePath = SceneFolder + "/Lab8_EscenarioVirtual.unity";

        [MenuItem("Lab 8/Crear escenario virtual", priority = 0)]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Campus GeoRA");
            var builder = root.AddComponent<GeoBootstrap>();

            GeoBootstrap.MaterialProvider = SaveMaterialAsset;
            try
            {
                builder.Build();
            }
            finally
            {
                GeoBootstrap.MaterialProvider = null;
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuild(ScenePath);

            Selection.activeGameObject = root;
            EditorUtility.DisplayDialog("Lab 8",
                "¡Escenario creado!\n\nEscena guardada en:\n" + ScenePath +
                "\n\nPresiona Play (▶) y haz clic en la vista Game para caminar.", "Listo");
        }

        [MenuItem("Lab 8/Abrir escena del laboratorio", priority = 1)]
        public static void OpenScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                EditorUtility.DisplayDialog("Lab 8", "Todavía no existe la escena. Usa primero 'Lab 8 > Crear escenario virtual'.", "OK");
                return;
            }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        static Material SaveMaterialAsset(string name, Color color, float emission, float smoothness)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.shader = GeoBootstrap.LitShader();
                GeoBootstrap.ConfigureMaterial(existing, color, emission, smoothness);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            var m = GeoBootstrap.CreateMaterial(name, color, emission, smoothness);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        static void AddSceneToBuild(string path)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path == path);
            list.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
