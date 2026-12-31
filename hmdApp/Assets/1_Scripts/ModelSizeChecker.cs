using UnityEngine;

/// <summary>Debugging aid: logs the combined bounding-box size of this object's renderers on start.</summary>
public class ModelSizeChecker : MonoBehaviour
{
    void Start()
    {
        var bounds = GetCombinedBounds(gameObject);
        Debug.Log(gameObject.name + "," + bounds.size);
    }

    Bounds GetCombinedBounds(GameObject obj)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds();

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }
        return bounds;
    }
}
