using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor {
    /// <summary>
    /// パレットからカーブを選択して適用するウィンドウ
    /// </summary>
    internal sealed class ApplyFromPaletteWindow : EditorWindow {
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
        public static void Show(Rect activatorRect, AnimationCurveSerializedPropertyReference propertyReference) {
            var window = CreateInstance<ApplyFromPaletteWindow>();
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

        /// <summary>
        /// 再生アイコンを初期化する
        /// </summary>
        private void OnEnable() {
            _previewIconContent = EditorGUIUtility.IconContent("PlayButton");
            _stopIconContent = EditorGUIUtility.IconContent("PauseButton");
        }

        /// <summary>
        /// ウィンドウ GUI を描画する
        /// </summary>
        private void OnGUI() {
            EditorGUILayout.LabelField("Apply From Palette", EditorStyles.boldLabel);
            _searchText = EditorGUILayout.TextField("Search", _searchText);
            EditorGUILayout.Space(6f);

            var config = UnityCurvePaletteConfigData.Instance;
            if (config == null) {
                EditorGUILayout.HelpBox("UnityCurvePaletteConfigData is not loaded.", MessageType.Warning);
                return;
            }

            var entries = config.Entries;
            var shownKeys = new Dictionary<string, bool>(StringComparer.Ordinal);
            var visibleEntries = new List<UnityCurvePaletteConfigData.CurvePaletteEntry>();

            for (int i = 0; i < entries.Count; i++) {
                var entry = entries[i];
                if (entry == null || string.IsNullOrEmpty(entry.CurveName)) {
                    continue;
                }

                if (!shownKeys.TryAdd(entry.CurveName, true)) {
                    continue;
                }

                if (!MatchesSearch(entry.CurveName, _searchText)) {
                    continue;
                }

                visibleEntries.Add(entry);
            }

            if (visibleEntries.Count == 0) {
                EditorGUILayout.HelpBox("No palette entries matched the current search.", MessageType.None);
                return;
            }

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            for (int i = 0; i < visibleEntries.Count; i++) {
                DrawEntry(visibleEntries[i]);
                GUILayout.Space(EntryOuterSpacing);
            }

            EditorGUILayout.EndScrollView();

            CurvePalettePreviewController.RepaintWhilePlaying(Repaint);
        }

        /// <summary>
        /// 一覧中の 1 件分を描画する
        /// </summary>
        /// <param name="entry">描画対象エントリ</param>
        private void DrawEntry(UnityCurvePaletteConfigData.CurvePaletteEntry entry) {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            var headerRect = GUILayoutUtility.GetRect(10f, EntryHeaderHeight, GUILayout.ExpandWidth(true));
            DrawEntryHeader(headerRect, entry);

            var curveRect = GUILayoutUtility.GetRect(10f, CurveFieldHeight, GUILayout.ExpandWidth(true));
            DrawCurveWithPreview(curveRect, entry);

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// エントリのヘッダー行を描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="entry">描画対象エントリ</param>
        private void DrawEntryHeader(Rect rect, UnityCurvePaletteConfigData.CurvePaletteEntry entry) {
            var previewButtonRect = new Rect(rect.xMax - PreviewButtonWidth, rect.y, PreviewButtonWidth, rect.height);
            var nameRect = new Rect(rect.x, rect.y, previewButtonRect.xMin - rect.x - 4f, rect.height);
            EditorGUI.SelectableLabel(nameRect, entry.CurveName, EditorStyles.textField);

            var previewIcon = CurvePalettePreviewController.IsPlaying(entry.CurveName)
                ? _stopIconContent
                : _previewIconContent;
            if (GUI.Button(previewButtonRect, previewIcon)) {
                CurvePalettePreviewController.Toggle(entry.CurveName);
            }
        }

        /// <summary>
        /// カーブ欄とプレビューインジケータを描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="entry">描画対象エントリ</param>
        private void DrawCurveWithPreview(Rect rect, UnityCurvePaletteConfigData.CurvePaletteEntry entry) {
            var curveFieldRect = new Rect(rect.x, rect.y, rect.width - PreviewIndicatorWidth, rect.height);
            var indicatorRect = new Rect(curveFieldRect.xMax, rect.y, PreviewIndicatorWidth, rect.height);

            if (HandleApplyClick(curveFieldRect, entry.Curve)) {
                EditorGUI.CurveField(curveFieldRect, GUIContent.none, entry.Curve);
                return;
            }

            EditorGUI.CurveField(curveFieldRect, GUIContent.none, entry.Curve);

            if (entry.Curve == null) {
                DrawPreviewIndicator(indicatorRect, 0.5f, false);
                return;
            }

            GetPreviewRange(entry.Curve, out var minValue, out var maxValue);
            var previewTime = CurvePalettePreviewController.GetNormalizedTime(entry.CurveName);
            var currentValue = entry.Curve.Evaluate(previewTime);
            var normalizedValue = GetPreviewPosition(currentValue, minValue, maxValue, PreviewPaddingExponent);
            DrawPreviewIndicator(indicatorRect, normalizedValue, CurvePalettePreviewController.IsPlaying(entry.CurveName));
        }

        /// <summary>
        /// CurveField のクリック入力を適用操作として処理する
        /// </summary>
        /// <param name="curveFieldRect">カーブ欄の矩形</param>
        /// <param name="curve">適用するカーブ</param>
        /// <returns>適用操作を処理した場合は true</returns>
        private bool HandleApplyClick(Rect curveFieldRect, AnimationCurve curve) {
            var currentEvent = Event.current;
            if (currentEvent.type != EventType.MouseDown ||
                currentEvent.button != 0 ||
                !curveFieldRect.Contains(currentEvent.mousePosition)) {
                return false;
            }

            Apply(curve);
            currentEvent.Use();
            Close();
            return true;
        }

        /// <summary>
        /// 指定カーブを対象プロパティへ反映する
        /// </summary>
        /// <param name="curve">適用するカーブ</param>
        private void Apply(AnimationCurve curve) {
            if (!_propertyReference.TryGetProperty(out SerializedObject serializedObject, out SerializedProperty property)) {
                return;
            }

            property.animationCurveValue = CloneCurve(curve);
            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// 検索条件に一致するかを返す
        /// </summary>
        /// <param name="value">検索対象文字列</param>
        /// <param name="searchText">検索文字列</param>
        /// <returns>一致する場合は true</returns>
        private static bool MatchesSearch(string value, string searchText) {
            return string.IsNullOrEmpty(searchText) ||
                   value.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// プレビュー表示用の最小値と最大値を求める
        /// </summary>
        /// <param name="curve">対象カーブ</param>
        /// <param name="minValue">最小値</param>
        /// <param name="maxValue">最大値</param>
        private static void GetPreviewRange(AnimationCurve curve, out float minValue, out float maxValue) {
            minValue = float.PositiveInfinity;
            maxValue = float.NegativeInfinity;

            for (int i = 0; i <= PreviewSampleCount; i++) {
                var time = i / (float)PreviewSampleCount;
                var value = curve.Evaluate(time);
                minValue = Mathf.Min(minValue, value);
                maxValue = Mathf.Max(maxValue, value);
            }
        }

        /// <summary>
        /// プレビュー矢印の正規化位置を求める
        /// </summary>
        /// <param name="value">現在値</param>
        /// <param name="minValue">最小値</param>
        /// <param name="maxValue">最大値</param>
        /// <param name="exponent">余白補間指数</param>
        /// <returns>0 から 1 の範囲に正規化した位置</returns>
        private static float GetPreviewPosition(float value, float minValue, float maxValue, float exponent) {
            var range = Mathf.Abs(maxValue - minValue);
            if (range < Mathf.Epsilon) {
                return 0.5f;
            }

            var normalizedValue = Mathf.InverseLerp(minValue, maxValue, value);
            if (range > 1f) {
                return normalizedValue;
            }

            var paddingRatio = 0.5f * Mathf.Pow(1f - range, exponent);
            paddingRatio = Mathf.Min(paddingRatio, MaxPreviewPaddingRatio);
            return Mathf.Lerp(paddingRatio, 1f - paddingRatio, normalizedValue);
        }

        /// <summary>
        /// 右端のプレビューインジケータを描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="normalizedValue">0 から 1 の正規化位置</param>
        /// <param name="isPlaying">再生中の場合は true</param>
        private static void DrawPreviewIndicator(Rect rect, float normalizedValue, bool isPlaying) {
            EditorGUI.DrawRect(rect, new Color(0.17f, 0.17f, 0.17f, 1f));

            var innerRect = new Rect(rect.x, rect.y + 1f, rect.width - 1f, rect.height - 2f);
            EditorGUI.DrawRect(innerRect, new Color(0.24f, 0.24f, 0.24f, 1f));

            var y = Mathf.Lerp(rect.yMax, rect.yMin, Mathf.Clamp01(normalizedValue));
            var centerX = innerRect.xMin + 0.5f;
            var triangle = new[] {
                new Vector3(centerX, y, 0f),
                new Vector3(centerX + 4.5f, y - 5.25f, 0f),
                new Vector3(centerX + 4.5f, y + 5.25f, 0f)
            };

            Handles.BeginGUI();
            var previousColor = Handles.color;
            Handles.color = isPlaying ? new Color(0.18f, 0.63f, 0.52f, 1f) : new Color(0.72f, 0.72f, 0.72f, 1f);
            Handles.DrawAAConvexPolygon(triangle);
            Handles.color = previousColor;
            Handles.EndGUI();
        }

        /// <summary>
        /// 参照元カーブを複製する
        /// </summary>
        /// <param name="source">複製元カーブ</param>
        /// <returns>複製済みのカーブ</returns>
        private static AnimationCurve CloneCurve(AnimationCurve source) {
            if (source == null) {
                return AnimationCurve.Linear(0f, 0f, 1f, 1f);
            }

            return new AnimationCurve(source.keys) {
                preWrapMode = source.preWrapMode,
                postWrapMode = source.postWrapMode
            };
        }
    }
}