using System;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [Serializable]
    public struct UiTween
    {
        public UiTweenProperty property;
        public float duration;
        public AnimationCurve curve;
        public float floatTarget;
        public Vector2 vectorTarget;
        public Vector3 vector3Target;
    }
}
