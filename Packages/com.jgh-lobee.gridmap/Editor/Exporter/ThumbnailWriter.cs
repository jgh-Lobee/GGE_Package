// Writes PNG thumbnails for sprite, textures and preview icon
// 스프라이트, 텍스처, 아이콘을 PNG 썸네일로 작성

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GridMap
{
    internal static class ThumbnailWriter
    {
        public static void SaveSprite(CatalogEntry entry, Sprite sprite)
        {
            Rect rect;

            try
            {
                rect = sprite.textureRect;
            }
            catch (Exception)
            {
                rect = sprite.rect;
            }

            SaveTexture(entry, sprite.texture, rect, CatalogExporter.SourceSprite);
        }

        internal static void SaveIcon(PendingPreview pending)
        {
            Texture2D icon = AssetPreview.GetMiniThumbnail(pending.asset);

            if (icon == null) return;

            SaveTexture(pending.entry, icon, new Rect(0, 0, icon.width, icon.height), CatalogExporter.SourceIcon);
        }

        public static void SaveTexture(CatalogEntry entry, Texture texture, Rect pixelRect, string textureKind)
        {
            string fileName = $"{entry.guid}_{entry.localId}.png";
            string path = Path.Combine(CatalogExporter.CacheFolder, CatalogExporter.ThumbnailFolderName, fileName);

            File.WriteAllBytes(path, CopyToPng(texture, pixelRect));

            entry.thumbnail = $"{CatalogExporter.ThumbnailFolderName}/{fileName}";
            entry.thumbnailSource = textureKind;
        }

        // Read Png after draw texture win RenderTexture
        public static byte[] CopyToPng(Texture texture, Rect pixelRect)
        {
            int width = Mathf.Max(1, Mathf.RoundToInt(pixelRect.width));
            int height = Mathf.Max(1, Mathf.RoundToInt(pixelRect.height));

            RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            RenderTexture previous = RenderTexture.active;

            Vector2 scale = new Vector2(pixelRect.width / texture.width, pixelRect.height / texture.height);
            Vector2 offset = new Vector2(pixelRect.x / texture.width, pixelRect.y / texture.height);

            Graphics.Blit(texture, renderTexture, scale, offset);

            RenderTexture.active = renderTexture;

            Texture2D read = new Texture2D(width, height, TextureFormat.RGBA32, false);

            read.ReadPixels(new Rect(0, 0, width, height), 0, 0);

            read.Apply();

            RenderTexture.active = previous;

            RenderTexture.ReleaseTemporary(renderTexture);

            byte[] png = read.EncodeToPNG();

            UnityEngine.Object.DestroyImmediate(read);

            return png;
        }
    }
}
