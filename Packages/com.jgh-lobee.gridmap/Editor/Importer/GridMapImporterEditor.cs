// Inspector of '.gridmap'. layer summary, Generate prefabs button.
// '.gridmap' 파일의 인스펙터 내용. 레이어 요약본, 프리팹 생성 버튼

using UnityEngine;
using UnityEditor.AssetImporters;
using UnityEditor;
using System;
using System.IO;

namespace GridMap
{
    [CustomEditor(typeof(GridMapImporter))]
    public class GridMapImporterEditor : ScriptedImporterEditor
    {
        GridMapData data;
        DateTime loadedTime;

        string error;

        public override void OnInspectorGUI()
        {
            GridMapImporter importer = (GridMapImporter)target;
            string path = importer.assetPath;

            if (!TryLoad(path))
            {
                EditorGUILayout.HelpBox($"Cannot read grid file: {error}", MessageType.Error);
                ApplyRevertGUI();
                return;
            }

            int objectCount = 0;

            foreach (GridLayerData layer in data.layers)
            {
                int cellCount = layer.cells.Length / 2;
                string placement = layer.kind == GridMapGenerator.TileKind ? "Grid Placement" :
                                   layer.kind == GridMapGenerator.ObjectKind ? "General Placement" : $"Unknown Kind '{layer.kind}'";

                EditorGUILayout.LabelField(layer.id, $"{placement}, {cellCount} cells");

                if (layer.kind == GridMapGenerator.ObjectKind) objectCount += cellCount;
            }

            EditorGUILayout.Space();

            EditorGUILayout.LabelField("Number of GameObjects to be created", objectCount.ToString());

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Prefabs"))
            {
                EditorApplication.delayCall += () => GridMapGenerator.Generate(path, true);
            }

            DrawPingButton("Tile Prefab", GridMapGenerator.GetTilePrefabPath(path));
            DrawPingButton("Object Prefab", GridMapGenerator.GetObjectPrefabPath(path));

            ApplyRevertGUI();
        }

        private bool TryLoad(string path)
        {
            DateTime writeTime = File.GetLastWriteTimeUtc(path);

            if (data != null && writeTime == loadedTime) return true;

            try
            {
                data = JsonUtility.FromJson<GridMapData>(File.ReadAllText(path));
                error = data == null ? "empty file" : null;
            }
            catch (Exception e)
            {
                data = null;
                error = e.Message;
            }

            loadedTime = writeTime;

            return data != null;
        }

        private static void DrawPingButton(string label, string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            using (new EditorGUI.DisabledScope(prefab == null))
            {
                if (GUILayout.Button(prefab != null ? $"Select {label}" : $"{label} not generated"))
                {
                    Selection.activeObject= prefab;
                    EditorGUIUtility.PingObject(prefab);
                }
            }
        }
    }

}
