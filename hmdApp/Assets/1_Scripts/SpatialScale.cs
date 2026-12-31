/// <summary>The two spatial scales of the study (between-subjects factor).</summary>
public enum SpatialScale { Table, Room }

/// <summary>
/// Everything that differs between the two spatial scales. The scale is chosen with the
/// <c>Spatial Scale</c> field of <see cref="BlockDataManager"/> in the scene.
/// </summary>
public class ScaleParameters
{
    /// <summary>Radius (m) of the 180-degree arc the objects are placed on.</summary>
    public float ArcRadius;
    /// <summary>Uniform scale applied to the object prefabs.</summary>
    public float ObjectScale;
    /// <summary>Phone-to-object distance (m) below which Proximity opens a description.</summary>
    public float ProximityThreshold;
    /// <summary>Outline width (m) for Color-coding and Highlight.</summary>
    public float OutlineWidth;
    /// <summary>Width (m) of the Line connector.</summary>
    public float LineWidth;

    public static ScaleParameters For(SpatialScale scale)
    {
        switch (scale)
        {
            case SpatialScale.Room:
                // 4 m x 2 m scene.
                return new ScaleParameters
                {
                    ArcRadius = 2f,
                    ObjectScale = 1f,
                    ProximityThreshold = 0.4f,
                    OutlineWidth = 0.01f,
                    LineWidth = 0.02f
                };
            default:
                // 0.5 m x 0.25 m scene. Objects are 1.6 times larger than proportional
                // scaling (0.125) would give, to keep them visible.
                // Outline and line widths follow the object scale (a fifth of the room-scale ones).
                return new ScaleParameters
                {
                    ArcRadius = 0.25f,
                    ObjectScale = 0.2f,
                    ProximityThreshold = 0.1f,
                    OutlineWidth = 0.002f,
                    LineWidth = 0.004f
                };
        }
    }
}
