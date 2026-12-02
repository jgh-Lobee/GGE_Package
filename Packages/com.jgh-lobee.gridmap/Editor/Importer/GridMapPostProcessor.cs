// Optional auto generation when '.gridmap' is imported
// '.gridmap' 파일을 가져왔을 때 자동으로 다시 생성할 지 여부

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GridMap
{
    public class GridMapPostProcessor : AssetPostprocessor
    {
        private const string AutoGenerateKey = "GridMap.AutoGenerate";
        private const string AutoGenerateMenu = "Tools/GridMap/AutoGenerate";

        private static readonly List<string> pendingPaths = new();

        public static bool AutoGenerate
        {
            get => EditorPrefs.GetBool(AutoGenerateKey, false);
            set => EditorPrefs.SetBool(AutoGenerateKey, value);
        }

        [MenuItem(AutoGenerateMenu, false, 100)]
        private static void ToggleAutoGenerate()
        {
            AutoGenerate = !AutoGenerate;
        }

        [MenuItem(AutoGenerateMenu, true)]
        private static bool ToggleAutoGenerateValidate()
        {
            Menu.SetChecked(AutoGenerateMenu, AutoGenerate);

            return true;
        }

        public static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {
            if (Application.isBatchMode || !AutoGenerate) return;

            foreach (string path in importedAssets)
            {
                if (!path.EndsWith(".gridmap") || pendingPaths.Contains(path) || AssetDatabase.IsValidFolder(path)) continue;

                pendingPaths.Add(path);
            }

            if (pendingPaths.Count == 0) return;

            EditorApplication.delayCall -= GeneratePending;
            EditorApplication.delayCall += GeneratePending;
        }

        public static void GeneratePending()
        {
            string[] paths = pendingPaths.ToArray();

            pendingPaths.Clear();

            foreach (string path in paths)
            {
                GridMapGenerator.Generate(path, true);
            }
        }
    }
}
