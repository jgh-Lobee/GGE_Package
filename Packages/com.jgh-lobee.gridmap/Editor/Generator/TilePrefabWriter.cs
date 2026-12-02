// Writes tile layer into tile prefab placed at GGE
// GGE에서 배치한 타일 레이어를 프리팹으로 생성

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    internal static class TilePrefabWriter
    {
        public static void WriteTilesPrefab(GridMapLayout layout, bool reuseRoot)
        {
            string path = GridMapGenerator.GetTilePrefabPath(layout.gridMapPath);
            GameObject root = PrefabRoot.OpenRoot(path, reuseRoot, out bool loaded);

            Transform gridTransform = PrefabRoot.GetOrCreateChild(root.transform, GridMapGenerator.GridName);
            Grid grid = PrefabRoot.GetOrAddComponent<Grid>(gridTransform.gameObject);

            grid.cellSize = layout.cellSize;
            grid.cellGap = layout.cellGap;
            grid.cellLayout = GridLayout.CellLayout.Rectangle;
            grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;

            gridTransform.localPosition = -layout.pivotPosition;

            Vector3 stride = layout.cellSize + layout.cellGap;

            List<string> names = new();
            int order = 0;

            foreach (LayerInfo info in layout.layers)
            {
                if (info.data.kind != GridMapGenerator.TileKind) continue;

                Transform layerTransform = PrefabRoot.GetOrCreateChild(gridTransform, info.data.id);
                Tilemap tilemap = PrefabRoot.GetOrAddComponent<Tilemap>(layerTransform.gameObject);
                TilemapRenderer tilemapRenderer = PrefabRoot.GetOrAddComponent<TilemapRenderer>(layerTransform.gameObject);

                TileBase tileBase = info.asset as TileBase;

                if (tileBase == null) tileBase = TileAssetStore.GetOrCreateTile(info.sprite, layout.gridMapPath);
                tilemap.ClearAllTiles();


                tilemap.tileAnchor = LayerLayout.CalculateTileAnchor(layout, info);

                tilemapRenderer.detectChunkCullingBounds = TilemapRenderer.DetectChunkCullingBounds.Manual;
                tilemapRenderer.chunkCullingBounds = LayerLayout.CalculateCullingBounds(info, stride);

                Vector3Int[] positions = new Vector3Int[info.cells.Count];
                TileBase[] tiles = new TileBase[info.cells.Count];

                for (int i = 0; i < info.cells.Count; ++i)
                {
                    positions[i] = new Vector3Int(info.cells[i].x, info.cells[i].y, 0);
                    tiles[i] = tileBase;
                    tilemap.SetTile(positions[i], tiles[i]);
                }

                if (info.stretch != Vector2.one)
                {
                    Matrix4x4 stretchMatrix = Matrix4x4.Scale(new Vector3(info.stretch.x, info.stretch.y, 1f));

                    foreach (Vector3Int pos in positions)
                    {
                        tilemap.SetTransformMatrix(pos, stretchMatrix);
                    }
                    if (positions.Length > 0 && (tilemap.GetTileFlags(positions[0]) & TileFlags.LockTransform) != 0)
                    {
                        Debug.LogWarning($"[GridMap] {layout.gridMapPath} layer '{info.data.id}' : tile '{tileBase.name}' locks its transform, "
                        + $"so it cannot stretch ( {info.stretch.x:0.###}, {info.stretch.y:0.###} ) to cover the cell gap. Gaps will look empty. "
                        + $"Use cell gap 0, or 1 cell footprint, or tile without LockTransform", AssetDatabase.LoadMainAssetAtPath(layout.gridMapPath));
                    }
                }

                tilemap.CompressBounds();

                tilemapRenderer.sortingOrder = order;

                order++;

                names.Add(info.data.id);
            }

            PrefabRoot.RemoveUnusedChildren(gridTransform, names);
            PrefabRoot.SaveRoot(root, path, loaded);
        }
    }
}
