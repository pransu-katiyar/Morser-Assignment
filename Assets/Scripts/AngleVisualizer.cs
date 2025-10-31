using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AngleVisualizer : MonoBehaviour
{
    [Header("References")]
    public Camera cam;
    public Transform model;
    public Transform VisualSystem;
    public LineRenderer lineAB;
    public LineRenderer lineBC;
    public MeshFilter arcMeshFilter;
    public Text angleText;

    [Header("Settings")]
    public int arcSegments = 20;
    public float arcRadius = 0.2f;
    public float textDistance = 0.25f;
    public float renderOffset = 0.002f;

    [HideInInspector] public Transform modelCenterPivot;

    private List<Vector3> points = new List<Vector3>();
    private Material arcMaterial;

    public event Action<Transform, Transform> OnPivotCreated;

    [Header("Rotation Settings")]
    public bool enableMouseRotation = true;
    public float rotationSpeed = 100f;


    private void Awake()
    {
        CreateModelCenterPivot();
    }

    private void Start()
    {
        if (arcMeshFilter != null)
        {
            var meshRenderer = arcMeshFilter.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
                arcMaterial = meshRenderer.material;
        }

        if (angleText != null)
        {
            Canvas canvas = angleText.GetComponentInParent<Canvas>();
            if (canvas != null)
                canvas.renderMode = RenderMode.WorldSpace;
        }
    }

    private void Update()
    {

        if (GameManager.Instance != null)
        {

            if (GameManager.Instance.IsAngleModeActive())
            {
                HandlePointSelection();
                if (points.Count == 3) UpdateVisualization();
                return;
            }
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            modelCenterPivot.Rotate(Vector3.back, Space.World);

        }


        HandleRotation();
    }


    private void HandleRotation()
    {
        if (!enableMouseRotation || modelCenterPivot == null || cam == null)
            return;

        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float rotY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;


            modelCenterPivot.Rotate(Vector3.up, -rotX, Space.World);


            modelCenterPivot.Rotate(cam.transform.right, rotY, Space.World);
        }

    }



    private void HandlePointSelection()
    {
        if (cam == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == model || (model != null && hit.transform.IsChildOf(model)))
                {
                    if (points.Count < 3)
                        points.Add(hit.point);
                }
            }
        }
    }

    private void UpdateVisualization()
    {
        if (points.Count < 3) return;

        Vector3 A = points[0];
        Vector3 B = points[1];
        Vector3 C = points[2];


        if (lineAB != null)
        {
            lineAB.positionCount = 2;
            lineAB.SetPosition(0, B);
            lineAB.SetPosition(1, A);
        }

        if (lineBC != null)
        {
            lineBC.positionCount = 2;
            lineBC.SetPosition(0, B);
            lineBC.SetPosition(1, C);
        }


        Vector3 dirBA = (A - B).normalized;
        Vector3 dirBC = (C - B).normalized;
        float angle = Vector3.Angle(dirBA, dirBC);
        Vector3 arcNormal = Vector3.Cross(dirBA, dirBC).normalized;

        if (arcMeshFilter != null)
        {
            Mesh arcMesh = GenerateArcMesh(B, dirBA, arcNormal, angle, arcRadius, arcSegments);
            arcMeshFilter.mesh = arcMesh;
        }

        Vector3 midDir = Quaternion.AngleAxis(angle / 2f, arcNormal) * dirBA;
        Vector3 textPos = B + midDir * textDistance + arcNormal * renderOffset;

        if (angleText != null)
        {
            angleText.transform.position = textPos;
            angleText.transform.rotation = Quaternion.LookRotation(angleText.transform.position - cam.transform.position);
            angleText.text = angle.ToString("F1") + "°";
        }


        if (model != null)
        {
            VisualSystem.transform.SetParent(model, true);
            lineBC.useWorldSpace = false;
            lineAB.useWorldSpace = false;
        }
    }

    public void ResetVisualSystem()
    {
        VisualSystem.SetParent(null, true);

        VisualSystem.position = Vector3.zero;
        VisualSystem.rotation = Quaternion.identity;
        VisualSystem.localScale = Vector3.one;

        lineAB.useWorldSpace = true;
        lineBC.useWorldSpace = true;
    }

    private Mesh GenerateArcMesh(Vector3 center, Vector3 startDir, Vector3 normal, float totalAngle, float radius, int segments)
    {
        Mesh mesh = new Mesh();
        var verts = new List<Vector3> { center };
        var tris = new List<int>();

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = (totalAngle / segments) * i;
            Quaternion rot = Quaternion.AngleAxis(currentAngle, normal);
            Vector3 point = center + (rot * startDir) * radius;
            verts.Add(point);
        }

        for (int i = 1; i <= segments; i++)
        {
            tris.Add(0);
            tris.Add(i);
            tris.Add(i + 1);
        }

        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        return mesh;
    }


    public void ClearPoints()
    {
        points.Clear();
        if (lineAB != null) lineAB.positionCount = 0;
        if (lineBC != null) lineBC.positionCount = 0;
        if (arcMeshFilter != null) arcMeshFilter.mesh = null;
        if (angleText != null) angleText.text = "";
    }

    public void CreateModelCenterPivot()
    {
        if (model == null) return;

        if (modelCenterPivot != null) return;

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        Vector3 center = model.position;

        if (renderers != null && renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            center = bounds.center;
        }

        GameObject pivot = new GameObject(model.name + "_CenterPivot");
        modelCenterPivot = pivot.transform;
        modelCenterPivot.position = center;
        modelCenterPivot.rotation = model.rotation;


        modelCenterPivot.SetParent(model.parent, true);


        modelCenterPivot.SetSiblingIndex(model.GetSiblingIndex());


        model.SetParent(modelCenterPivot, true);


        OnPivotCreated?.Invoke(model, modelCenterPivot);
    }

}
