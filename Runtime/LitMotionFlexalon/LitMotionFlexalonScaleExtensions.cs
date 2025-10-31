using Flexalon;
using UnityEngine;

namespace LitMotion.Extensions.Flexalon
{
    public static class LitMotionFlexalonScaleExtensions
    {
        /// <summary>
        /// Bind scale motion to <see cref="FlexalonObject.Scale"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonScale<TOptions, TAdapter>(
            this MotionBuilder<Vector3, TOptions, TAdapter> builder,
            FlexalonObject target,
            Axis excludeAxis = Axis.None
        )
            where TOptions : unmanaged, IMotionOptions
            where TAdapter : unmanaged, IMotionAdapter<Vector3, TOptions>
        {
            return builder.Bind(
                target,
                (x, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(
                        (excludeAxis & Axis.X) != 0 ? current.x : x.x,
                        (excludeAxis & Axis.Y) != 0 ? current.y : x.y,
                        (excludeAxis & Axis.Z) != 0 ? current.z : x.z
                    );
                }
            );
        }

        /// <summary>
        /// Bind scale X motion to <see cref="FlexalonObject.Scale.x"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonScaleX<TOptions, TAdapter>(
            this MotionBuilder<float, TOptions, TAdapter> builder,
            FlexalonObject target
        )
            where TOptions : unmanaged, IMotionOptions
            where TAdapter : unmanaged, IMotionAdapter<float, TOptions>
        {
            return builder.Bind(
                target,
                static (x, target) =>
                {
                    Vector3 scale = target.Scale;
                    scale.x = x;
                    target.Scale = scale;
                }
            );
        }

        /// <summary>
        /// Bind scale Y motion to <see cref="FlexalonObject.Scale.y"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonScaleY<TOptions, TAdapter>(
            this MotionBuilder<float, TOptions, TAdapter> builder,
            FlexalonObject target
        )
            where TOptions : unmanaged, IMotionOptions
            where TAdapter : unmanaged, IMotionAdapter<float, TOptions>
        {
            return builder.Bind(
                target,
                static (x, target) =>
                {
                    Vector3 scale = target.Scale;
                    scale.y = x;
                    target.Scale = scale;
                }
            );
        }

        /// <summary>
        /// Bind scale Z motion to <see cref="FlexalonObject.Scale.z"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonScaleZ<TOptions, TAdapter>(
            this MotionBuilder<float, TOptions, TAdapter> builder,
            FlexalonObject target
        )
            where TOptions : unmanaged, IMotionOptions
            where TAdapter : unmanaged, IMotionAdapter<float, TOptions>
        {
            return builder.Bind(
                target,
                static (x, target) =>
                {
                    Vector3 scale = target.Scale;
                    scale.z = x;
                    target.Scale = scale;
                }
            );
        }
    }
}
