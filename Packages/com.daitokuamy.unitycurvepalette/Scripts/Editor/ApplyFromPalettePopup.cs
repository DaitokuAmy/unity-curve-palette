using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// パレットからカーブを選択して適用するウィンドウ
    /// </summary>
    internal sealed class ApplyFromPaletteWindow : EditorWindow
    {
        private const float EntryHeaderHeight = 18f;
        private const float CurveFieldHeight = 38f;
        private const float EntryOuterSpacing = 6f;
        private const float PreviewIndicatorWidth = 18f;
        private const float PreviewButtonWidth = 54f;
        private const float MaxPreviewPaddingRatio = 0.499f;
        private const float PreviewPaddingExponent = 10f;
        private const int PreviewSampleCount = 48;
        private const float DefaultWindowWidth = 460f;
        private const float DefaultWindowHeight = 420f;

        private AnimationCurveSerializedPropertyReference _propertyReference;
        private Vector2 _scrollPosition;
        private string _searchText = string.Empty;
        private GUIContent _previewIconContent;
        private GUIContent _stopIconContent;

        /// <summary>
        /// Apply From Palette ウィンドウを表示する
        /// </summary>
        /// <param name="activatorRect">初期表示位置の基準矩形</param>
        /// <param name="propertyReference">適用先のプロパティ参照</param>
        public static void Show(Rect activatorRect, AnimationCurveSerializedPropertyReference propertyReference)
        {
            ApplyFromPaletteWindow window = CreateInstance<ApplyFromPaletteWindow>();
            window.titleContent = new GUIContent("Apply Curve");
            window.minSize = new Vector2(DefaultWindowWidth, 300f);
            window.position = new Rect(
                activatorRect.x,
                activatorRect.y,
                DefaultWindowWidth,
                DefaultWindowHeight);
            window._propertyReference = propertyReference;
            window.ShowUtility();
            window.Focus();
        }

        private void OnEnable()
        {
            _previewIconContent = EditorGUIUtility.IconContent("PlayButton");
            _stopIconContent = EditorGUIUtility.IconContent("PauseButton");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Apply From Palette", EditorStyles.boldLabel);
            _searchText = EditorGUILayout.TextField("Search", _searchText);
            EditorGUILayout.Space(6f);

            UnityCurvePaletteConfigData config = UnityCurvePaletteConfigData.Instance;
            if (config == null)
            {
                EditorGUILayout.HelpBox("UnityCurvePaletteConfigData is not loaded.", MessageType.Warning);
                return;
            }

            IReadOnlyList<UnityCurvePaletteConfigData.CurvePaletteEntry> entries = config.Entries;
            Dictionary<string, bool> shownKeys = new(StringComparer.Ordinal);
            List<UnityCurvePaletteConfigData.CurvePaletteEntry> visibleEntries = new();

            for (int i = 0; i < entries.Count; i++)
            {
                UnityCurvePaletteConfigData.CurvePaletteEntry entry = entries[i];
                if (entry == null || string.IsNullOrEmpty(entry.curveName))
                {
                    continue;
                }

                if (!shownKeys.TryAdd(entry.curveName, true))
                {
                    continue;
                }

                if (!MatchesSearch(entry.curveName, _searchText))
                {
                    continue;
                }

                visibleEntries.Add(entry);
            }

            if (visibleEntries.Count == 0)
            {
                EditorGUILayout.HelpBox("No palette entries matched the current search.", MessageType.None);
                return;
            }

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            for (int i = 0; i < visibleEntries.Count; i++)
            {
                DrawEntry(visibleEntries[i]);
                GUILayout.Space(EntryOuterSpacing);
            }

            EditorGUILayout.EndScrollView();

            CurvePalettePreviewController.RepaintWhilePlaying(Repaint);
        }

        private void DrawEntry(UnityCurvePaletteConfigData.CurvePaletteEntry entry)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            Rect headerRect = GUILayoutUtility.GetRect(10f, EntryHeaderHeight, GUILayout.ExpandWidth(true));
            DrawEntryHeader(headerRect, entry);

            Rect curveRect = GUILayoutUtility.GetRect(10f, CurveFieldHeight, GUILayout.ExpandWidth(true));
            DrawCurveWithPreview(curveRect, entry);

            EditorGUILayout.EndVertical();
        }

        private void DrawEntryHeader(Rect rect, UnityCurvePaletteConfigData.CurvePaletteEntry entry)
        {
            Rect previewButtonRect = new(rect.xMax - PreviewButtonWidth, rect.y, PreviewButtonWidth, rect.height);
            Rect nameRect = new(rect.x, rect.y, previewButtonRect.xMin - rect.x - 4f, rect.height);
            EditorGUI.SelectableLabel(nameRect, entry.curveName, EditorStyles.textField);

            GUIContent previewIcon = CurvePalettePreviewController.IsPlaying(entry.curveName)
                ? _stopIconContent
                : _previewIconContent;
            if (GUI.Button(previewButtonRect, previewIcon))
            {
                CurvePalettePreviewController.Toggle(entry.curveName);
            }

        }

        private void DrawCurveWithPreview(Rect rect, UnityCurvePaletteConfigData.CurvePaletteEntry entry)
        {
            Rect curveFieldRect = new(rect.x, rect.y, rect.width - PreviewIndicatorWidth, rect.height);
            Rect indicatorRect = new(curveFieldRect.xMax, rect.y, PreviewIndicatorWidth, rect.height);

            if (HandleApplyClick(curveFieldRect, entry.curve))
            {
                EditorGUI.CurveField(curveFieldRect, GUIContent.none, entry.curve);
                return;
            }

            EditorGUI.CurveField(curveFieldRect, GUIContent.none, entry.curve);

            if (entry.curve == null)
            {
                DrawPreviewIndicator(indicatorRect, 0.5f, false);
                return;
            }

            GetPreviewRange(entry.curve, out float minValue, out float maxValue);
            float previewTime = CurvePalettePreviewController.GetNormalizedTime(entry.curveName);
            float currentValue = entry.curve.Evaluate(previewTime);
            float normalizedValue = GetPreviewPosition(currentValue, minValue, maxValue, PreviewPaddingExponent);
            DrawPreviewIndicator(indicatorRect, normalizedValue, CurvePalettePreviewController.IsPlaying(entry.curveName));
        }

        private bool HandleApplyClick(Rect curveFieldRect, AnimationCurve curve)
        {
            Event currentEvent = Event.current;
            if (currentEvent.type != EventType.MouseDown ||
                currentEvent.button != 0 ||
                !curveFieldRect.Contains(currentEvent.mousePosition))
            {
                return false;
            }

            Apply(curve);
            currentEvent.Use();
            Close();
            return true;
        }

        private void Apply(AnimationCurve curve)
        {
            if (!_propertyReference.TryGetProperty(out SerializedObject serializedObject, out SerializedProperty property))
            {
                return;
            }

            property.animationCurveValue = CloneCurve(curve);
            serializedObject.ApplyModifiedProperties();
        }

        private static bool MatchesSearch(string value, string searchText)
        {
            return string.IsNullOrEmpty(searchText) ||
                   value.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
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

        private static AnimationCurve CloneCurve(AnimationCurve source)
        {
            if (source == null)
            {
                return AnimationCurve.Linear(0f, 0f, 1f, 1f);
            }

            return new AnimationCurve(source.keys)
            {
                preWrapMode = source.preWrapMode,
                postWrapMode = source.postWrapMode
            };
        }
    }
}
