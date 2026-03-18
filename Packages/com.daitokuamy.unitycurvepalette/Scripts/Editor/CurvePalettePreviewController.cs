using System;
using System.Collections.Generic;
using UnityEditor;

namespace UnityCurvePalette.Editor
{
    /// <summary>
    /// パレットプレビューの再生状態を管理する
    /// </summary>
    internal static class CurvePalettePreviewController
    {
        private const double PreviewDurationSeconds = 1.25d;

        private static readonly HashSet<string> s_playingKeys = new(StringComparer.Ordinal);
        private static double s_previewStartTime;

        /// <summary>指定キーのプレビューが再生中かを返す</summary>
        public static bool IsPlaying(string key)
        {
            return !string.IsNullOrEmpty(key) && s_playingKeys.Contains(key);
        }

        /// <summary>指定キーのプレビュー再生を切り替える</summary>
        public static void Toggle(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            if (IsPlaying(key))
            {
                Stop(key);
                return;
            }

            if (s_playingKeys.Count == 0)
            {
                s_previewStartTime = EditorApplication.timeSinceStartup;
            }

            s_playingKeys.Add(key);
        }

        /// <summary>指定キーのプレビュー再生を停止する</summary>
        /// <param name="key">停止対象のキー</param>
        public static void Stop(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            s_playingKeys.Remove(key);
        }

        /// <summary>指定キーの共有時間軸を 0 から 1 の範囲で返す</summary>
        /// <param name="key">確認対象のキー</param>
        public static float GetNormalizedTime(string key)
        {
            if (!IsPlaying(key))
            {
                return 0f;
            }

            double elapsed = EditorApplication.timeSinceStartup - s_previewStartTime;
            double loop = elapsed % PreviewDurationSeconds;
            return (float)(loop / PreviewDurationSeconds);
        }

        /// <summary>再生中のみ再描画を要求する</summary>
        /// <param name="repaint">再描画処理</param>
        public static void RepaintWhilePlaying(Action repaint)
        {
            if (s_playingKeys.Count == 0)
            {
                return;
            }

            repaint?.Invoke();
        }
    }
}
