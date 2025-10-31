# API Documentation

## Available Extensions

### Offset

-   `BindToFlexalonOffset(FlexalonObject, Axis excludeAxis)` - Animate offset with optional axis exclusion
-   `BindToFlexalonOffsetX(FlexalonObject)` - Animate X axis only
-   `BindToFlexalonOffsetY(FlexalonObject)` - Animate Y axis only
-   `BindToFlexalonOffsetZ(FlexalonObject)` - Animate Z axis only

### Rotation

-   `BindToFlexalonRotation(FlexalonObject)` - Quaternion-based rotation
-   `BindToFlexalonEulerAngles(FlexalonObject, Axis excludeAxis)` - Euler angles with optional axis exclusion
-   `BindToFlexalonEulerAnglesX(FlexalonObject)` - Animate X rotation only
-   `BindToFlexalonEulerAnglesY(FlexalonObject)` - Animate Y rotation only
-   `BindToFlexalonEulerAnglesZ(FlexalonObject)` - Animate Z rotation only

### Scale

-   `BindToFlexalonScale(FlexalonObject, Axis excludeAxis)` - Animate scale with optional axis exclusion
-   `BindToFlexalonScaleX(FlexalonObject)` - Animate X scale only
-   `BindToFlexalonScaleY(FlexalonObject)` - Animate Y scale only
-   `BindToFlexalonScaleZ(FlexalonObject)` - Animate Z scale only

## Axis Enum

```csharp
[Flags]
public enum Axis
{
    None = 0,
    X = 1 << 0,
    Y = 1 << 1,
    Z = 1 << 2,
    XY = X | Y,
    XZ = X | Z,
    YZ = Y | Z,
    XYZ = X | Y | Z
}
```

Use bitwise OR (`|`) to combine multiple axes for exclusion.

## Axis Exclusion Examples

### Example 1: Exclude Y and Z axes (animate only X)

```csharp
LMotion.Create(Vector3.zero, new Vector3(100f, 50f, 50f), 1f)
    .BindToFlexalonOffset(flexalonObject, Axis.Y | Axis.Z);
// Result: Only X changes to 100f, Y and Z remain unchanged
```

### Example 2: Exclude X axis (animate Y and Z)

```csharp
LMotion.Create(Vector3.zero, new Vector3(50f, 100f, 100f), 1f)
    .BindToFlexalonScale(flexalonObject, Axis.X);
// Result: X scale remains unchanged, Y and Z scale to 100f
```
