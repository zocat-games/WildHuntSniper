using UnityEngine;
using UnityEditor;
using System.IO;

namespace Zocat
{
    public class TestGenerator : EditorWindow
    {
        private string scriptName = "NewScript";

        [MenuItem("Tools/Test Generator")]
        public static void ShowWindow()
        {
            GetWindow<TestGenerator>("Test Generator");
        }

        void OnGUI()
        {
            GUILayout.Label("Create MonoBehaviour Script", EditorStyles.boldLabel);

            scriptName = EditorGUILayout.TextField("Script Name", scriptName);

            if (GUILayout.Button("Create Script"))
            {
                CreateFolderAndScript(scriptName);
            }
        }

        void CreateFolderAndScript(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Debug.LogError("Script name cannot be empty.");
                return;
            }

            string basePath = "Assets/Zocat/Runtime/Movie/_Etc/_Test";
            string fullFolderPath = Path.Combine(basePath, name);
            string scriptPath = Path.Combine(fullFolderPath, name + ".cs");

            CreateFolderIfNotExists(basePath); // Bu helper fonksiyon klasörleri tek tek oluşturacak

            if (!AssetDatabase.IsValidFolder(fullFolderPath))
            {
                AssetDatabase.CreateFolder(basePath, name);
            }

            if (File.Exists(scriptPath))
            {
                Debug.LogWarning("Script already exists at: " + scriptPath);
                return;
            }

            string scriptContent = $@"using UnityEngine;
namespace Zocat
{{
    public class {name} : InstanceBehaviour
    {{
    
    }}
}}";

            File.WriteAllText(scriptPath, scriptContent);
            AssetDatabase.Refresh();

            Object scriptAsset = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
            Selection.activeObject = scriptAsset;

            Debug.Log($"Created script at: {scriptPath}");
        }

        // Helper function: klasör yolunu adım adım oluştur
        void CreateFolderIfNotExists(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = parts[i];
                string combined = current + "/" + next;
                if (!AssetDatabase.IsValidFolder(combined))
                {
                    AssetDatabase.CreateFolder(current, next);
                }

                current = combined;
            }
        }
    }
}