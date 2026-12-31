using UnityEngine;

/// <summary>
/// Shared study enumerations. The numeric values are sent over the network between the
/// desktop, HMD and phone apps, so the order must stay identical in all three projects.
/// </summary>
public class StudySettings : MonoBehaviour
{
    public enum Task { main, practice };
    public enum Condition { Proximity, Line, Color, Highlight };
}
