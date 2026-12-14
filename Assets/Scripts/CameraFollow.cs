using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.25f;
    // public Vector3 offset = new Vector3(0f, 0f, -10f);
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        if (target == null)
            Debug.LogWarning($"[{name}] CameraFollow: target belum di-assign!");
    }
    
    // LateUpdate is called once per frame after all Update calls
    void LateUpdate()
    {
        if (target == null) return;

        // Keep the camera's z position locked so 2d sprites remain visible
        Vector3 targetPosition = target.position; // + offset;
        targetPosition.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}