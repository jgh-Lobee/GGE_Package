// Data Class for '.gridmap'. json  (JsonUtility)
// '.gridmap' 파일에서 사용할 json 유틸리티 데이터 클래스

using System;
using UnityEngine;

namespace GridMap
{
    [Serializable]
    public class GridMapData
    {
        public int format = 2;
        public GridSettingsData grid = new();
        public float[] pivot = new float[2] { 0f, 0f };
        public GridLayerData[] layers = new GridLayerData[0];

        // "bounds" : a point inside of bound
        // "origin" : independent to pivot.
        public string pivotMode = "bounds";
        public int[] originCell = new int[2] { 0, 0 };
    }

    [Serializable]
    public class GridSettingsData
    {
        public float[] cellSize = new float[3] { 1f, 1f, 0f };
        public float[] cellGap = new float[3] { 0f, 0f, 0f };
    }

    [Serializable]
    public class GridLayerData
    {
        public string id;
        public string kind; // "tile" : place in grid, "object" : place as object
        public AssetRefData asset = new();
        public int[] footprint = new int[0]; // [width, height]. sprite if its empty
        public int[] cells = new int[0];
    }

    [Serializable]
    public class AssetRefData
    {
        public string guid;
        public long localId;
    }
}
