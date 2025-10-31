using UnityEngine;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    [Header("Model Reference (optional)")]
    public Transform model;

    [HideInInspector] public Transform modelPivot;

    [Header("UI Buttons")]
    public Button topButton;
    public Button bottomButton;
    public Button leftButton;
    public Button rightButton;
    public Button midButton;

    [Header("Settings")]
    public Vector3 topPos = new Vector3(0f, 1000f, 0f);
    public Vector3 bottomPos = new Vector3(0f, -1000f, 0f);
    public Vector3 leftPos = new Vector3(-1200f, 0f, 0f);
    public Vector3 rightPos = new Vector3(1200f, 0f, 0f);
    public Vector3 midPos = Vector3.zero;

    public Vector3 topScale = new Vector3(400f, 400f, 400f);
    public Vector3 bottomScale = new Vector3(200f, 200f, 200f);
    public Vector3 leftScale = new Vector3(400f, 400f, 400f);
    public Vector3 rightScale = new Vector3(400f, 400f, 400f);
    public Vector3 midScale = new Vector3(300f, 300f, 300f);

    MinimapController() { }

    void OnEnable()
    {

        var av = FindObjectOfType<AngleVisualizer>();
        if (av != null)
        {
            av.OnPivotCreated += OnPivotCreated;

            if (av.modelCenterPivot != null)
            {
                modelPivot = av.modelCenterPivot;
                if (model == null) model = av.model;
            }
        }
    }

    void Start()
    {

        if (modelPivot == null)
        {
            var av = FindObjectOfType<AngleVisualizer>();
            if (av != null && av.modelCenterPivot != null)
            {
                modelPivot = av.modelCenterPivot;
                if (model == null) model = av.model;
            }
        }


        if (topButton != null) topButton.onClick.AddListener(() => MoveModel(topPos, topScale));
        if (bottomButton != null) bottomButton.onClick.AddListener(() => MoveModel(bottomPos, bottomScale));
        if (leftButton != null) leftButton.onClick.AddListener(() => MoveModel(leftPos, leftScale));
        if (rightButton != null) rightButton.onClick.AddListener(() => MoveModel(rightPos, rightScale));
        if (midButton != null) midButton.onClick.AddListener(() => MoveModel(midPos, midScale));
    }

    void OnDisable()
    {
        var av = FindObjectOfType<AngleVisualizer>();
        if (av != null)
            av.OnPivotCreated -= OnPivotCreated;
    }


    void OnPivotCreated(Transform modelRoot, Transform pivotTransform)
    {
        model = modelRoot;
        modelPivot = pivotTransform;
    }

    void MoveModel(Vector3 targetPos, Vector3 targetScale)
    {

        if (modelPivot != null)
        {
            modelPivot.localPosition = targetPos;
            modelPivot.localScale = targetScale;
        }
        else if (model != null)
        {
            model.localPosition = targetPos;
            model.localScale = targetScale;
        }
    }
}
