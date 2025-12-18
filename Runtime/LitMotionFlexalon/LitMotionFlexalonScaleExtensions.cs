using Flexalon;
using LitMotion.Adapters;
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

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (all axes).
        /// </summary>
        public static MotionHandle BindToFlexalonScale(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y + shake.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (X and Y axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleXY(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (X and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleXZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (Y and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleYZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + shake.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleX(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleY(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Scale"/> (Z axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (all axes).
        /// </summary>
        public static MotionHandle BindToFlexalonScale(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y + punch.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (X and Y axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleXY(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (X and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleXZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (Y and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleYZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + punch.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleX(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleY(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Scale"/> (Z axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Scale"/> (X and Y axes).
        /// </summary>
        public static MotionHandle BindToFlexalonScale(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Scale"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleX(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + shake.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Scale"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleY(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Scale"/> (X and Y axes).
        /// </summary>
        public static MotionHandle BindToFlexalonScale(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Scale"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleX(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x + punch.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Scale"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonScaleY(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Scale;
                    target.Scale = new Vector3(current.x, current.y + punch.y, current.z);
                }
            );
        }
    }
}
