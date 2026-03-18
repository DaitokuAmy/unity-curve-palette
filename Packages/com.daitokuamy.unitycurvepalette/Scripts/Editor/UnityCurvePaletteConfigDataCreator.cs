using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// UnityCurvePaletteConfigData アセット生成メニューを提供する
    /// </summary>
    public static class UnityCurvePaletteConfigDataCreator
    {
        private const string MenuPath = "Tools/Unity Curve Palette/Create Config Data";

        /// <summary>
        /// 設定アセットを新規作成する
        /// </summary>
        [MenuItem(MenuPath)]
        private static void Create()
        {
            if (FindExistingConfig() != null)
            {
                EditorUtility.DisplayDialog(
                    "Create Config Data",
                    "UnityCurvePaletteConfigData already exists.",
                    "OK");
                return;
            }

            string assetPath = "Assets/" + UnityCurvePaletteConfigData.DefaultAssetFileName;
            string directoryPath = Path.GetDirectoryName(assetPath);
            if (!string.IsNullOrEmpty(directoryPath) && !AssetDatabase.IsValidFolder(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            UnityCurvePaletteConfigData asset = ScriptableObject.CreateInstance<UnityCurvePaletteConfigData>();
            AssetDatabase.CreateAsset(asset, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }
        private static UnityCurvePaletteConfigData FindExistingConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:UnityCurvePaletteConfigData");
            if (guids.Length == 0)
            {
                return null;
            }

            string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<UnityCurvePaletteConfigData>(assetPath);
        }
    }
}
