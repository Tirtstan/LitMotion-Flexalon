#if LITMOTION_ANIMATION
using System;
using Flexalon;
using LitMotion.Adapters;
using UnityEngine;

namespace LitMotion.Animation.Flexalon
{
    [Serializable]
    public abstract class FlexalonRotationAnimationBase<TOptions, TAdapter>
        : PropertyAnimationComponent<FlexalonObject, Vector3, TOptions, TAdapter>
        where TOptions : unmanaged, IMotionOptions
        where TAdapter : unmanaged, IMotionAdapter<Vector3, TOptions>
    {
        protected override Vector3 GetValue(FlexalonObject target) => target.Rotation.eulerAngles;

        protected override void SetValue(FlexalonObject target, in Vector3 value) =>
            target.Rotation = Quaternion.Euler(value);

        protected override Vector3 GetRelativeValue(in Vector3 startValue, in Vector3 relativeValue) =>
            startValue + relativeValue;
    }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Rotation")]
    public sealed class FlexalonEulerAnglesAnimation
        : FlexalonRotationAnimationBase<NoOptions, Vector3MotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Rotation (Punch)")]
    public sealed class FlexalonEulerAnglesPunchAnimation
        : FlexalonRotationAnimationBase<PunchOptions, Vector3PunchMotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Rotation (Shake)")]
    public sealed class FlexalonEulerAnglesShakeAnimation
        : FlexalonRotationAnimationBase<ShakeOptions, Vector3ShakeMotionAdapter> { }
}
#endif
