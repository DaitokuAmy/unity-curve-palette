using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor {
    /// <summary>
    /// Tween プリセットの定義と AnimationCurve 生成処理を提供する
    /// </summary>
    internal static class TweenCurvePresetFactory {
        private const float StartTime = 0.0f;
        private const float MidTime = 0.5f;
        private const float EndTime = 1.0f;
        private const float StartValue = 0.0f;
        private const float MidValue = 0.5f;
        private const float EndValue = 1.0f;
        private const float BackOvershoot = 1.70158f;
        private const int DenseSampleCount = 12;
        private const int BackSampleCount = 16;

        private static readonly IReadOnlyList<TweenCurvePreset> Presets = new[] {
            new TweenCurvePreset("Sine/EaseIn", "Tween/Sine/EaseIn", CreateEaseInSine),
            new TweenCurvePreset("Sine/EaseOut", "Tween/Sine/EaseOut", CreateEaseOutSine),
            new TweenCurvePreset("Sine/EaseInOut", "Tween/Sine/EaseInOut", CreateEaseInOutSine),
            new TweenCurvePreset("Quad/EaseIn", "Tween/Quad/EaseIn", CreateEaseInQuad),
            new TweenCurvePreset("Quad/EaseOut", "Tween/Quad/EaseOut", CreateEaseOutQuad),
            new TweenCurvePreset("Quad/EaseInOut", "Tween/Quad/EaseInOut", CreateEaseInOutQuad),
            new TweenCurvePreset("Cubic/EaseIn", "Tween/Cubic/EaseIn", CreateEaseInCubic),
            new TweenCurvePreset("Cubic/EaseOut", "Tween/Cubic/EaseOut", CreateEaseOutCubic),
            new TweenCurvePreset("Cubic/EaseInOut", "Tween/Cubic/EaseInOut", CreateEaseInOutCubic),
            new TweenCurvePreset("Quart/EaseIn", "Tween/Quart/EaseIn", CreateEaseInQuart),
            new TweenCurvePreset("Quart/EaseOut", "Tween/Quart/EaseOut", CreateEaseOutQuart),
            new TweenCurvePreset("Quart/EaseInOut", "Tween/Quart/EaseInOut", CreateEaseInOutQuart),
            new TweenCurvePreset("Quint/EaseIn", "Tween/Quint/EaseIn", CreateEaseInQuint),
            new TweenCurvePreset("Quint/EaseOut", "Tween/Quint/EaseOut", CreateEaseOutQuint),
            new TweenCurvePreset("Quint/EaseInOut", "Tween/Quint/EaseInOut", CreateEaseInOutQuint),
            new TweenCurvePreset("Expo/EaseIn", "Tween/Expo/EaseIn", CreateEaseInExpo),
            new TweenCurvePreset("Expo/EaseOut", "Tween/Expo/EaseOut", CreateEaseOutExpo),
            new TweenCurvePreset("Expo/EaseInOut", "Tween/Expo/EaseInOut", CreateEaseInOutExpo),
            new TweenCurvePreset("Circ/EaseIn", "Tween/Circ/EaseIn", CreateEaseInCirc),
            new TweenCurvePreset("Circ/EaseOut", "Tween/Circ/EaseOut", CreateEaseOutCirc),
            new TweenCurvePreset("Circ/EaseInOut", "Tween/Circ/EaseInOut", CreateEaseInOutCirc),
            new TweenCurvePreset("Back/EaseIn", "Tween/Back/EaseIn", CreateEaseInBack),
            new TweenCurvePreset("Back/EaseOut", "Tween/Back/EaseOut", CreateEaseOutBack),
            new TweenCurvePreset("Back/EaseInOut", "Tween/Back/EaseInOut", CreateEaseInOutBack),
        };

        /// <summary>
        /// 利用可能な Tween プリセット一覧を返す
        /// </summary>
        public static IReadOnlyList<TweenCurvePreset> GetPresets() {
            return Presets;
        }

        private static AnimationCurve CreateEaseInSine() {
            return CreateTwoKeyEaseIn(1.57f);
        }

        private static AnimationCurve CreateEaseOutSine() {
            return CreateTwoKeyEaseOut(1.57f);
        }

        private static AnimationCurve CreateEaseInOutSine() {
            return CreateThreeKeyEaseInOut(1.57f);
        }

        private static AnimationCurve CreateEaseInQuad() {
            return CreateTwoKeyEaseIn(2.0f);
        }

        private static AnimationCurve CreateEaseOutQuad() {
            return CreateTwoKeyEaseOut(2.0f);
        }

        private static AnimationCurve CreateEaseInOutQuad() {
            return CreateThreeKeyEaseInOut(2.0f);
        }

        private static AnimationCurve CreateEaseInCubic() {
            return CreateTwoKeyEaseIn(3.0f);
        }

        private static AnimationCurve CreateEaseOutCubic() {
            return CreateTwoKeyEaseOut(3.0f);
        }

        private static AnimationCurve CreateEaseInOutCubic() {
            return CreateThreeKeyEaseInOut(3.0f);
        }

        private static AnimationCurve CreateEaseInQuart() {
            return CreateSampledCurve(EvaluateEaseInQuart, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseOutQuart() {
            return CreateSampledCurve(EvaluateEaseOutQuart, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInOutQuart() {
            return CreateSampledCurve(EvaluateEaseInOutQuart, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInQuint() {
            return CreateSampledCurve(EvaluateEaseInQuint, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseOutQuint() {
            return CreateSampledCurve(EvaluateEaseOutQuint, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInOutQuint() {
            return CreateSampledCurve(EvaluateEaseInOutQuint, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInExpo() {
            return CreateSampledCurve(EvaluateEaseInExpo, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseOutExpo() {
            return CreateSampledCurve(EvaluateEaseOutExpo, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInOutExpo() {
            return CreateSampledCurve(EvaluateEaseInOutExpo, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInCirc() {
            return CreateSampledCurve(EvaluateEaseInCirc, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseOutCirc() {
            return CreateSampledCurve(EvaluateEaseOutCirc, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInOutCirc() {
            return CreateSampledCurve(EvaluateEaseInOutCirc, DenseSampleCount);
        }

        private static AnimationCurve CreateEaseInBack() {
            return CreateSampledCurve(EvaluateEaseInBack, BackSampleCount);
        }

        private static AnimationCurve CreateEaseOutBack() {
            return CreateSampledCurve(EvaluateEaseOutBack, BackSampleCount);
        }

        private static AnimationCurve CreateEaseInOutBack() {
            return CreateSampledCurve(EvaluateEaseInOutBack, BackSampleCount);
        }

        private static AnimationCurve CreateTwoKeyEaseIn(float endSlope) {
            var keys = new[] {
                CreateKeyframe(StartTime, StartValue, 0.0f, 0.0f),
                CreateKeyframe(EndTime, EndValue, endSlope, endSlope),
            };
            return new AnimationCurve(keys);
        }

        private static AnimationCurve CreateTwoKeyEaseOut(float startSlope) {
            var keys = new[] {
                CreateKeyframe(StartTime, StartValue, startSlope, startSlope),
                CreateKeyframe(EndTime, EndValue, 0.0f, 0.0f),
            };
            return new AnimationCurve(keys);
        }

        private static AnimationCurve CreateThreeKeyEaseInOut(float midSlope) {
            var keys = new[] {
                CreateKeyframe(StartTime, StartValue, 0.0f, 0.0f),
                CreateKeyframe(MidTime, MidValue, midSlope, midSlope),
                CreateKeyframe(EndTime, EndValue, 0.0f, 0.0f),
            };
            return new AnimationCurve(keys);
        }

        private static AnimationCurve CreateSampledCurve(Func<float, float> evaluator, int sampleCount) {
            var keys = new Keyframe[sampleCount + 1];
            for (int i = 0; i <= sampleCount; i++) {
                var time = i / (float)sampleCount;
                keys[i] = CreateKeyframe(time, evaluator(time), 0.0f, 0.0f);
            }

            var curve = new AnimationCurve(keys);
            for (int i = 0; i < keys.Length; i++) {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
            }

            return curve;
        }

        private static Keyframe CreateKeyframe(float time, float value, float inTangent, float outTangent) {
            var keyframe = new Keyframe(time, value, inTangent, outTangent);
            keyframe.weightedMode = WeightedMode.None;
            return keyframe;
        }

        private static float EvaluateEaseInQuart(float time) {
            return time * time * time * time;
        }

        private static float EvaluateEaseOutQuart(float time) {
            var inverse = 1.0f - time;
            return 1.0f - (inverse * inverse * inverse * inverse);
        }

        private static float EvaluateEaseInOutQuart(float time) {
            if (time < 0.5f) {
                return 8.0f * time * time * time * time;
            }

            var inverse = -2.0f * time + 2.0f;
            return 1.0f - (inverse * inverse * inverse * inverse * 0.5f);
        }

        private static float EvaluateEaseInQuint(float time) {
            return time * time * time * time * time;
        }

        private static float EvaluateEaseOutQuint(float time) {
            var inverse = 1.0f - time;
            return 1.0f - (inverse * inverse * inverse * inverse * inverse);
        }

        private static float EvaluateEaseInOutQuint(float time) {
            if (time < 0.5f) {
                return 16.0f * time * time * time * time * time;
            }

            var inverse = -2.0f * time + 2.0f;
            return 1.0f - (inverse * inverse * inverse * inverse * inverse * 0.5f);
        }

        private static float EvaluateEaseInExpo(float time) {
            if (time <= 0.0f) {
                return 0.0f;
            }

            return Mathf.Pow(2.0f, (10.0f * time) - 10.0f);
        }

        private static float EvaluateEaseOutExpo(float time) {
            if (time >= 1.0f) {
                return 1.0f;
            }

            return 1.0f - Mathf.Pow(2.0f, -10.0f * time);
        }

        private static float EvaluateEaseInOutExpo(float time) {
            if (time <= 0.0f) {
                return 0.0f;
            }

            if (time >= 1.0f) {
                return 1.0f;
            }

            if (time < 0.5f) {
                return Mathf.Pow(2.0f, (20.0f * time) - 10.0f) * 0.5f;
            }

            return (2.0f - Mathf.Pow(2.0f, (-20.0f * time) + 10.0f)) * 0.5f;
        }

        private static float EvaluateEaseInCirc(float time) {
            return 1.0f - Mathf.Sqrt(1.0f - (time * time));
        }

        private static float EvaluateEaseOutCirc(float time) {
            var offset = time - 1.0f;
            return Mathf.Sqrt(1.0f - (offset * offset));
        }

        private static float EvaluateEaseInOutCirc(float time) {
            if (time < 0.5f) {
                return (1.0f - Mathf.Sqrt(1.0f - Mathf.Pow(2.0f * time, 2.0f))) * 0.5f;
            }

            return (Mathf.Sqrt(1.0f - Mathf.Pow((-2.0f * time) + 2.0f, 2.0f)) + 1.0f) * 0.5f;
        }

        private static float EvaluateEaseInBack(float time) {
            var overshoot = BackOvershoot + 1.0f;
            return (overshoot * time * time * time) - (BackOvershoot * time * time);
        }

        private static float EvaluateEaseOutBack(float time) {
            var offset = time - 1.0f;
            var overshoot = BackOvershoot + 1.0f;
            return 1.0f + (overshoot * offset * offset * offset) + (BackOvershoot * offset * offset);
        }

        private static float EvaluateEaseInOutBack(float time) {
            var overshoot = BackOvershoot * 1.525f;
            if (time < 0.5f) {
                var scaledTime = 2.0f * time;
                return (scaledTime * scaledTime * (((overshoot + 1.0f) * scaledTime) - overshoot)) * 0.5f;
            }

            var offset = (2.0f * time) - 2.0f;
            return ((offset * offset * (((overshoot + 1.0f) * offset) + overshoot)) + 2.0f) * 0.5f;
        }

        /// <summary>
        /// Tween プリセット 1 件分の定義を表す
        /// </summary>
        internal sealed class TweenCurvePreset {
            private readonly Func<AnimationCurve> _curveFactory;

            /// <summary>
            /// メニュー表示用のプリセット定義を初期化する
            /// </summary>
            /// <param name="menuPath">メニュー階層</param>
            /// <param name="curveName">保存時のカーブ名</param>
            /// <param name="curveFactory">カーブ生成関数</param>
            public TweenCurvePreset(string menuPath, string curveName, Func<AnimationCurve> curveFactory) {
                MenuPath = menuPath;
                CurveName = curveName;
                _curveFactory = curveFactory;
            }

            /// <summary>メニュー表示用の階層パスを返す</summary>
            public string MenuPath { get; }

            /// <summary>設定アセットへ保存するカーブ名を返す</summary>
            public string CurveName { get; }

            /// <summary>
            /// プリセットカーブを生成する
            /// </summary>
            /// <returns>生成済みのカーブ</returns>
            public AnimationCurve CreateCurve() {
                return _curveFactory();
            }
        }
    }
}
