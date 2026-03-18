using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// UnityCurvePaletteConfigData の専用 Inspector を描画する
    /// </summary>
    [CustomEditor(typeof(UnityCurvePaletteConfigData))]
    public sealed class UnityCurvePaletteConfigDataEditor : UnityEditor.Editor
    {
        private const float CurveNameFieldHeight = 18f;
        private const float PreviewIndicatorWidth = 18f;
        private const float PreviewButtonWidth = 54f;
        private const float MaxPreviewPaddingRatio = 0.499f;
        private const float PreviewPaddingExponent = 10f;
        private const float VerticalSpacing = 4f;
        private const int PreviewSampleCount = 48;

        private SerializedProperty _entriesProperty;
        private ReorderableList _entriesList;
        private Dictionary<string, int> _duplicateCounts;
        private GUIContent _previewIconContent;
        private GUIContent _stopIconContent;

        private void OnEnable()
        {
            _entriesProperty = serializedObject.FindProperty("_entries");
            _entriesList = new ReorderableList(serializedObject, _entriesProperty, true, true, true, true);
            _entriesList.drawHeaderCallback = DrawEntriesHeader;
            _entriesList.drawElementCallback = DrawEntryElement;
            _entriesList.elementHeightCallback = GetElementHeight;
            _entriesList.onAddCallback = AddEntry;
            _previewIconContent = EditorGUIUtility.IconContent("PlayButton");
            _stopIconContent = EditorGUIUtility.IconContent("PauseButton");
        }

        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            UnityCurvePaletteConfigData config = (UnityCurvePaletteConfigData)target;
            Dictionary<string, int> duplicateCounts = config.BuildDuplicateCounts();
            _duplicateCounts = duplicateCounts;

            DrawInspectorHeader();
            EditorGUILayout.Space(8f);
            DrawEntriesList(duplicateCounts);
            EditorGUILayout.Space(8f);
            DrawDuplicateWarnings(duplicateCounts);

            serializedObject.ApplyModifiedProperties();
            CurvePalettePreviewController.RepaintWhilePlaying(Repaint);
        }

        private static void DrawInspectorHeader()
        {
            EditorGUILayout.LabelField("Unity Curve Palette Config", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "AnimationCurve palette entries are managed here. Duplicate names are allowed, but only the first matching entry is offered in Apply From Palette.",
                MessageType.Info);
        }

        private static void DrawDuplicateWarnings(Dictionary<string, int> duplicateCounts)
        {
            StringBuilder builder = new();

            foreach (KeyValuePair<string, int> pair in duplicateCounts)
            {
                if (pair.Value < 2)
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.Append(pair.Key).Append(" x").Append(pair.Value);
            }

            if (builder.Length == 0)
            {
                return;
            }

            EditorGUILayout.HelpBox(
                "Duplicate curve names exist. Only the first matching entry will appear in Apply From Palette.\n\n" + builder,
                MessageType.Warning);
        }

        private void DrawEntriesList(Dictionary<string, int> duplicateCounts)
        {
            if (_entriesProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox("No palette entries yet. Add one to start building the curve palette.", MessageType.None);
            }

            _entriesList.DoLayoutList();
        }

        private void DrawEntriesHeader(Rect rect)
        {
            EditorGUI.LabelField(rect, "Entries");
        }

        private void DrawEntryElement(Rect rect, int index, bool isActive, bool isFocused)
        {
            SerializedProperty entryProperty = _entriesProperty.GetArrayElementAtIndex(index);
            SerializedProperty curveNameProperty = entryProperty.FindPropertyRelative("curveName");
            SerializedProperty curveProperty = entryProperty.FindPropertyRelative("curve");
            string previewKey = "Config:" + entryProperty.propertyPath;

            string curveName = curveNameProperty.stringValue;
            bool isDuplicate = !string.IsNullOrEmpty(curveName) &&
                               _duplicateCounts != null &&
                               _duplicateCounts.TryGetValue(curveName, out int count) &&
                               count > 1;

            Rect headerRect = new(rect.x, rect.y + 2f, rect.width, CurveNameFieldHeight);
            DrawEntryHeader(headerRect, curveNameProperty, previewKey, index);

            Rect curveRect = new(
                rect.x,
                headerRect.yMax + VerticalSpacing,
                rect.width,
                EditorGUIUtility.singleLineHeight * 2.5f);
            DrawCurveWithPreview(curveRect, curveProperty, previewKey);
        }

        private float GetElementHeight(int index)
        {
            SerializedProperty entryProperty = _entriesProperty.GetArrayElementAtIndex(index);
            SerializedProperty curveNameProperty = entryProperty.FindPropertyRelative("curveName");
            string curveName = curveNameProperty.stringValue;

            UnityCurvePaletteConfigData config = (UnityCurvePaletteConfigData)target;
            Dictionary<string, int> duplicateCounts = config.BuildDuplicateCounts();
            bool isDuplicate = !string.IsNullOrEmpty(curveName) &&
                               duplicateCounts.TryGetValue(curveName, out int count) &&
                               count > 1;

            float height = CurveNameFieldHeight +
                           VerticalSpacing +
                           EditorGUIUtility.singleLineHeight * 2.5f +
                           8f;

            return height;
        }

        private void AddEntry(ReorderableList list)
        {
            int index = _entriesProperty.arraySize;
            _entriesProperty.InsertArrayElementAtIndex(index);

            SerializedProperty entryProperty = _entriesProperty.GetArrayElementAtIndex(index);
            entryProperty.FindPropertyRelative("curveName").stringValue = string.Empty;
            entryProperty.FindPropertyRelative("curve").animationCurveValue = AnimationCurve.Linear(0f, 0f, 1f, 1f);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawEntryHeader(Rect rect, SerializedProperty curveNameProperty, string previewKey, int index)
        {
            bool isDuplicate = !string.IsNullOrEmpty(curveNameProperty.stringValue) &&
                               _duplicateCounts != null &&
                               _duplicateCounts.TryGetValue(curveNameProperty.stringValue, out int count) &&
                               count > 1;

            float duplicateBadgeWidth = isDuplicate ? 72f : 0f;
            Rect curveNameRect = new(rect.x, rect.y, rect.width - (PreviewButtonWidth + duplicateBadgeWidth + 10f), rect.height);
            DrawCurveNameField(curveNameRect, curveNameProperty, index);

            if (isDuplicate)
            {
                Rect duplicateRect = new(curveNameRect.xMax + 4f, rect.y, duplicateBadgeWidth, rect.height);
                Color previousColor = GUI.color;
                GUI.color = new Color(1f, 0.85f, 0.2f, 1f);
                EditorGUI.LabelField(duplicateRect, "Duplicate", EditorStyles.miniBoldLabel);
                GUI.color = previousColor;
            }

            Rect previewButtonRect = new(rect.xMax - PreviewButtonWidth, rect.y, PreviewButtonWidth, rect.height);
            GUIContent iconContent = CurvePalettePreviewController.IsPlaying(previewKey)
                ? _stopIconContent
                : _previewIconContent;
            if (GUI.Button(previewButtonRect, iconContent))
            {
                CurvePalettePreviewController.Toggle(previewKey);
            }
        }

        private void DrawCurveWithPreview(Rect rect, SerializedProperty curveProperty, string previewKey)
        {
            Rect curveFieldRect = new(rect.x, rect.y, rect.width - PreviewIndicatorWidth, rect.height);
            Rect indicatorRect = new(curveFieldRect.xMax, rect.y, PreviewIndicatorWidth, rect.height);

            EditorGUI.PropertyField(curveFieldRect, curveProperty, GUIContent.none);

            AnimationCurve curve = curveProperty.animationCurveValue;
            if (curve == null)
            {
                DrawPreviewIndicator(indicatorRect, 0.5f, false);
                return;
            }

            GetPreviewRange(curve, out float minValue, out float maxValue);
            float previewTime = CurvePalettePreviewController.GetNormalizedTime(previewKey);
            float currentValue = curve.Evaluate(previewTime);
            float normalizedValue = GetPreviewPosition(
                currentValue,
                minValue,
                maxValue,
                PreviewPaddingExponent);
            DrawPreviewIndicator(indicatorRect, normalizedValue, CurvePalettePreviewController.IsPlaying(previewKey));
        }

        private static void GetPreviewRange(AnimationCurve curve, out float minValue, out float maxValue)
        {
            minValue = float.PositiveInfinity;
            maxValue = float.NegativeInfinity;

            for (int i = 0; i <= PreviewSampleCount; i++)
            {
                float time = i / (float)PreviewSampleCount;
                float value = curve.Evaluate(time);
                minValue = Mathf.Min(minValue, value);
                maxValue = Mathf.Max(maxValue, value);
            }
        }

        private static float GetPreviewPosition(float value, float minValue, float maxValue, float exponent)
        {
            float range = Mathf.Abs(maxValue - minValue);
            if (range < Mathf.Epsilon)
            {
                return 0.5f;
            }

            float normalizedValue = Mathf.InverseLerp(minValue, maxValue, value);
            if (range > 1f)
            {
                return normalizedValue;
            }

            float paddingRatio = 0.5f * Mathf.Pow(1f - range, exponent);
            paddingRatio = Mathf.Min(paddingRatio, MaxPreviewPaddingRatio);
            return Mathf.Lerp(paddingRatio, 1f - paddingRatio, normalizedValue);
        }

        private static void DrawPreviewIndicator(Rect rect, float normalizedValue, bool isPlaying)
        {
            EditorGUI.DrawRect(rect, new Color(0.17f, 0.17f, 0.17f, 1f));

            Rect innerRect = new(rect.x, rect.y + 1f, rect.width - 1f, rect.height - 2f);
            EditorGUI.DrawRect(innerRect, new Color(0.24f, 0.24f, 0.24f, 1f));

            float y = Mathf.Lerp(rect.yMax, rect.yMin, Mathf.Clamp01(normalizedValue));
            float centerX = innerRect.xMin + 0.5f;
            Vector3[] triangle =
            {
                new Vector3(centerX, y, 0f),
                new Vector3(centerX + 4.5f, y - 5.25f, 0f),
                new Vector3(centerX + 4.5f, y + 5.25f, 0f)
            };

            Handles.BeginGUI();
            Color previousColor = Handles.color;
            Handles.color = isPlaying ? new Color(0.18f, 0.63f, 0.52f, 1f) : new Color(0.72f, 0.72f, 0.72f, 1f);
            Handles.DrawAAConvexPolygon(triangle);
            Handles.color = previousColor;
            Handles.EndGUI();
        }

        private void DrawCurveNameField(Rect rect, SerializedProperty curveNameProperty, int index)
        {
            EditorGUI.BeginChangeCheck();
            string nextValue = EditorGUI.TextField(rect, GUIContent.none, curveNameProperty.stringValue);
            if (EditorGUI.EndChangeCheck())
            {
                curveNameProperty.stringValue = nextValue;
            }
        }
    }
}
