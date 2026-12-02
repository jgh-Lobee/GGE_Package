// Map Generation. read '.gridmap', resolve layout, write the tile prefab and object prefab into "<map>_Generated"
// 맵 생성. '.gridmap' 을 읽고 레이아웃을 불러와 배치 좌표 값 계산, "<map>_Generated" 안에 타일 프리팹과 오브젝트 프리팹 생성

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    public static class GridMapGenerator
    {
        public const string TilesSuffix = "_Tiles";
        public const string ObjectsSuffix = "_Objects";
        public const string GridName = "Grid";
        public const string TileKind = "tile";
        public const string ObjectKind = "object";

        public static string GetOutputFolder(string path)
        {
            string folder = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileNameWithoutExtension(path);

            return $"{folder}/{name}_Generated";
        }

        public static string GetTilePrefabPath(string path) => $"{GetOutputFolder(path)}/{Path.GetFileNameWithoutExtension(path)}{TilesSuffix}.prefab";
        public static string GetObjectPrefabPath(string path) => $"{GetOutputFolder(path)}/{Path.GetFileNameWithoutExtension(path)}{ObjectsSuffix}.prefab";

        public static string GetTileFolder(string path) => $"{GetOutputFolder(path)}/Tiles";


        public static bool Generate(string path, bool reuseRoot)
        {
            GridMapData data = JsonUtility.FromJson<GridMapData>(File.ReadAllText(path));

            if (data == null)
            {
                Debug.LogError($"Failed to read grid map data from {path}");
                return false;
            }

            GridMapLayout layout = BuildGridMapLayout(data, path);

            if (layout == null) return false;

            PrefabRoot.CheckFolder(GetOutputFolder(path));

            bool hasTileLayer = layout.layers.Exists(t => t.data.kind == TileKind);
            bool hasObjectLayer = layout.layers.Exists(o => o.data.kind == ObjectKind);

            if (hasTileLayer) TilePrefabWriter.WriteTilesPrefab(layout, reuseRoot);
            if (hasObjectLayer) ObjectPrefabWriter.WriteObjectPrefab(layout, reuseRoot);

            AssetDatabase.SaveAssets();

            Debug.Log($"[GridMap] Generated : {path} (reuseRoot {reuseRoot})");

            return true;
        }

        private static GridMapLayout BuildGridMapLayout(GridMapData data, string path)
        {
            GridMapLayout layout = new GridMapLayout();

            layout.gridMapPath = path;
            layout.cellSize = ToVector3(data.grid.cellSize, new Vector3(1f, 1f, 0f));
            layout.cellGap = ToVector3(data.grid.cellGap, Vector3.zero);

            if (layout.cellSize.x <= 0 || layout.cellSize.y <= 0)
            {
                Debug.LogError($"Invalid cell size in grid map data from {path}");
                return null;
            }

            foreach (GridLayerData layerData in data.layers)
            {
                LayerInfo info = BuildLayerInfo(layerData, layout);

                if (info == null) return null;

                layout.layers.Add(info);
            }

            layout.pivotPosition = LayerLayout.CalculatePivotPosition(layout, data.pivot);

            return layout;
        }

        private static LayerInfo BuildLayerInfo(GridLayerData layerData, GridMapLayout layout)
        {
            LayerInfo info = new LayerInfo();

            info.data = layerData;
            info.asset = AssetResolver.LoadAsset(layerData.asset);

            if (info.asset == null)
            {
                Debug.LogError($"Asset not found for layer {layerData.id}");
                return null;
            }

            bool isTile = info.asset is Sprite || info.asset is TileBase;
            bool isPrefab = info.asset is GameObject;

            if ((layerData.kind == TileKind && !isTile) || (layerData.kind == ObjectKind && !isPrefab) || (layerData.kind != TileKind && layerData.kind != ObjectKind))
            {
                Debug.LogError($"{info.asset.GetType().Name} is not fit with [GridMap] Layer {layerData.id}: Type {layerData.kind} ");
                return null;
            }

            info.sprite = AssetResolver.FindSprite(info.asset, out Vector2 offset);

            if (layerData.footprint.Length == 2) info.footprint = new  Vector2Int(layerData.footprint[0], layerData.footprint[1]);
            else info.footprint = LayerLayout.CalculateFootprint(info.sprite, layout);

            if (info.sprite != null) info.pivotUnits = info.sprite.pivot / info.sprite.pixelsPerUnit - offset;
            else info.pivotUnits = new Vector2(layout.cellSize.x * 0.5f, layout.cellSize.y * 0.5f);

            info.stretch = LayerLayout.CalculateStretch(info.footprint, layout);

            for (int i = 0; i < layerData.cells.Length - 1; i += 2)
            {
                info.cells.Add(new Vector2Int(layerData.cells[i], layerData.cells[i + 1]));
            }

            return info;
        }

        private static Vector3 ToVector3(float[] arr, Vector3 defaultValue)
        {
            if (arr == null || arr.Length < 3) return defaultValue;

            return new Vector3(arr[0], arr[1], arr[2]);
        }
    }

}
