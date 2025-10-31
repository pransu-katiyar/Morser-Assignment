using UnityEngine;

public class DynamicPivotTool : MonoBehaviour
{
    [Header("References (assign in Inspector)")]
    public Transform pivotParent;
    public Transform targetModel;
    public GameObject pivotMarkerPrefab;

    private Camera cam;
    private bool isDragging = false;
    private Vector3 lastMousePos;
    private GameObject currentMarker;


    private Vector3 originalPivotPos;
    private Quaternion originalPivotRot;
    private Vector3 originalPivotScale;

    private Vector3 originalModelPos;
    private Quaternion originalModelRot;
    private Vector3 originalModelScale;
    private Transform originalParent;

    void Start()
    {
        cam = Camera.main;
        ValidateSetup();

        if (pivotParent != null)
        {
            originalPivotPos = pivotParent.position;
            originalPivotRot = pivotParent.rotation;
            originalPivotScale = pivotParent.localScale;
        }

        if (targetModel != null)
        {
            originalParent = targetModel.parent;
            originalModelPos = targetModel.position;
            originalModelRot = targetModel.rotation;
            originalModelScale = targetModel.localScale;
        }
    }

    void ValidateSetup()
    {
        if (cam == null) Debug.LogError("[DynamicPivotTool] No Main Camera found.");
        if (pivotParent == null) Debug.LogError("[DynamicPivotTool] Assign pivotParent in Inspector.");
        if (targetModel == null) Debug.LogError("[DynamicPivotTool] Assign targetModel in Inspector.");

        if (pivotParent != null && targetModel != null)
        {
            bool isChild = targetModel.IsChildOf(pivotParent);
            if (!isChild)
                Debug.LogWarning("[DynamicPivotTool] targetModel is NOT a child of pivotParent. It's recommended to make it a child.");
        }
    }

    void Update()
    {
        HandlePivotChange();
        HandleRotation();
    }

    void HandlePivotChange()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {

                if (hit.transform == targetModel || hit.transform.IsChildOf(targetModel))
                {
                    SetNewPivot(hit.point);
                }
            }
        }
    }

    void HandleRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isDragging = true;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
            isDragging = false;

        if (isDragging)
            RotateModel();
    }

    void SetNewPivot(Vector3 newPivotWorld)
    {
        if (pivotParent == null || targetModel == null) return;


        Vector3 savedPos = targetModel.position;
        Quaternion savedRot = targetModel.rotation;


        targetModel.SetParent(null, true);


        pivotParent.position = newPivotWorld;


        targetModel.SetParent(pivotParent, true);


        targetModel.position = savedPos;
        targetModel.rotation = savedRot;


        if (pivotMarkerPrefab != null)
        {
            if (currentMarker == null)
                currentMarker = Instantiate(pivotMarkerPrefab, newPivotWorld, Quaternion.identity);

            else
                currentMarker.transform.position = newPivotWorld;
        }
        currentMarker.transform.SetParent(targetModel);
    }


    public void ResetAll()
    {
        if (pivotParent == null || targetModel == null)
        {
            Debug.LogWarning("[DynamicPivotTool] Missing references for ResetAll!");
            return;
        }

        Debug.Log("[DynamicPivotTool] ResetAll called.");


        targetModel.SetParent(null, true);


        targetModel.position = originalModelPos;
        targetModel.rotation = originalModelRot;
        targetModel.localScale = originalModelScale;


        pivotParent.position = originalPivotPos;
        pivotParent.rotation = originalPivotRot;
        pivotParent.localScale = originalPivotScale;


        targetModel.SetParent(pivotParent, true);


        if (currentMarker != null)
        {
            Destroy(currentMarker);
            currentMarker = null;
        }

        Debug.Log("[DynamicPivotTool] Model and pivot reset successfully to original position/rotation.");
    }

    void RotateModel()
    {
        if (pivotParent == null) return;

        Vector3 delta = Input.mousePosition - lastMousePos;
        float rotationSpeed = 0.3f;

        pivotParent.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);

        pivotParent.Rotate(Vector3.back, delta.y * rotationSpeed, Space.World);

        lastMousePos = Input.mousePosition;
    }
}
