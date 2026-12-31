using UnityEngine;
using Photon.Pun;

/// <summary>
/// Receives the phone's pose relative to the headset (streamed by the desktop app from
/// OptiTrack) and places the virtual phone proxy accordingly, relative to the main camera.
/// </summary>
public class HoloLensRelativeReceiver : MonoBehaviourPun
{
    [Header("Phone Representation")]
    public Transform phoneLogicalPosition;

    [Header("Relative Transform")]
    public bool useRelativeTransform = true;
    public float maxDisplayDistance = 3f;

    [Header("Smoothing")]
    public bool useSmoothing = true;
    public float positionSmoothing = 20f;
    public float rotationSmoothing = 20f;
    public float snapDistance = 0.5f;

    // Tracking is considered lost when no update has arrived for this long.
    private const float TrackingTimeoutSeconds = 2f;

    private Vector3 currentRelativePosition;
    private Quaternion currentRelativeRotation;
    private bool phoneTracked = false;
    private bool hololensTracked = false;
    private float lastUpdateTime;

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private bool hasValidTarget = false;

    [PunRPC]
    void ReceiveRelativeTransform(string jsonData)
    {
        try
        {
            RelativeTransformData data = JsonUtility.FromJson<RelativeTransformData>(jsonData);

            phoneTracked = data.phoneTracked;
            hololensTracked = data.hololensTracked;
            lastUpdateTime = Time.time;

            if (phoneTracked && hololensTracked)
            {
                currentRelativePosition = new Vector3(
                    data.relativePosition[0],
                    data.relativePosition[1],
                    data.relativePosition[2]
                );

                currentRelativeRotation = new Quaternion(
                    data.relativeRotation[0],
                    data.relativeRotation[1],
                    data.relativeRotation[2],
                    data.relativeRotation[3]
                );

                hasValidTarget = true;
                UpdatePhoneVisualization();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to parse relative transform data: {e.Message}");
        }
    }

    void Update()
    {
        if (Time.time - lastUpdateTime > TrackingTimeoutSeconds)
        {
            phoneTracked = false;
            hololensTracked = false;
        }

        if (hasValidTarget && phoneTracked && hololensTracked)
            UpdatePhonePosition();
    }

    void UpdatePhoneVisualization()
    {
        float distance = currentRelativePosition.magnitude;
        bool withinRange = distance <= maxDisplayDistance;

        if (!withinRange) return;

        Transform cameraTransform = Camera.main.transform;
        targetPosition = cameraTransform.TransformPoint(currentRelativePosition);
        targetRotation = cameraTransform.rotation * currentRelativeRotation;
    }

    void UpdatePhonePosition()
    {
        if (!hasValidTarget) return;

        // Smooth small movements; snap when the phone has jumped further than snapDistance.
        float distance = Vector3.Distance(phoneLogicalPosition.position, targetPosition);

        if (useSmoothing && distance < snapDistance)
        {
            phoneLogicalPosition.position = Vector3.Lerp(
                phoneLogicalPosition.position,
                targetPosition,
                positionSmoothing * Time.deltaTime
            );

            phoneLogicalPosition.rotation = Quaternion.Lerp(
                phoneLogicalPosition.rotation,
                targetRotation,
                rotationSmoothing * Time.deltaTime
            );
        }
        else
        {
            phoneLogicalPosition.position = targetPosition;
            phoneLogicalPosition.rotation = targetRotation;
        }
    }

    public Vector3 GetRelativePosition()
    {
        return currentRelativePosition;
    }

    public Quaternion GetRelativeRotation()
    {
        return currentRelativeRotation;
    }

    public bool IsPhoneTracked()
    {
        return phoneTracked;
    }

    public bool IsHoloLensTracked()
    {
        return hololensTracked;
    }

    public float GetDistanceToPhone()
    {
        return currentRelativePosition.magnitude;
    }
}

/// <summary>
/// Payload of the ReceiveRelativeTransform RPC. Must stay identical to the class of the
/// same name in the desktop app (OptitrackRelativeStreamer.cs).
/// </summary>
[System.Serializable]
public class RelativeTransformData
{
    public float[] relativePosition = new float[3];
    public float[] relativeRotation = new float[4];
    public float[] phoneWorldPosition = new float[3];
    public float[] phoneWorldRotation = new float[4];
    public float[] hololensWorldPosition = new float[3];
    public float[] hololensWorldRotation = new float[4];
    public long timestamp;
    public bool phoneTracked;
    public bool hololensTracked;
}
