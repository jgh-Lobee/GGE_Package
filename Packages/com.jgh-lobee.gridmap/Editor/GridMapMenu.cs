// Tool Menu about Exporting Catalog
// Tool 메뉴에서 카탈로그 내보내기 관련

using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GridMap
{
    public static class GridMapMenu
    {
        [MenuItem("Tools/GridMap/Export Catalog", false, 20)]
        public static void ExportMenu()
        {
            CatalogExporter.BeginExport(new string[] { "Assets" }, OnMenuExportDone);
        }

        public static void OnMenuExportDone(GridMapCatalog catalog)
        {
            int previewCount = catalog.assets.Count(c => c.thumbnailSource == CatalogExporter.SourcePreview);
            int iconCount = catalog.assets.Count(c => c.thumbnailSource == CatalogExporter.SourceIcon);


            Debug.Log($"[Catalog Export Completed : {catalog.assets.Length} (AssetPreview {previewCount}, icons {iconCount}) -> {CatalogExporter.CacheFolder}]");

            EditorUtility.RevealInFinder(Path.Combine(CatalogExporter.CacheFolder, CatalogExporter.CatalogFileName));
        }

    }
}
