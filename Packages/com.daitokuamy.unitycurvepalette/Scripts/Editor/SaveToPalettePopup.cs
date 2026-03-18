using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// カーブ名を受け取りパレットへ保存するウィンドウ
    /// </summary>
    internal sealed class SaveToPaletteWindow : EditorWindow
    {
        private const float DefaultWindowWidth = 320f;
        private const float DefaultWindowHeight = 96f;

        private AnimationCurveSerializedPropertyReference _propertyReference;
        private string _curveName = string.Empty;

        /// <summary>
        /// Save To Palette ウィンドウを表示する
        /// </summary>
        /// <param name="activatorRect">初期表示位置の基準矩形</param>
        /// <param name="propertyReference">保存元のプロパティ参照</param>
        public static void Show(Rect activatorRect, AnimationCurveSerializedPropertyReference propertyReference)
        {
            SaveToPaletteWindow window = CreateInstance<SaveToPaletteWindow>();
            window.titleContent = new GUIContent("Save Curve");
            window.minSize = new Vector2(DefaultWindowWidth, DefaultWindowHeight);
            window.maxSize = new Vector2(DefaultWindowWidth, DefaultWindowHeight);
            window.position = new Rect(
                activatorRect.x,
                activatorRect.y,
                DefaultWindowWidth,
                DefaultWindowHeight);
            window._propertyReference = propertyReference;
            window.ShowUtility();
            window.Focus();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Save To Palette", EditorStyles.boldLabel);
            _curveName = EditorGUILayout.TextField("Curve Name", _curveName);
            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Cancel", GUILayout.Width(80f)))
                {
                    Close();
                }

                using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(_curveName)))
                {
                    if (GUILayout.Button("Save", GUILayout.Width(80f)))
                    {
                        Save();
                        Close();
                    }
                }
            }
        }

        private void Save()
        {
            UnityCurvePaletteConfigData config = UnityCurvePaletteConfigData.Instance;
            if (config == null)
            {
                EditorUtility.DisplayDialog(
                    "Save To Palette",
                    "UnityCurvePaletteConfigData is not loaded.",
                    "OK");
                return;
            }

            if (!_propertyReference.TryGetProperty(out SerializedObject _, out SerializedProperty property))
            {
                return;
            }

            Undo.RecordObject(config, "Save Curve To Palette");
            config.AddEntry(_curveName.Trim(), property.animationCurveValue);
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
        }
    }
}
