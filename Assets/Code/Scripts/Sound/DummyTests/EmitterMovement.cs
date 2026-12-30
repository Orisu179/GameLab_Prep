using UnityEngine;
using UnityEngine.InputSystem;

public class EmitterMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform listener;
    [SerializeField] private Transform groundPlane;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private float reachThreshold = 0.1f;

    [Header("Camera Viewport Bounds")]
    [SerializeField, Range(0f, 0.45f)] private float viewportPadding = 0.1f;
    [SerializeField, Min(0.1f)] private float minDistance = 2f;
    [SerializeField, Min(0.1f)] private float maxDistance = 15f;

    [Header("Height Above Plane")]
    [SerializeField, Min(0.01f)] private float minY = 0.25f;
    [SerializeField, Min(0.01f)] private float maxY = 5f;

    [SerializeField] private AK.Wwise.Event testAttenuationEvent;

    private Camera targetCamera;
    private Vector3 targetPosition;

    private float PlaneY => groundPlane != null ? groundPlane.position.y : 0f;
    private float MinWorldY => PlaneY + Mathf.Max(0.01f, minY);
    private float MaxWorldY => Mathf.Max(MinWorldY, PlaneY + maxY);
    private float MinDepth => targetCamera != null ? Mathf.Max(targetCamera.nearClipPlane + 0.5f, minDistance) : minDistance;
    private float MaxDepth => Mathf.Max(MinDepth, maxDistance);
    

    private void Start()
    {
        if (listener != null)
        {
            targetCamera = listener.GetComponent<Camera>();
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
            if (listener == null && targetCamera != null)
            {
                listener = targetCamera.transform;
            }
        }

        // Ensure the emitter starts inside the camera viewport and above the ground plane.
        transform.position = ClampToViewportAndPlane(transform.position);
        PickNextTarget();
        testAttenuationEvent.Post(gameObject);
    }

    private void Update()
    {
        Vector3 next = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.position = ClampToViewportAndPlane(next);

        if (Vector3.Distance(transform.position, targetPosition) <= reachThreshold)
        {
            PickNextTarget();
        }

        if (Keyboard.current == null)
        {
            return;
        } else if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            testAttenuationEvent.Stop(gameObject);
        }
    }

    private void PickNextTarget()
    {
        if (targetCamera == null)
        {
            targetPosition = new Vector3(
                Random.Range(-maxDistance, maxDistance),
                Random.Range(MinWorldY, MaxWorldY),
                Random.Range(minDistance, maxDistance)
            );
            return;
        }

        float minVp = viewportPadding;
        float maxVp = 1f - viewportPadding;

        for (int i = 0; i < 20; i++)
        {
            float vx = Random.Range(minVp, maxVp);
            float vy = Random.Range(minVp, maxVp);
            float depth = Random.Range(MinDepth, MaxDepth);
            Vector3 candidate = targetCamera.ViewportToWorldPoint(new Vector3(vx, vy, depth));

            if (candidate.y >= MinWorldY && candidate.y <= MaxWorldY)
            {
                targetPosition = candidate;
                return;
            }
        }

        // Fallback if camera orientation makes the height band hard to hit directly.
        Vector3 fallback = targetCamera.ViewportToWorldPoint(new Vector3(
            Random.Range(minVp, maxVp),
            Random.Range(minVp, maxVp),
            Random.Range(MinDepth, MaxDepth)
        ));
        fallback.y = Mathf.Clamp(fallback.y, MinWorldY, MaxWorldY);
        targetPosition = ClampToViewportAndPlane(fallback);

    }

    private Vector3 ClampToViewportAndPlane(Vector3 worldPos)
    {
        if (targetCamera != null)
        {
            Vector3 vp = targetCamera.WorldToViewportPoint(worldPos);
            vp.x = Mathf.Clamp(vp.x, viewportPadding, 1f - viewportPadding);
            vp.y = Mathf.Clamp(vp.y, viewportPadding, 1f - viewportPadding);
            vp.z = Mathf.Clamp(vp.z, MinDepth, MaxDepth);
            worldPos = targetCamera.ViewportToWorldPoint(vp);
        }

        worldPos.y = Mathf.Max(worldPos.y, MinWorldY);
        return worldPos;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, targetPosition);
        Gizmos.DrawSphere(targetPosition, 0.15f);
    }
}
