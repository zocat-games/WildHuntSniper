using UnityEngine;
using UnityEditor;
using System.IO;
using Zocat;

public class ClassGenerator : EditorWindow
{
    private string className = "NewComponent";
    private GameObject go;
    public bool CreateGameObject;
    public bool MonoSingleton;

    [MenuItem("Tools/Class Generator %F10")]
    public static void ShowWindow()
    {
        GetWindow<ClassGenerator>("Class Generator");
    }

    private void OnGUI()
    {
        GUILayout.Label("...", EditorStyles.boldLabel);
        className = EditorGUILayout.TextField("Name", className);
        MonoSingleton = EditorGUILayout.Toggle("MonoSingleton", MonoSingleton);
        CreateGameObject = EditorGUILayout.Toggle("CreateGameObject", CreateGameObject);
        /*--------------------------------------------------------------------------------------*/
        if (GUILayout.Button("Create"))
        {
            GUIUtility.systemCopyBuffer = className;
            if (string.IsNullOrWhiteSpace(className))
            {
                Debug.LogError("Can'not be empty.");
                return;
            }

            string targetFolder = GetSelectedFolderPath();
            CreateScriptFile(className, targetFolder);
            AssetDatabase.Refresh();

            if (CreateGameObject)
                EditorApplication.delayCall += () => { CreateGameObjectWithComponent(className, targetFolder); };
        }

        if (GUILayout.Button("Add Component") && CreateGameObject)
        {
            UnityEngineInternal.APIUpdaterRuntimeServices.AddComponent(go, "Assets/Zocat/Editor/ClassCreator.cs (38,13)", className);
            IsoHelper.Log("Component added");
        }
    }

    private string GetSelectedFolderPath()
    {
        string defaultPath = "Assets/Scripts/Generated";

        Object obj = Selection.activeObject;
        string path = AssetDatabase.GetAssetPath(obj);

        if (string.IsNullOrEmpty(path))
            return defaultPath;

        if (File.Exists(path))
            path = Path.GetDirectoryName(path);

        if (Directory.Exists(path))
            return path;

        return defaultPath;
    }

    private void CreateScriptFile(string name, string folderPath)
    {
        var tempPath = "Assets/Zocat/Runtime/Movie/Scripts/Managers";
        string filePath = Path.Combine(tempPath, name + ".cs");

        /*--------------------------------------------------------------------------------------*/
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        if (File.Exists(filePath))
        {
            Debug.LogWarning($"{name}.cs zaten var.");
            return;
        }

        Object folder = AssetDatabase.LoadAssetAtPath<Object>(tempPath);
        Selection.activeObject = folder;
        /*--------------------------------------------------------------------------------------*/
        string instanceTemplate =
            $@"using UnityEngine;
namespace Zocat
{{
public class {name} : InstanceBehaviour
    {{

    }}
}}
";

        string monoSingletonTemplate =
            $@"using UnityEngine;
namespace Zocat
{{
public class {name} : MonoSingleton<{name}>
    {{

    }}
}}
";
        var selectedTemplate = MonoSingleton ? monoSingletonTemplate : instanceTemplate;
        File.WriteAllText(filePath, selectedTemplate);
        if (MonoSingleton)
        {
            var textToAdd = TextToAdd(name);
            Add(textToAdd);
        }

        Debug.Log($"{className} created.");
    }

    private void CreateGameObjectWithComponent(string name, string folderPath)
    {
        go = new GameObject(name);
        go.transform.parent = GameObject.Find("GameManager").transform;
        string relativePath = folderPath.Replace(Application.dataPath, "Assets");
        string scriptPath = Path.Combine(relativePath, name + ".cs").Replace("\\", "/");

        MonoScript script = (MonoScript)AssetDatabase.LoadAssetAtPath(scriptPath, typeof(MonoScript));
        if (script != null)
        {
            var scriptClass = script.GetClass();
            if (scriptClass != null && scriptClass.IsSubclassOf(typeof(MonoBehaviour)))
            {
                go.AddComponent(scriptClass);
            }
            else
            {
                Debug.LogWarning("Script sınıfı henüz derlenmedi. Elle component ekleyin.");
            }
        }
    }

    public void Add(string coming)
    {
        var filePath = "Assets/Zocat/Runtime/Core/Scripts/Core/InstanceBehaviour.cs";
        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);

            // Son '}' karakterinden önce kodu yerleştir
            int lastBrace = content.LastIndexOf('}'); // namespace '}'
            int classBrace = content.LastIndexOf('}', lastBrace - 1); // class '}'

            if (classBrace != -1)
            {
                content = content.Insert(classBrace, coming);
                File.WriteAllText(filePath, content);
                AssetDatabase.Refresh();
                Debug.Log("Kod class'ın içine eklendi!");
            }
            else
            {
                Debug.LogError("Dosyada '}' bulunamadı!");
            }
        }
        else
        {
            Debug.LogError("Dosya bulunamadı: " + filePath);
        }
    }

    private string TextToAdd(string className)
    {
        return $"public {className} {className} => {className}.Instance;\n";
    }
}