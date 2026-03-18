using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UnityCurvePalette
{
    /// <summary>
    /// Unity Curve Palette の共有設定を保持する ScriptableObject
    /// </summary>
    public sealed class UnityCurvePaletteConfigData : ScriptableObject
    {
        /// <summary>既定の設定アセット名</summary>
        public const string DefaultAssetFileName = "UnityCurvePaletteConfig.asset";

        /// <summary>
        /// パレット内の 1 件分のカーブ情報
        /// </summary>
        [Serializable]
        public sealed class CurvePaletteEntry
        {
            public string curveName = string.Empty;
            public AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        }

        [SerializeField] private List<CurvePaletteEntry> _entries = new();

        private static UnityCurvePaletteConfigData s_instance;

        /// <summary>保持中のカーブ一覧</summary>
        public IReadOnlyList<CurvePaletteEntry> Entries => _entries;

        /// <summary>
        /// 現在利用する設定アセットを返す
        /// </summary>
        public static UnityCurvePaletteConfigData Instance
        {
            get
            {
                if (s_instance != null)
                {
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
        public bool TryGetCurve(string curveName, out AnimationCurve curve)
        {
            if (!string.IsNullOrEmpty(curveName))
            {
                for (int i = 0; i < _entries.Count; i++)
                {
                    CurvePaletteEntry entry = _entries[i];
                    if (entry == null || entry.curveName != curveName)
                    {
                        continue;
                    }

                    curve = CloneCurve(entry.curve);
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
        public void AddEntry(string curveName, AnimationCurve curve)
        {
            _entries.Add(new CurvePaletteEntry
            {
                curveName = curveName ?? string.Empty,
                curve = CloneCurve(curve)
            });
        }

        /// <summary>
        /// 重複しているカーブ名と件数を返す
        /// </summary>
        /// <returns>カーブ名ごとの出現件数</returns>
        public Dictionary<string, int> BuildDuplicateCounts()
        {
            Dictionary<string, int> counts = new(StringComparer.Ordinal);

            for (int i = 0; i < _entries.Count; i++)
            {
                CurvePaletteEntry entry = _entries[i];
                string key = entry?.curveName ?? string.Empty;

                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }

                if (!counts.TryAdd(key, 1))
                {
                    counts[key]++;
                }
            }

            return counts;
        }

        private void Awake()
        {
            s_instance = this;
            EnsurePreloadedAssetRegistration();
        }

        private void OnEnable()
        {
            s_instance = this;
        }

        private void OnValidate()
        {
            s_instance = this;
            EnsurePreloadedAssetRegistration();
        }

        private static UnityCurvePaletteConfigData FindLoadedInstance()
        {
            UnityCurvePaletteConfigData[] instances = Resources.FindObjectsOfTypeAll<UnityCurvePaletteConfigData>();
            if (instances.Length > 0)
            {
                return instances[0];
            }

#if UNITY_EDITOR
            string[] guids = AssetDatabase.FindAssets("t:UnityCurvePaletteConfigData");
            if (guids.Length > 0)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<UnityCurvePaletteConfigData>(assetPath);
            }
#endif

            return null;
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

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void EnsurePreloadedAssetRegistration()
        {
#if UNITY_EDITOR
            // 編集直後の不安定なタイミングでは PlayerSettings を更新しない
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            UnityEngine.Object[] preloadedAssets = PlayerSettings.GetPreloadedAssets();
            for (int i = 0; i < preloadedAssets.Length; i++)
            {
                if (preloadedAssets[i] == this)
                {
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
