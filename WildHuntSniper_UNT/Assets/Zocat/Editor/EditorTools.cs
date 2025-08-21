using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.ShortcutManagement;
using UnityEngine;
using Zocat;
using Random = UnityEngine.Random;

namespace UnityTools.EditorUtility
{
    public static class EditorTools
    {
        private const string MenuAssetPath = "Tools/Zocat/";
        private const int Priority = 2000;

        [MenuItem(MenuAssetPath + "Copy Full Path %&c", false, Priority + 2)]
        private static void CopyFullPath()
        {
            var guids = Selection.assetGUIDs;

            var assetPath = System.IO.Path.Combine(Application.dataPath,
                AssetDatabase.GUIDToAssetPath(guids[0]).Replace("Assets/", string.Empty));
            EditorGUIUtility.systemCopyBuffer = assetPath;
        }

        [MenuItem(MenuAssetPath + "Create Cube #&c", false)]
        private static void CreateCube()
        {
            GameObject.CreatePrimitive(PrimitiveType.Cube);
        }

        [MenuItem(MenuAssetPath + "Reset Position #&w", false)]
        private static void ResetPosition()
        {
            foreach (var _Item in Selection.transforms)
            {
                _Item.position = Vector3.zero;
            }
        }

        [MenuItem(MenuAssetPath + "Reset Rotation #&e", false)]
        private static void ResetRotation()
        {
            foreach (var _Item in Selection.transforms)
            {
                _Item.eulerAngles = Vector3.zero;
            }
        }

        [MenuItem(MenuAssetPath + "Reset Scale #&r", false)]
        private static void ResetScale()
        {
            foreach (var _Item in Selection.transforms)
            {
                _Item.localScale = Vector3.one;
            }
        }


        // [MenuItem(MenuAssetPath + "Create Parent _F10", false)]
        // private static void CreateParent()
        // {
        //     foreach (var _Item in Selection.transforms)
        //     {
        //         var selection = _Item;
        //         var go = new GameObject();
        //         go.transform.parent = selection.parent;
        //         go.transform.position = selection.transform.position;
        //         go.transform.rotation = selection.transform.rotation;
        //         selection.transform.parent = go.transform;
        //         go.name = "Main_" + selection.name;
        //     }
        // }

        [MenuItem(MenuAssetPath + "Exit Prefab _F10", false)]
        private static void ExitPrefabMode()
        {
            StageUtility.GoBackToPreviousStage();
        }


        [MenuItem(MenuAssetPath + "Clear All", false)]
        private static void ClearAllSaves()
        {
            ES3.DeleteFile("SaveFile.es3");
            PlayerPrefs.DeleteAll();
            IsoHelper.Log("All cleared...");
        }

        /*--------------------------------------------------------------------------------------*/
        [Shortcut("Tools/Clear Console", KeyCode.F1, ShortcutModifiers.Action)]
        public static void ClearConsole()
        {
            var logEntries = Type.GetType("UnityEditor.LogEntries, UnityEditor.dll");
            var clearMethod = logEntries.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
            clearMethod.Invoke(null, null);
        }


        [Shortcut("Tools/Go To Raycast Ground", KeyCode.F2, ShortcutModifiers.Action)]
        public static void GoToRaycastGround()
        {
            foreach (var item in Selection.gameObjects)
            {
                item.transform.PosY(.4f);
                item.transform.SameScale(.7f);
                item.transform.RotY(180);
            }
            // if (Physics.Raycast(_selected.transform.position, Vector3.down, out var hit))
            // {
            // _selected.transform.pos
            // transformto
            // }
        }

        [Shortcut("Tools/Zocat/Rotate Random Y", KeyCode.F2, ShortcutModifiers.Action)]
        public static void RotateRandomY()
        {
            foreach (var item in Selection.gameObjects)
            {
                var rnd = Random.Range(0, 180);
                item.transform.RotY(rnd);
            }
            // if (Physics.Raycast(_selected.transform.position, Vector3.down, out var hit))
            // {
            // _selected.transform.pos
            // transformto
            // }
        }

        [Shortcut("Tools/Zocat/Unparent", KeyCode.F7)]
        public static void ParentToLast()
        {
            foreach (var item in Helper.Selections)
            {
                if (item != Helper.Selections.Last()) item.transform.parent = Helper.Selections.Last().transform;
            }
        }


        private static GameObject _selected => Selection.activeGameObject;
        // [MenuItem(MenuAssetPath + "Apply All Overrides _F4")] // Ctrl + Shift + A (Windows) | Cmd + Shift + A (Mac)
        // private static void ApplyAllOverrides()
        // {
        //     GameObject selectedObject = Selection.activeGameObject;
        //     if (selectedObject == null)
        //     {
        //         Debug.LogWarning("No GameObject selected!");
        //         return;
        //     }
        //
        //     PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(selectedObject);
        //     if (prefabType == PrefabAssetType.NotAPrefab)
        //     {
        //         Debug.LogWarning("Selected object is not a Prefab instance!");
        //         return;
        //     }
        //
        //     PrefabUtility.ApplyPrefabInstance(selectedObject, InteractionMode.UserAction);
        //     Debug.Log("Applied all overrides to Prefab: " + selectedObject.name);
        // }

        // [MenuItem(MenuAssetPath + "Unpack Prefab _F5", false)]
        // private static void UnpackPrefab()
        // {
        //     // PrefabUtility.UnpackPrefabInstance(Selection.activeGameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        //     var list = Selection.gameObjects;
        //
        //     foreach (var item in list)
        //     {
        //         Unpack(item);
        //     }
        //
        //     void Unpack(GameObject selectedObject)
        //     {
        //         // GameObject selectedObject = Selection.activeGameObject;
        //         if (selectedObject == null)
        //         {
        //             Debug.LogWarning("No GameObject selected!");
        //             return;
        //         }
        //
        //         if (PrefabUtility.IsPartOfAnyPrefab(selectedObject))
        //         {
        //             // Undo kaydı ekle
        //             Undo.RegisterCompleteObjectUndo(selectedObject, "Unpack Prefab");
        //
        //             // Prefab bağlantısını kopar
        //             PrefabUtility.UnpackPrefabInstance(selectedObject, PrefabUnpackMode.Completely, InteractionMode.UserAction);
        //
        //             Debug.Log("Prefab unpacked: " + selectedObject.name);
        //         }
        //         else
        //         {
        //             Debug.LogWarning("Selected object is not a prefab instance!");
        //         }
        //     }
        // }

        /*--------------------------------------------------------------------------------------*/
    }
}