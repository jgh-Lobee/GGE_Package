// Position math
// 위치 관련 연산

using UnityEngine;

namespace GridMap
{
    internal static class LayerLayout
    {
        public static Vector3 CalculateTileAnchor(GridMapLayout layout, LayerInfo info)
        {
            return new Vector3( info.PlacedPivot.x / layout.cellSize.x, info.PlacedPivot.y / layout.cellSize.y, 0f );
        }

        public static Vector3 CalculateCullingBounds(LayerInfo info, Vector3 stride)
        {
            return new Vector3(info.footprint.x * stride.x, info.footprint.y * stride.y,  0f);
        }

        public static Vector3 CalculateCellCorner(Vector2Int cell, GridMapLayout layout)
        {
            Vector3 stride = layout.cellSize + layout.cellGap;

            return new Vector3(cell.x * stride.x, cell.y * stride.y, 0f);
        }

        public static Vector2 CalculateStretch(Vector2Int footprint, GridMapLayout layout)
        {
            float x = (footprint.x * layout.cellSize.x + (footprint.x - 1) * layout.cellGap.x) / (footprint.x * layout.cellSize.x);
            float y = (footprint.y * layout.cellSize.y + (footprint.y - 1) * layout.cellGap.y) / (footprint.y * layout.cellSize.y);

            return new Vector2(x, y);
        }

        public static Vector3 CalculatePivotPosition(GridMapLayout layout, float[] pivot)
        {
            bool hasCell = false;
            Vector2Int min = Vector2Int.zero;
            Vector2Int max = Vector2Int.zero;

            foreach (LayerInfo info in layout.layers)
            {
                foreach (Vector2Int cell in info.cells)
                {
                    Vector2Int far = cell + info.footprint - Vector2Int.one;

                    if (!hasCell)
                    {
                        min = cell;
                        max = far;
                        hasCell = true;

                        continue;
                    }

                    min = Vector2Int.Min(min, cell);
                    max = Vector2Int.Max(max, far);

                }
            }

            if (!hasCell) return Vector3.zero;

            Vector3 boundsMin = CalculateCellCorner(min, layout);
            Vector3 boundsMax = CalculateCellCorner(max, layout) + new Vector3(layout.cellSize.x, layout.cellSize.y, 0f);

            Vector2 normalized = pivot != null && pivot.Length >= 2 ? new Vector2(pivot[0], pivot[1]) : Vector2.zero;

            return new Vector3(Mathf.Lerp(boundsMin.x, boundsMax.x, normalized.x), Mathf.Lerp(boundsMin.y, boundsMax.y, normalized.y), 0f);
        }

        public static Vector2Int CalculateFootprint(Sprite sprite, GridMapLayout layout)
        {
            if (sprite == null) return Vector2Int.one;

            Vector2 sizeUnits = sprite.rect.size / sprite.pixelsPerUnit;

            int width = Mathf.Max(1, Mathf.CeilToInt(sizeUnits.x / layout.cellSize.x - 0.0001f));
            int height = Mathf.Max(1, Mathf.CeilToInt(sizeUnits.y / layout.cellSize.y - 0.0001f));

            return new Vector2Int(width, height);
        }
    }
}
