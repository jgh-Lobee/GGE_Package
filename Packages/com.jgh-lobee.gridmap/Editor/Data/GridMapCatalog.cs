using System;
using UnityEngine;

namespace GridMap
{
    [Serializable]
    public class GridMapCatalog
    {
        public int format = 1;
        public string unityVersion;
        public CatalogEntry[] assets = new CatalogEntry[0];
    }

    [Serializable]
    public class CatalogEntry
    {
        public string guid;
        public long localId;
        public string path;
        public string name;
        public string type; // Sprite, Tile, Prefab, Texture
        public string placement; // placing in grid or object
        public string thumbnail; // relative path from catalog folder
        public string thumbnailSource; // sprite = sprite pixel, preview = AssetPreview, icon = icon
        public float pixelsPerUnit; // 0 if no sprite
        public int[] pixelSize = new int[0];
        public float[] spritePivot = new float[0];
    }
}
