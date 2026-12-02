// One Layer ready to generate
// 생성 준비가 완료된 레이어

using System.Collections.Generic;
using UnityEngine;

namespace GridMap
{
    internal sealed class LayerInfo
    {
        public GridLayerData data;
        public Object asset;
        public Sprite sprite;
        public Vector2Int footprint;
        public Vector2 pivotUnits; // distance from pivot to bottom-left in units
        public Vector2 stretch; // rate of stretching to cover between cell gap.
        public List<Vector2Int> cells = new();
        public Vector2 PlacedPivot => Vector2.Scale(pivotUnits, stretch);
    }
}
