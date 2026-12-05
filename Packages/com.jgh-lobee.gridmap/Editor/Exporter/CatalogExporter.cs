// Export 'catalog.json' and thumbnails into "<project>/GridMapCache".
// catalog.json 과 썸네일을 내보내 "<project>/GridMapCache" 위치에 저장

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridMap
{
    public static class CatalogExporter
    {
        internal const string CacheFolderName = "GridMapCache";
        internal const string ThumbnailFolderName = "thumbs";
        internal const string CatalogFileName = "catalog.json";

        internal const string SourceSprite = "sprite";
        internal const string SourcePreview = "preview";
        internal const string SourceIcon = "icon";

        internal const string PlacementGrid = "grid";
        internal const string PlacementObject = "object";

        private const double PreviewTimeoutSeconds = 10f;

        public static string CacheFolder => Path.Combine(Directory.GetParent(Application.dataPath).FullName, CacheFolderName);

        public static GridMapCatalog Export(string[] folders)
        {
            // it does not wait for AssetPreview, so pendings don't have their own thumbnail but the default icon.
            // nobody calls currently.
            // call it only in batch mode.

            List<PendingPreview> pending = new();
            GridMapCatalog catalog = Collect(folders, pending);

            foreach (PendingPreview pend in pending)
            {
                ThumbnailWriter.SaveIcon(pend);
            }

            WriteCatalog(catalog);

            return catalog;
        }

        public static void BeginExport(string[] folders, Action<GridMapCatalog> OnDone)
        {
            // On assets that don't have sprite, check every frame until AssetPreview being made
            List<PendingPreview> pending = new();

            GridMapCatalog catalog = Collect(folders, pending);

            if (pending.Count == 0)
            {
                WriteCatalog(catalog);

                OnDone?.Invoke(catalog);

                return;
            }

            AssetPreview.SetPreviewTextureCacheSize(Mathf.Max(256, pending.Count + 64));

            double deadline = EditorApplication.timeSinceStartup + PreviewTimeoutSeconds;

            EditorApplication.CallbackFunction tick = null;

            tick = () =>
            {
                for (int i = pending.Count - 1; i >= 0; --i)
                {
                    Texture2D preview = AssetPreview.GetAssetPreview(pending[i].asset);

                    if (preview == null) continue;

                    ThumbnailWriter.SaveTexture(pending[i].entry, preview, new Rect(0, 0, preview.width, preview.height), SourcePreview);

                    pending.RemoveAt(i);
                }

                bool timeout = EditorApplication.timeSinceStartup > deadline;

                if (pending.Count > 0 && !timeout) return;

                foreach (PendingPreview pend in pending)
                {
                    ThumbnailWriter.SaveIcon(pend);
                }

                EditorApplication.update -= tick;

                WriteCatalog(catalog);

                OnDone?.Invoke(catalog);
            };

            EditorApplication.update += tick;
        }

        internal static GridMapCatalog Collect(string[] folders, List<PendingPreview> pendings)
        {
            PrepareFolders();

            List<CatalogEntry> entries = new();

            // sprites with png, aseprite, psd
            foreach (string guid in AssetDatabase.FindAssets("t:Sprite", folders).Distinct())
            {
                AddSprites(guid, entries);
            }

            // textures. not sprites
            // Put it in Catalog but cannot place
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", folders).Distinct())
            {
                AddTexture(guid, entries);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:TileBase", folders).Distinct())
            {
                AddTile(guid, entries, pendings);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", folders).Distinct())
            {
                AddPrefab(guid, entries, pendings);
            }

            GridMapCatalog catalog = new();

            catalog.unityVersion = Application.unityVersion;
            catalog.assets = entries.ToArray();

            return catalog;
        }

        internal static void AddSprites(string guid, List<CatalogEntry> entries)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (IsGenerated(path)) return;

            foreach (Sprite sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.name))
            {
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string _, out long localId);

                CatalogEntry entry = NewEntry(guid, localId, path, sprite.name, "Sprite", PlacementGrid);;

                FillSpriteInfo(entry, sprite);

                ThumbnailWriter.SaveSprite(entry, sprite);

                entries.Add(entry);
            }
        }

        internal static void AddTexture(string guid, List<CatalogEntry> entries)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (IsGenerated(path) || importer == null || importer.textureType == TextureImporterType.Sprite) return;

            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            CatalogEntry entry = NewEntry(guid, 0, path, texture.name, "Texture", "");;

            entry.pixelSize = new int[] { texture.width, texture.height };

            ThumbnailWriter.SaveTexture(entry, texture, new Rect(0, 0, texture.width, texture.height), SourceSprite);

            entries.Add(entry);
        }

        internal static void AddTile(string guid, List<CatalogEntry> entreis, List<PendingPreview> pending)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (IsGenerated(path)) return;

            TileBase tileBase = AssetDatabase.LoadAssetAtPath<TileBase>(path);
            CatalogEntry entry = NewEntry(guid, 0, path, tileBase.name, "Tile", PlacementGrid);

            // Get Actual Sprite From Tilebase (which is not 'Tile' like Rule Tile)
            Sprite sprite = TileSpriteResolver.Resolve(tileBase);

            if (sprite != null)
            {
                FillSpriteInfo(entry, sprite);
                ThumbnailWriter.SaveSprite(entry, sprite);
            }
            else
            {
                pending.Add(new PendingPreview
                {
                    entry = entry,
                    asset = tileBase
                });

            }

            entreis.Add(entry);
        }

        internal static void AddPrefab(string guid, List<CatalogEntry> entreis, List<PendingPreview> pending)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (IsGenerated(path)) return;

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            CatalogEntry entry = NewEntry(guid, 0, path, prefab.name, "Prefab", PlacementObject);

            SpriteRenderer spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);
            Sprite sprite = spriteRenderer != null ? spriteRenderer.sprite : null;

            if (sprite != null)
            {
                FillSpriteInfo(entry, sprite);
                ThumbnailWriter.SaveSprite(entry, sprite);
            }
            else
            {
                pending.Add(new PendingPreview
                {
                    entry = entry,
                    asset = prefab
                });
            }

            entreis.Add(entry);
        }

        public static CatalogEntry NewEntry(string guid, long localId, string path, string name, string type, string placement)
        {
            return new CatalogEntry
            {
                guid = guid,
                localId = localId,
                path = path,
                name = name,
                type = type,
                placement = placement
            };
        }

        public static void FillSpriteInfo(CatalogEntry entry, Sprite sprite)
        {
            entry.pixelsPerUnit = sprite.pixelsPerUnit;
            entry.pixelSize = new int[] { Mathf.RoundToInt(sprite.rect.width), Mathf.RoundToInt(sprite.rect.height) };
            entry.spritePivot = new float[] { sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height };
        }

        public static bool IsGenerated(string path) => path.Contains("_Generated/");

        public static void PrepareFolders()
        {
            string thumbnailFolder = Path.Combine(CacheFolder, ThumbnailFolderName);

            if (Directory.Exists(thumbnailFolder))
            {
                DirectoryInfo dirInfo = new DirectoryInfo(thumbnailFolder);

                if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    dirInfo.Delete();
                }
                else
                {
                    foreach (string file in Directory.GetFiles(thumbnailFolder, "*.png", SearchOption.TopDirectoryOnly))
                    {
                        File.Delete(file);
                    }
                }
            }

            Directory.CreateDirectory(thumbnailFolder);
        }

        public static void WriteCatalog(GridMapCatalog catalog)
        {
            File.WriteAllText(Path.Combine(CacheFolder, CatalogFileName), JsonUtility.ToJson(catalog, true));
        }
    }
}
