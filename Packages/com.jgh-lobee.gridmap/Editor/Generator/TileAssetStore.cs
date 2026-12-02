// Creates Tile assets for sprite, reusing same Tile asset (same guid) for same sprite
// 스프라이트의 Tile 에셋 생성. 같은 Tile(guid)에 같은 스프라이트 사용

using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    internal static class TileAssetStore
    {
        public static TileBase GetOrCreateTile(Sprite sprite, string path)
        {
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string guid, out long localId);

            string folder = GridMapGenerator.GetTileFolder(path);
            string tilePath = $"{folder}/Tile_{sprite.name}_{guid}_{localId}.asset";

            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);

            if (tile != null)
            {
                if (tile.sprite != sprite)
                {
                    tile.sprite = sprite;

                    EditorUtility.SetDirty(tile);
                }

                return tile;
            }

            PrefabRoot.CheckFolder(folder);

            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;

            AssetDatabase.CreateAsset(tile, tilePath);

            return tile;
        }
    }
}
