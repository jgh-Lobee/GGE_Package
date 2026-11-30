using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    internal static class TileAssetStore
    {
        // Create Tile asset with sprite.
        // Remain its GUID when it's same sprite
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
