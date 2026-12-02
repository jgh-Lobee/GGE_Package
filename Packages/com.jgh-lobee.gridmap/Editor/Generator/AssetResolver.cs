// Loads asset reference and finds sprites to place
// assetref를 불러오고 배치할 스프라이트를 찾음

using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    internal static class AssetResolver
    {
        public static Object LoadAsset(AssetRefData assetReference)
        {
            string path = assetReference.guid != null ? AssetDatabase.GUIDToAssetPath(assetReference.guid) : null;

            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning($"Asset with GUID {assetReference.guid} not found.");
                return null;
            }

            Object obj = null;

            if (assetReference.localId == 0) obj = AssetDatabase.LoadAssetAtPath<Object>(path);
            else
            {
                foreach (var candidates in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (candidates == null) continue;

                    if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(candidates, out string _, out long localId) && localId == assetReference.localId)
                    {
                        obj = candidates;
                        break;
                    }
                }
            }

            if (obj is Texture2D texture)
            {
                obj = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }

            return obj;
        }

        public static Sprite FindSprite(Object asset, out Vector2 offset)
        {
            offset = Vector2.zero;

            if (asset is Sprite sprite) return sprite;

            if (asset is TileBase tb) return TileSpriteResolver.Resolve(tb);

            if (asset is GameObject prefab)
            {
                SpriteRenderer spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);

                if (spriteRenderer == null) return null;

                Vector3 pos = prefab.transform.InverseTransformPoint(spriteRenderer.transform.position);

                offset = new Vector2(pos.x, pos.y);

                return spriteRenderer.sprite;
            }

            return null;
        }
    }
}
