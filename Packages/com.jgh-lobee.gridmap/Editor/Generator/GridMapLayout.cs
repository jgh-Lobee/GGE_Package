// Resolved data for generation
// 생성할 때 사용할 layout에서 해석해둔 데이터들

using System.Collections.Generic;
using UnityEngine;

namespace GridMap
{
    internal sealed class GridMapLayout
    {
        public string gridMapPath;
        public Vector3 cellSize;
        public Vector3 cellGap;
        public Vector3 pivotPosition;
        public List<LayerInfo> layers = new();
    }
}
