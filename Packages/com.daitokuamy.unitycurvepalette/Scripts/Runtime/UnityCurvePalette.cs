using UnityEngine;

namespace UnityCurvePalette
{
    /// <summary>
    /// Unity Curve Palette から AnimationCurve を取得する API
    /// </summary>
    public static class UnityCurvePalette
    {
        /// <summary>
        /// 指定名のカーブを返す
        /// </summary>
        /// <param name="curveName">取得したいカーブ名</param>
        /// <returns>一致するカーブがない場合は Linear カーブ</returns>
        public static AnimationCurve GetCurve(string curveName)
        {
            UnityCurvePaletteConfigData config = UnityCurvePaletteConfigData.Instance;
            if (config != null && config.TryGetCurve(curveName, out AnimationCurve curve))
            {
                return curve;
            }

            return AnimationCurve.Linear(0f, 0f, 1f, 1f);
        }
    }
}
