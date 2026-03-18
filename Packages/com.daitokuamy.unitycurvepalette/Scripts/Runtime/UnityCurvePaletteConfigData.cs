using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UnityCurvePalette {
    /// <summary>
    /// Unity Curve Palette の共有設定を保持する ScriptableObject
    /// </summary>
    public sealed class UnityCurvePaletteConfigData : ScriptableObject {
        /// <summary>既定の設定アセット名</summary>
        public const string DefaultAssetFileName = "UnityCurvePaletteConfig.asset";

        /// <summary>
        /// パレット内の 1 件分のカーブ情報
        /// </summary>
        [Serializable]
        public sealed class CurvePaletteEntry {
            [SerializeField] private string _curveName = string.Empty;
            [SerializeField] private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

            /// <summary>カーブ名を返す</summary>
            public string CurveName => _curveName;

            /// <summary>保持中のカーブを返す</summary>
            public AnimationCurve Curve => _curve;

            /// <summary>
            /// シリアライズ用のカーブ名を設定する
            /// </summary>
            /// <param name="curveName">設定するカーブ名</param>
            public void SetCurveName(string curveName) {
                _curveName = curveName ?? string.Empty;
            }

            /// <summary>
            /// シリアライズ用のカーブを設定する
            /// </summary>
            /// <param name="curve">設定するカーブ</param>
            public void SetCurve(AnimationCurve curve) {
                _curve = CloneCurve(curve);
            }
        }

        [SerializeField] private List<CurvePaletteEntry> _entries = new();

        private static UnityCurvePaletteConfigData s_instance;

        /// <summary>保持中のカーブ一覧</summary>
        public IReadOnlyList<CurvePaletteEntry> Entries => _entries;

        /// <summary>
        /// 現在利用する設定アセットを返す
        /// </summary>
        public static UnityCurvePaletteConfigData Instance {
            get {
                if (s_instance != null) {
                    return s_instance;
                }

                s_instance = FindLoadedInstance();
                return s_instance;
            }
        }

        /// <summary>
        /// 指定名に一致するカーブを取得する
        /// </summary>
        /// <param name="curveName">検索対象のカーブ名</param>
        /// <param name="curve">一致した場合に返されるカーブ</param>
        /// <returns>一致するカーブが存在する場合は true</returns>
        public bool TryGetCurve(string curveName, out AnimationCurve curve) {
            if (!string.IsNullOrEmpty(curveName)) {
                for (int i = 0; i < _entries.Count; i++) {
                    var entry = _entries[i];
                    if (entry == null || entry.CurveName != curveName) {
                        continue;
                    }

                    curve = CloneCurve(entry.Curve);
                    return true;
                }
            }

            curve = default;
            return false;
        }

        /// <summary>
        /// 新しいカーブを末尾へ追加する
        /// </summary>
        /// <param name="curveName">登録するカーブ名</param>
        /// <param name="curve">登録するカーブ</param>
        public void AddEntry(string curveName, AnimationCurve curve) {
            var entry = new CurvePaletteEntry();
            entry.SetCurveName(curveName);
            entry.SetCurve(curve);
            _entries.Add(entry);
        }

        /// <summary>
        /// 重複しているカーブ名と件数を返す
        /// </summary>
        /// <returns>カーブ名ごとの出現件数</returns>
        public Dictionary<string, int> BuildDuplicateCounts() {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);

            for (int i = 0; i < _entries.Count; i++) {
                var entry = _entries[i];
                var key = entry?.CurveName ?? string.Empty;

                if (string.IsNullOrEmpty(key)) {
                    continue;
                }

                if (!counts.TryAdd(key, 1)) {
                    counts[key]++;
                }
            }

            return counts;
        }

        /// <summary>
        /// インスタンス参照を更新し、preloadedAssets 登録を確認する
        /// </summary>
        private void Awake() {
            s_instance = this;
            EnsurePreloadedAssetRegistration();
        }

        /// <summary>
        /// インスタンス参照を更新する
        /// </summary>
        private void OnEnable() {
            s_instance = this;
        }

        /// <summary>
        /// インスタンス参照を更新し、preloadedAssets 登録を確認する
        /// </summary>
        private void OnValidate() {
            s_instance = this;
            EnsurePreloadedAssetRegistration();
        }

        /// <summary>
        /// 利用可能な設定アセットを検索する
        /// </summary>
        /// <returns>見つかった設定アセット。存在しない場合は null</returns>
        private static UnityCurvePaletteConfigData FindLoadedInstance() {
            var instances = Resources.FindObjectsOfTypeAll<UnityCurvePaletteConfigData>();
            if (instances.Length > 0) {
                return instances[0];
            }

#if UNITY_EDITOR
            var guids = AssetDatabase.FindAssets("t:UnityCurvePaletteConfigData");
            if (guids.Length > 0) {
                var assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<UnityCurvePaletteConfigData>(assetPath);
            }
#endif

            return null;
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

        /// <summary>
        /// 自身が preloadedAssets に登録されていることを保証する
        /// </summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void EnsurePreloadedAssetRegistration() {
#if UNITY_EDITOR
            // 編集直後の不安定なタイミングでは PlayerSettings を更新しない
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) {
                return;
            }

            var preloadedAssets = PlayerSettings.GetPreloadedAssets();
            for (int i = 0; i < preloadedAssets.Length; i++) {
                if (preloadedAssets[i] == this) {
                    return;
                }
            }

            Array.Resize(ref preloadedAssets, preloadedAssets.Length + 1);
            preloadedAssets[^1] = this;
            PlayerSettings.SetPreloadedAssets(preloadedAssets);
            EditorUtility.SetDirty(this);
#endif
        }
    }
}