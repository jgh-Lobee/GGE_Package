// Open and save generated prefab and managing
// 생성된 프리팹을 열고 저장하고 관리
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GridMap
{
    internal static class PrefabRoot
    {
        public static GameObject OpenRoot(string path, bool reuseRoot, out bool loaded)
        {
            loaded = reuseRoot && File.Exists(path);

            if (loaded) return PrefabUtility.LoadPrefabContents(path);

            return new GameObject(Path.GetFileNameWithoutExtension(path));
        }

        public static void SaveRoot(GameObject root, string path, bool loaded)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path, out bool succ);

            if (!succ) Debug.LogError($"[GridMap] 프리팹 저장 실패 {path}");

            if (loaded) PrefabUtility.UnloadPrefabContents(root);
            else Object.DestroyImmediate(root);
        }

        public static Transform GetOrCreateChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);

            if (child != null) return child;

            GameObject create = new(name);
            create.transform.SetParent(parent, false);

            return create.transform;
        }

        public static T GetOrAddComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();

            if (component == null) component = target.AddComponent<T>();

            return component;
        }

        public static void DestroyChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; --i)
            {
                Object.DestroyImmediate(parent.GetChild(i).gameObject);
            }
        }

        public static void RemoveUnusedChildren(Transform parent, List<string> names)
        {
            for (int i = parent.childCount - 1; i >= 0; --i)
            {
                GameObject child = parent.GetChild(i).gameObject;

                if (!names.Contains(child.name)) Object.DestroyImmediate(child);
            }
        }

        public static void CheckFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');

            CheckFolder(parent);

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
