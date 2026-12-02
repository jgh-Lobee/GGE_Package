// Import '.gridmap' files as TextAssets
// '.gridmap' 파일을 TextAssets 형태로 가져옴

using System.IO;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace GridMap
{
    [ScriptedImporter(1, "gridmap")]
    public class GridMapImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            string json = File.ReadAllText(ctx.assetPath);
            TextAsset textAsset = new(json);

            ctx.AddObjectToAsset("main", textAsset);
            ctx.SetMainObject(textAsset);
        }
    }
}
