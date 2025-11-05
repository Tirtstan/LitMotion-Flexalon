#if LITMOTION_ANIMATION
using LitMotion.Animation;
using UnityEngine;

namespace LitMotion.Adapters
{
    public abstract class QuaternionPropertyAnimationComponent<TObject>
        : PropertyAnimationComponent<TObject, Quaternion, NoOptions, QuaternionMotionAdapter>
        where TObject : Object
    {
        protected sealed override Quaternion GetRelativeValue(in Quaternion startValue, in Quaternion relativeValue)
        {
            return startValue * relativeValue;
        }
    }
}
#endif
