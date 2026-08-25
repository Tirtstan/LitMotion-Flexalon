#if LITMOTION_ANIMATION
using System;
using Flexalon;
using LitMotion.Adapters;
using UnityEngine;

namespace LitMotion.Animation.Flexalon
{
    [Serializable]
    public abstract class FlexalonOffsetAnimationBase<TOptions, TAdapter>
        : PropertyAnimationComponent<FlexalonObject, Vector3, TOptions, TAdapter>
        where TOptions : unmanaged, IMotionOptions
        where TAdapter : unmanaged, IMotionAdapter<Vector3, TOptions>
    {
        protected override Vector3 GetValue(FlexalonObject target) => target.Offset;

        protected override void SetValue(FlexalonObject target, in Vector3 value) => target.Offset = value;

        protected override Vector3 GetRelativeValue(in Vector3 startValue, in Vector3 relativeValue) =>
            startValue + relativeValue;
    }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Offset")]
    public sealed class FlexalonOffsetAnimation : FlexalonOffsetAnimationBase<NoOptions, Vector3MotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Offset (Punch)")]
    public sealed class FlexalonOffsetPunchAnimation
        : FlexalonOffsetAnimationBase<PunchOptions, Vector3PunchMotionAdapter> { }

    [Serializable]
    [LitMotionAnimationComponentMenu("Flexalon/Offset (Shake)")]
    public sealed class FlexalonOffsetShakeAnimation
        : FlexalonOffsetAnimationBase<ShakeOptions, Vector3ShakeMotionAdapter> { }
}
#endif
