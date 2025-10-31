using UnityEngine;

public class ModelZoom : MonoBehaviour
{
    public AngleVisualizer angleVisualizer;
    public float zoomSpeed = 1f;
    public float minScale = 0.5f;
    public float maxScale = 2f;

    private Transform targetModelRoot;
    private Transform pivot;

    void Start()
    {
        if (angleVisualizer == null)
        {
            Debug.LogError("ModelZoom: assign AngleVisualizer in inspector.");
            enabled = false;
            return;
        }


        targetModelRoot = angleVisualizer.model;


        if (angleVisualizer.modelCenterPivot == null)
            angleVisualizer.CreateModelCenterPivot();

        pivot = angleVisualizer.modelCenterPivot;

        if (pivot == null)
        {
            Debug.LogError("ModelZoom: failed to create/find pivot.");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (pivot == null || targetModelRoot == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            float scaleFactor = 1f + scroll * zoomSpeed;
            Vector3 newLocalScale = pivot.localScale * scaleFactor;

            newLocalScale.x = Mathf.Clamp(newLocalScale.x, minScale, maxScale);
            newLocalScale.y = Mathf.Clamp(newLocalScale.y, minScale, maxScale);
            newLocalScale.z = Mathf.Clamp(newLocalScale.z, minScale, maxScale);

            pivot.localScale = newLocalScale;
        }
    }
}
