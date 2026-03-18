using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace UnityCurvePalette.Editor {
    /// <summary>
    /// UnityCurvePaletteConfigData の専用 Inspector を描画する
    /// </summary>
    [CustomEditor(typeof(UnityCurvePaletteConfigData))]
    public sealed class UnityCurvePaletteConfigDataEditor : UnityEditor.Editor {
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

        /// <summary>
        /// ReorderableList とアイコンを初期化する
        /// </summary>
        private void OnEnable() {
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
        public override void OnInspectorGUI() {
            serializedObject.Update();

            var config = (UnityCurvePaletteConfigData)target;
            var duplicateCounts = config.BuildDuplicateCounts();
            _duplicateCounts = duplicateCounts;

            DrawInspectorHeader();
            EditorGUILayout.Space(8f);
            DrawTweenPresetButton(config);
            EditorGUILayout.Space(8f);
            DrawEntriesList();
            EditorGUILayout.Space(8f);
            DrawDuplicateWarnings(duplicateCounts);

            serializedObject.ApplyModifiedProperties();
            CurvePalettePreviewController.RepaintWhilePlaying(Repaint);
        }

        /// <summary>
        /// Inspector 冒頭の案内表示を描画する
        /// </summary>
        private static void DrawInspectorHeader() {
            EditorGUILayout.LabelField("Unity Curve Palette Config", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "AnimationCurve palette entries are managed here. Duplicate names are allowed, but only the first matching entry is offered in Apply From Palette.",
                MessageType.Info);
        }

        /// <summary>
        /// Tween プリセット追加ボタンを描画する
        /// </summary>
        /// <param name="config">対象設定アセット</param>
        private void DrawTweenPresetButton(UnityCurvePaletteConfigData config) {
            var buttonRect = EditorGUILayout.GetControlRect(false);
            if (!GUI.Button(buttonRect, "Add Tween Preset")) {
                return;
            }

            ShowTweenPresetMenu(buttonRect, config);
        }

        /// <summary>
        /// 重複カーブ名の警告一覧を描画する
        /// </summary>
        /// <param name="duplicateCounts">重複件数辞書</param>
        private static void DrawDuplicateWarnings(Dictionary<string, int> duplicateCounts) {
            var builder = new StringBuilder();

            foreach (var pair in duplicateCounts) {
                if (pair.Value < 2) {
                    continue;
                }

                if (builder.Length > 0) {
                    builder.AppendLine();
                }

                builder.Append(pair.Key).Append(" x").Append(pair.Value);
            }

            if (builder.Length == 0) {
                return;
            }

            EditorGUILayout.HelpBox(
                "Duplicate curve names exist. Only the first matching entry will appear in Apply From Palette.\n\n" + builder,
                MessageType.Warning);
        }

        /// <summary>
        /// エントリ一覧を描画する
        /// </summary>
        private void DrawEntriesList() {
            if (_entriesProperty.arraySize == 0) {
                EditorGUILayout.HelpBox("No palette entries yet. Add one to start building the curve palette.", MessageType.None);
            }

            _entriesList.DoLayoutList();
        }

        /// <summary>
        /// ReorderableList のヘッダーを描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        private void DrawEntriesHeader(Rect rect) {
            EditorGUI.LabelField(rect, "Entries");
        }

        /// <summary>
        /// ReorderableList の各要素を描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="index">要素インデックス</param>
        /// <param name="isActive">選択中の場合は true</param>
        /// <param name="isFocused">フォーカス中の場合は true</param>
        private void DrawEntryElement(Rect rect, int index, bool isActive, bool isFocused) {
            var entryProperty = _entriesProperty.GetArrayElementAtIndex(index);
            var curveNameProperty = entryProperty.FindPropertyRelative("_curveName");
            var curveProperty = entryProperty.FindPropertyRelative("_curve");
            var previewKey = "Config:" + entryProperty.propertyPath;

            var headerRect = new Rect(rect.x, rect.y + 2f, rect.width, CurveNameFieldHeight);
            DrawEntryHeader(headerRect, curveNameProperty, previewKey);

            var curveRect = new Rect(
                rect.x,
                headerRect.yMax + VerticalSpacing,
                rect.width,
                EditorGUIUtility.singleLineHeight * 2.5f);
            DrawCurveWithPreview(curveRect, curveProperty, previewKey);
        }

        /// <summary>
        /// 各要素の高さを返す
        /// </summary>
        /// <param name="index">要素インデックス</param>
        /// <returns>描画高さ</returns>
        private float GetElementHeight(int index) {
            var height = CurveNameFieldHeight +
                         VerticalSpacing +
                         EditorGUIUtility.singleLineHeight * 2.5f +
                         8f;

            return height;
        }

        /// <summary>
        /// 新しいエントリを追加する
        /// </summary>
        private void AddEntry(ReorderableList list) {
            var index = _entriesProperty.arraySize;
            _entriesProperty.InsertArrayElementAtIndex(index);

            var entryProperty = _entriesProperty.GetArrayElementAtIndex(index);
            entryProperty.FindPropertyRelative("_curveName").stringValue = string.Empty;
            entryProperty.FindPropertyRelative("_curve").animationCurveValue = AnimationCurve.Linear(0f, 0f, 1f, 1f);

            serializedObject.ApplyModifiedProperties();
            SelectEntry(index);
        }

        /// <summary>
        /// エントリのヘッダー行を描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="curveNameProperty">カーブ名プロパティ</param>
        /// <param name="previewKey">プレビューキー</param>
        private void DrawEntryHeader(Rect rect, SerializedProperty curveNameProperty, string previewKey) {
            var isDuplicate = !string.IsNullOrEmpty(curveNameProperty.stringValue) &&
                               _duplicateCounts != null &&
                               _duplicateCounts.TryGetValue(curveNameProperty.stringValue, out var count) &&
                               count > 1;

            var duplicateBadgeWidth = isDuplicate ? 72f : 0f;
            var curveNameRect = new Rect(rect.x, rect.y, rect.width - (PreviewButtonWidth + duplicateBadgeWidth + 10f), rect.height);
            DrawCurveNameField(curveNameRect, curveNameProperty);

            if (isDuplicate) {
                var duplicateRect = new Rect(curveNameRect.xMax + 4f, rect.y, duplicateBadgeWidth, rect.height);
                var previousColor = GUI.color;
                GUI.color = new Color(1f, 0.85f, 0.2f, 1f);
                EditorGUI.LabelField(duplicateRect, "Duplicate", EditorStyles.miniBoldLabel);
                GUI.color = previousColor;
            }

            var previewButtonRect = new Rect(rect.xMax - PreviewButtonWidth, rect.y, PreviewButtonWidth, rect.height);
            var iconContent = CurvePalettePreviewController.IsPlaying(previewKey)
                ? _stopIconContent
                : _previewIconContent;
            if (GUI.Button(previewButtonRect, iconContent)) {
                CurvePalettePreviewController.Toggle(previewKey);
            }
        }

        /// <summary>
        /// CurveField とプレビューインジケータを描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="curveProperty">カーブプロパティ</param>
        /// <param name="previewKey">プレビューキー</param>
        private void DrawCurveWithPreview(Rect rect, SerializedProperty curveProperty, string previewKey) {
            var curveFieldRect = new Rect(rect.x, rect.y, rect.width - PreviewIndicatorWidth, rect.height);
            var indicatorRect = new Rect(curveFieldRect.xMax, rect.y, PreviewIndicatorWidth, rect.height);

            EditorGUI.PropertyField(curveFieldRect, curveProperty, GUIContent.none);

            var curve = curveProperty.animationCurveValue;
            if (curve == null) {
                DrawPreviewIndicator(indicatorRect, 0.5f, false);
                return;
            }

            GetPreviewRange(curve, out float minValue, out float maxValue);
            var previewTime = CurvePalettePreviewController.GetNormalizedTime(previewKey);
            var currentValue = curve.Evaluate(previewTime);
            var normalizedValue = GetPreviewPosition(
                currentValue,
                minValue,
                maxValue,
                PreviewPaddingExponent);
            DrawPreviewIndicator(indicatorRect, normalizedValue, CurvePalettePreviewController.IsPlaying(previewKey));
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
        /// カーブ名入力欄を描画する
        /// </summary>
        /// <param name="rect">描画領域</param>
        /// <param name="curveNameProperty">カーブ名プロパティ</param>
        private void DrawCurveNameField(Rect rect, SerializedProperty curveNameProperty) {
            EditorGUI.BeginChangeCheck();
            var nextValue = EditorGUI.TextField(rect, GUIContent.none, curveNameProperty.stringValue);
            if (EditorGUI.EndChangeCheck()) {
                curveNameProperty.stringValue = nextValue;
            }
        }

        /// <summary>
        /// Tween プリセット選択メニューを表示する
        /// </summary>
        /// <param name="buttonRect">表示基準矩形</param>
        /// <param name="config">対象設定アセット</param>
        private void ShowTweenPresetMenu(Rect buttonRect, UnityCurvePaletteConfigData config) {
            var menu = new GenericMenu();
            var presets = TweenCurvePresetFactory.GetPresets();

            for (int i = 0; i < presets.Count; i++) {
                var preset = presets[i];
                menu.AddItem(
                    new GUIContent(preset.MenuPath),
                    false,
                    () => AddTweenPreset(config, preset));
            }

            menu.DropDown(buttonRect);
        }

        /// <summary>
        /// 選択した Tween プリセットを設定アセットへ追加する
        /// </summary>
        /// <param name="config">対象設定アセット</param>
        /// <param name="preset">追加するプリセット</param>
        private void AddTweenPreset(UnityCurvePaletteConfigData config, TweenCurvePresetFactory.TweenCurvePreset preset) {
            var addedIndex = _entriesProperty.arraySize;
            Undo.RecordObject(config, "Add Tween Preset");
            config.AddEntry(preset.CurveName, preset.CreateCurve());
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            serializedObject.Update();
            SelectEntry(addedIndex);
            Repaint();
        }

        /// <summary>
        /// 指定インデックスのエントリを選択状態にする
        /// </summary>
        /// <param name="index">選択する要素インデックス</param>
        private void SelectEntry(int index) {
            if (_entriesList == null) {
                return;
            }

            _entriesList.index = index;
        }
    }
}
