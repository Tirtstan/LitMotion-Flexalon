using Flexalon;
using UnityEngine;

namespace LitMotion.Extensions.Flexalon
{
    public static class LitMotionFlexalonOffsetExtensions
    {
        /// <summary>
        /// Bind offset motion to <see cref="FlexalonObject.Offset"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonOffset<TOptions, TAdapter>(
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
                    var current = target.Offset;
                    target.Offset = new Vector3(
                        (excludeAxis & Axis.X) != 0 ? current.x : x.x,
                        (excludeAxis & Axis.Y) != 0 ? current.y : x.y,
                        (excludeAxis & Axis.Z) != 0 ? current.z : x.z
                    );
                }
            );
        }

        /// <summary>
        /// Bind offset X motion to <see cref="FlexalonObject.Offset.x"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetX<TOptions, TAdapter>(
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
                    Vector3 offset = target.Offset;
                    offset.x = x;
                    target.Offset = offset;
                }
            );
        }

        /// <summary>
        /// Bind offset Y motion to <see cref="FlexalonObject.Offset.y"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetY<TOptions, TAdapter>(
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
                    Vector3 offset = target.Offset;
                    offset.y = x;
                    target.Offset = offset;
                }
            );
        }

        /// <summary>
        /// Bind offset Z motion to <see cref="FlexalonObject.Offset.z"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetZ<TOptions, TAdapter>(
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
                    Vector3 offset = target.Offset;
                    offset.z = x;
                    target.Offset = offset;
                }
            );
        }
    }
}
