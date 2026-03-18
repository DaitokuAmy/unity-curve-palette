using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// AnimationCurve のコンテキストメニューへ Unity Curve Palette 操作を追加する
    /// </summary>
    [InitializeOnLoad]
    public static class AnimationCurveContextMenuExtension
    {
        static AnimationCurveContextMenuExtension()
        {
            EditorApplication.contextualPropertyMenu -= OnContextualPropertyMenu;
            EditorApplication.contextualPropertyMenu += OnContextualPropertyMenu;
        }

        private static void OnContextualPropertyMenu(GenericMenu menu, SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.AnimationCurve)
            {
                return;
            }

            AnimationCurveSerializedPropertyReference reference =
                new(property.serializedObject.targetObject, property.propertyPath);
            Rect popupRect = BuildPopupRect();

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

        private static Rect BuildPopupRect()
        {
            // コンテキストメニューを開いた位置の近くへ Popup を表示する
            Vector2 screenPosition = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? new Vector2(200f, 200f));
            return new Rect(screenPosition.x, screenPosition.y, 0f, 0f);
        }
    }
}
