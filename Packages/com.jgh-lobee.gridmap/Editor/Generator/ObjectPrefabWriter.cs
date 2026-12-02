// Write object layers placed at GGE
// GGE 에서 배치한 오브젝트 레이어를 생성

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GridMap
{
    internal static class ObjectPrefabWriter
    {
        public static void WriteObjectPrefab(GridMapLayout layout, bool reuseRoot)
        {
            string path = GridMapGenerator.GetObjectPrefabPath(layout.gridMapPath);
            GameObject root = PrefabRoot.OpenRoot(path, reuseRoot, out bool loaded);

            List<string> names = new();

            foreach (LayerInfo info in layout.layers)
            {
                if (info.data.kind != GridMapGenerator.ObjectKind) continue;

                Transform layerTransform = PrefabRoot.GetOrCreateChild(root.transform, info.data.id);

                layerTransform.localPosition = -layout.pivotPosition;

                PrefabRoot.DestroyChildren(layerTransform);

                GameObject prefab = (GameObject)info.asset;

                foreach (Vector2Int cell in info.cells)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, layerTransform);
                    Vector3 corner = LayerLayout.CalculateCellCorner(cell, layout);
                    Vector2 placedPivot = info.PlacedPivot;

                    inst.name = $"{prefab.name}_{cell.x}_{cell.y}";
                    inst.transform.localPosition = new Vector3(corner.x + placedPivot.x, corner.y + placedPivot.y, 0f);

                    if (info.stretch != Vector2.one) inst.transform.localScale = Vector3.Scale(prefab.transform.localScale, new Vector3(info.stretch.x, info.stretch.y, 1f));
                }

                names.Add(info.data.id);
            }

            PrefabRoot.RemoveUnusedChildren(root.transform, names);

            PrefabRoot.SaveRoot(root, path, loaded);
        }
    }
}
