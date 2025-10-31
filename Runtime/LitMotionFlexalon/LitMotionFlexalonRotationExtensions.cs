using Flexalon;
using UnityEngine;

namespace LitMotion.Extensions.Flexalon
{
    public static class LitMotionFlexalonRotationExtensions
    {
        /// <summary>
        /// Bind rotation motion to <see cref="FlexalonObject.Rotation"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonRotation<TOptions, TAdapter>(
            this MotionBuilder<Quaternion, TOptions, TAdapter> builder,
            FlexalonObject target
        )
            where TOptions : unmanaged, IMotionOptions
            where TAdapter : unmanaged, IMotionAdapter<Quaternion, TOptions>
        {
            return builder.Bind(target, static (x, target) => target.Rotation = x);
        }

        /// <summary>
        /// Bind rotation motion to <see cref="FlexalonObject.Rotation.eulerAngles"/> using Euler angles.
        /// </summary>
        public static MotionHandle BindToFlexalonEulerAngles<TOptions, TAdapter>(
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
                    var current = target.Rotation.eulerAngles;
                    target.Rotation = Quaternion.Euler(
                        new Vector3(
                            (excludeAxis & Axis.X) != 0 ? current.x : x.x,
                            (excludeAxis & Axis.Y) != 0 ? current.y : x.y,
                            (excludeAxis & Axis.Z) != 0 ? current.z : x.z
                        )
                    );
                }
            );
        }

        /// <summary>
        /// Bind rotation X motion to <see cref="FlexalonObject.Rotation.eulerAngles.x"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonEulerAnglesX<TOptions, TAdapter>(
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
                    Vector3 rotation = target.Rotation.eulerAngles;
                    rotation.x = x;
                    target.Rotation = Quaternion.Euler(rotation);
                }
            );
        }

        /// <summary>
        /// Bind rotation Y motion to <see cref="FlexalonObject.Rotation.eulerAngles.y"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonEulerAnglesY<TOptions, TAdapter>(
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
                    Vector3 rotation = target.Rotation.eulerAngles;
                    rotation.y = x;
                    target.Rotation = Quaternion.Euler(rotation);
                }
            );
        }

        /// <summary>
        /// Bind rotation Z motion to <see cref="FlexalonObject.Rotation.eulerAngles.z"/>.
        /// </summary>
        public static MotionHandle BindToFlexalonEulerAnglesZ<TOptions, TAdapter>(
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
                    Vector3 rotation = target.Rotation.eulerAngles;
                    rotation.z = x;
                    target.Rotation = Quaternion.Euler(rotation);
                }
            );
        }
    }
}
