// An asset whose AssetPreview thumbnail is not ready yet.
// AssetPreview의 썸네일이 아직 안 나온 에셋

using UnityEngine;

namespace GridMap
{
    internal sealed class PendingPreview
    {
        public CatalogEntry entry;
        public Object asset;
    }
}
