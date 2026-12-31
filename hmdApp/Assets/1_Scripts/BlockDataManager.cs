using System.Collections.Generic;
using UnityEngine;

public struct ObjectTransform
{
    public Vector3 Position;
    public Quaternion Rotation;
}

public struct RootTransform
{
    public Vector3 Position;
    public Vector3 Scale;
}

public class TaskData
{
    public List<List<string>> BlockPrefabNames;
    public RootTransform TaskRootTransform;
    public List<ObjectTransform> PrefabTransforms;
}

/// <summary>
/// Static study design: which objects appear in each block, and where. The six objects of a
/// block are evenly distributed across a flat 180-degree arc in front of the participant;
/// the assignment of objects to arc positions is shuffled at start-up.
/// </summary>
public class BlockDataManager : MonoBehaviour
{
    public static BlockDataManager Instance { get; private set; }

    private const int ObjectCount = 6;
    private const float ArcStartAngleDeg = -90f;
    private const float ArcEndAngleDeg = 90f;

    // The arc starts this far (m) in front of the participant's starting position.
    private const float SceneForwardOffset = 0.4f;
    // The arc lies this many degrees below eye level, measured straight ahead of the
    // participant's starting position to the farthest point of the arc.
    private const float DepressionAngleDeg = 15f;

    [Header("Spatial Scale")]
    [SerializeField] private SpatialScale spatialScale = SpatialScale.Table;

    private Dictionary<StudySettings.Task, TaskData> allTaskData;

    public SpatialScale SpatialScale => spatialScale;
    public ScaleParameters ScaleParameters { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
        {
            Instance = this;
            ScaleParameters = ScaleParameters.For(spatialScale);
            InitializeTaskData();
        }
    }

    public RootTransform GetRootTransformForTask(StudySettings.Task task)
    {
        if (allTaskData.TryGetValue(task, out TaskData data))
            return data.TaskRootTransform;
        return new RootTransform { Position = Vector3.zero, Scale = Vector3.one };
    }

    public List<string> GetPrefabNamesForBlock(StudySettings.Task task, int blockId)
    {
        if (allTaskData.TryGetValue(task, out TaskData data))
        {
            int blockIndex = blockId - 1;
            if (blockIndex >= 0 && blockIndex < data.BlockPrefabNames.Count)
                return data.BlockPrefabNames[blockIndex];
        }
        return null;
    }

    public List<ObjectTransform> GetPrefabTransforms(StudySettings.Task task)
    {
        if (allTaskData.TryGetValue(task, out TaskData data))
            return data.PrefabTransforms;
        return new List<ObjectTransform>();
    }

    private void InitializeTaskData()
    {
        var practiceSet = new List<string> { "DoubleSaddle", "Copperband", "Fusilier", "AngelfishFlagfin", "MoorishIdol", "Mandarinfish" };

        allTaskData = new Dictionary<StudySettings.Task, TaskData>
        {
            {
                StudySettings.Task.main, new TaskData
                {
                    TaskRootTransform = GetSceneRootTransform(),
                    BlockPrefabNames = new List<List<string>>
                    {
                        new List<string> { "OrangeClownfish", "PurpleTang", "FlameAngelfish", "NapoleonWrasse", "Boxfish", "Bannerfish" },
                        new List<string> { "YellowTang", "LinedSurgeon", "AngelfishBlueface", "Threadfin", "BlackDurgon", "SunfishMolaMola" },
                        new List<string> { "ClownTriggerfish", "BlueTang", "AngelfishMagestic", "BanggaiCardinalfish", "ClownfishBlack", "Discus" },
                        new List<string> { "EmperorAngelfish", "RoyalAngelfish", "ScrawledFilefish", "AngelfishMultibarred", "AngelfishQueen", "GobyNemateleotris" },
                    },
                    PrefabTransforms = GenerateArcTransforms()
                }
            },
            {
                StudySettings.Task.practice, new TaskData
                {
                    TaskRootTransform = GetSceneRootTransform(),
                    BlockPrefabNames = new List<List<string>> { practiceSet, practiceSet, practiceSet, practiceSet },
                    PrefabTransforms = GenerateArcTransforms()
                }
            }
        };
    }

    /// <summary>
    /// Where the arc's centre sits relative to the participant's starting position (the
    /// app's world origin, at eye level), and how much the objects are scaled.
    /// </summary>
    private RootTransform GetSceneRootTransform()
    {
        float farthestPoint = SceneForwardOffset + ScaleParameters.ArcRadius;
        float height = -farthestPoint * Mathf.Tan(DepressionAngleDeg * Mathf.Deg2Rad);

        return new RootTransform
        {
            Position = new Vector3(0f, height, SceneForwardOffset),
            Scale = Vector3.one * ScaleParameters.ObjectScale
        };
    }

    /// <summary>Arc positions and orientations, in shuffled order.</summary>
    private List<ObjectTransform> GenerateArcTransforms()
    {
        List<ObjectTransform> transforms = new List<ObjectTransform>();

        for (int i = 0; i < ObjectCount; i++)
        {
            float angleDeg = ArcStartAngleDeg + i * (ArcEndAngleDeg - ArcStartAngleDeg) / (ObjectCount - 1);
            float angleRad = angleDeg * Mathf.Deg2Rad;
            float radius = ScaleParameters.ArcRadius;

            transforms.Add(new ObjectTransform
            {
                Position = new Vector3(radius * Mathf.Sin(angleRad), 0f, radius * Mathf.Cos(angleRad)),
                Rotation = Quaternion.Euler(0, angleDeg + 180f, 0)
            });
        }
        ShuffleList(transforms);

        return transforms;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}
