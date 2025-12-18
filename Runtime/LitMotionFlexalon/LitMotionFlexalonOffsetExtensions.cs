using Flexalon;
using LitMotion.Adapters;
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

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (all axes).
        /// </summary>
        public static MotionHandle BindToFlexalonOffset(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y + shake.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (X and Y axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetXY(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (X and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetXZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (Y and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetYZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + shake.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetX(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetY(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind shake motion to <see cref="FlexalonObject.Offset"/> (Z axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetZ(
            this MotionBuilder<Vector3, ShakeOptions, Vector3ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y, current.z + shake.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (all axes).
        /// </summary>
        public static MotionHandle BindToFlexalonOffset(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y + punch.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (X and Y axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetXY(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (X and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetXZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (Y and Z axes only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetYZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + punch.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetX(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetY(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind punch motion to <see cref="FlexalonObject.Offset"/> (Z axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetZ(
            this MotionBuilder<Vector3, PunchOptions, Vector3PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y, current.z + punch.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Offset"/> (X and Y axes).
        /// </summary>
        public static MotionHandle BindToFlexalonOffset(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Offset"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetX(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + shake.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 shake motion to <see cref="FlexalonObject.Offset"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetY(
            this MotionBuilder<Vector2, ShakeOptions, Vector2ShakeMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (shake, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + shake.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Offset"/> (X and Y axes).
        /// </summary>
        public static MotionHandle BindToFlexalonOffset(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y + punch.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Offset"/> (X axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetX(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x + punch.x, current.y, current.z);
                }
            );
        }

        /// <summary>
        /// Bind Vector2 punch motion to <see cref="FlexalonObject.Offset"/> (Y axis only).
        /// </summary>
        public static MotionHandle BindToFlexalonOffsetY(
            this MotionBuilder<Vector2, PunchOptions, Vector2PunchMotionAdapter> builder,
            FlexalonObject target
        )
        {
            return builder.Bind(
                target,
                static (punch, target) =>
                {
                    var current = target.Offset;
                    target.Offset = new Vector3(current.x, current.y + punch.y, current.z);
                }
            );
        }
    }
}
