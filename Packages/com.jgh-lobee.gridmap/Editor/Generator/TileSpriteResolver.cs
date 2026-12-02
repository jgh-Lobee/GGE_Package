// Get sprite from TileBase types for thumbnail
// 썸네일에 쓰기위해 Tilebase 타입으로 스프라이트를 가져옴

using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    // Get sprite from TileBase other than Tile.
    internal static class TileSpriteResolver
    {
        public static Sprite Resolve(TileBase tile)
        {
            if (tile == null) return null;

            if (tile is Tile t) return t.sprite;

            GameObject probe = new("TileSpriteProbe") { hideFlags = HideFlags.HideAndDontSave };

            try
            {
                probe.AddComponent<Grid>();

                GameObject layer = new("Layer") { hideFlags = HideFlags.HideAndDontSave };

                layer.transform.SetParent(probe.transform, false);

                Tilemap tilemap = layer.AddComponent<Tilemap>();

                tilemap.SetTile(Vector3Int.zero, tile);

                return tilemap.GetSprite(Vector3Int.zero);
            }
            finally
            {
                Object.DestroyImmediate(probe);
            }
        }
    }
    
}
