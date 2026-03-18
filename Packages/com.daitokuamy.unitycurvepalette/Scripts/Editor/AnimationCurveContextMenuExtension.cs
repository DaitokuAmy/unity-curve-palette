using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor {
    /// <summary>
    /// AnimationCurve のコンテキストメニューへ Unity Curve Palette 操作を追加する
    /// </summary>
    [InitializeOnLoad]
    public static class AnimationCurveContextMenuExtension {
        /// <summary>
        /// コンテキストメニュー拡張を登録する
        /// </summary>
        static AnimationCurveContextMenuExtension() {
            EditorApplication.contextualPropertyMenu -= OnContextualPropertyMenu;
            EditorApplication.contextualPropertyMenu += OnContextualPropertyMenu;
        }

        /// <summary>
        /// AnimationCurve 向けの右クリックメニュー項目を追加する
        /// </summary>
        /// <param name="menu">追加先メニュー</param>
        /// <param name="property">対象プロパティ</param>
        private static void OnContextualPropertyMenu(GenericMenu menu, SerializedProperty property) {
            if (property.propertyType != SerializedPropertyType.AnimationCurve) {
                return;
            }

            var reference =
                new AnimationCurveSerializedPropertyReference(property.serializedObject.targetObject, property.propertyPath);
            var popupRect = BuildPopupRect();

            menu.AddSeparator(string.Empty);
            menu.AddItem(
                new GUIContent("Apply From Palette"),
                false,
                () => ApplyFromPaletteWindow.Show(popupRect, reference));

            menu.AddItem(
                new GUIContent("Save To Palette"),
                false,
                () => SaveToPaletteWindow.Show(popupRect, reference));
        }

        /// <summary>
        /// 補助ウィンドウの初期表示位置を生成する
        /// </summary>
        /// <returns>コンテキストメニュー付近の矩形</returns>
        private static Rect BuildPopupRect() {
            // コンテキストメニューを開いた位置の近くへ Popup を表示する
            var screenPosition = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? new Vector2(200f, 200f));
            return new Rect(screenPosition.x, screenPosition.y, 0f, 0f);
        }
    }
}
