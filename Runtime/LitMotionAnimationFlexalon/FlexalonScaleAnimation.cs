#if LITMOTION_ANIMATION
using System;
using Flexalon;
using LitMotion.Adapters;
using UnityEngine;

namespace LitMotion.Animation.Flexalon
{
    [Serializable]
    public abstract class FlexalonScaleAnimationBase<TOptions, TAdapter>
        : PropertyAnimationComponent<FlexalonObject, Vector3, TOptions, TAdapter>
        where TOptions : unmanaged, IMotionOptions
        where TAdapter : unmanaged, IMotionAdapter<Vector3, TOptions>
    {
        protected override Vector3 GetValue(FlexalonObject target) => target.Scale;

        protected override void SetValue(FlexalonObject target, in Vector3 value) => target.Scale = value;

        protected override Vector3 GetRelativeValue(in Vector3 startValue, in Vector3 relativeValue) =>
            startValue + relativeValue;
    }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Scale")]
    public sealed class FlexalonScaleAnimation : FlexalonScaleAnimationBase<NoOptions, Vector3MotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Scale (Punch)")]
    public sealed class FlexalonScalePunchAnimation
        : FlexalonScaleAnimationBase<PunchOptions, Vector3PunchMotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Scale (Shake)")]
    public sealed class FlexalonScaleShakeAnimation
        : FlexalonScaleAnimationBase<ShakeOptions, Vector3ShakeMotionAdapter> { }
}
#endif
