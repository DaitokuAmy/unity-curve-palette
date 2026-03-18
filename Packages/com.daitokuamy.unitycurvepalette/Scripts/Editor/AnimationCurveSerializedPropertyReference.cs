using UnityEditor;
using UnityEngine;

namespace UnityCurvePalette.Editor {
    /// <summary>
    /// Popup から再取得できる形で AnimationCurve の SerializedProperty 情報を保持する
    /// </summary>
    internal sealed class AnimationCurveSerializedPropertyReference {
        private readonly Object _targetObject;
        private readonly string _propertyPath;

        /// <summary>
        /// SerializedProperty を再取得するための参照情報を初期化する
        /// </summary>
        /// <param name="targetObject">所有オブジェクト</param>
        /// <param name="propertyPath">プロパティパス</param>
        public AnimationCurveSerializedPropertyReference(Object targetObject, string propertyPath) {
            _targetObject = targetObject;
            _propertyPath = propertyPath;
        }

        /// <summary>
        /// 保持中の参照から SerializedProperty を再取得する
        /// </summary>
        /// <param name="serializedObject">再生成された SerializedObject</param>
        /// <param name="property">再取得された AnimationCurve プロパティ</param>
        /// <returns>再取得に成功した場合は true</returns>
        public bool TryGetProperty(out SerializedObject serializedObject, out SerializedProperty property) {
            serializedObject = null;
            property = null;

            if (_targetObject == null || string.IsNullOrEmpty(_propertyPath)) {
                return false;
            }

            serializedObject = new SerializedObject(_targetObject);
            property = serializedObject.FindProperty(_propertyPath);
            return property != null && property.propertyType == SerializedPropertyType.AnimationCurve;
        }
    }
}