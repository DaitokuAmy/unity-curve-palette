using System;
using UnityEngine;

/// <summary>
/// サンプルコード
/// </summary>
public class Sample : MonoBehaviour {
    [Serializable]
    private sealed class Test {
        public AnimationCurve curve;
        public float value;
    }
    
    [SerializeField]
    private AnimationCurve _testCurve;

    [SerializeField]
    private Test _test;
}