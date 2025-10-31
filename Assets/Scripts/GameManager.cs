using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Functionalities References")]
    public GameObject angleVisualizerObj;
    public GameObject minimapObj;

    [Header("Buttons")]
    public Button getAngleBtn;
    public Button minimapBtn;
    public Button rotate90Btn;
    public Button rotate180Btn;
    public Button resetAllBtn;

    [Header("Close Buttons")]
    public Button closeAngleBtn;
    public Button closeMinimapBtn;

    [Header("Model Reference")]
    public Transform targetModel;

    private AngleVisualizer angleVisualizer;
    private MinimapController minimapController;

    private bool isAngleMode = false;
    private bool isMinimapMode = false;
    private bool canRotate = true;

    private Vector3 initialPos;
    private Quaternion initialRot;
    private Vector3 initialScale;

    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;

        if (angleVisualizerObj != null)
        {
            angleVisualizer = angleVisualizerObj.GetComponent<AngleVisualizer>();
            if (angleVisualizer != null)
            {
                angleVisualizer.OnPivotCreated += (model, pivot) =>
                {
                    SetTargetModel(pivot);
                };
            }
        }

        if (minimapObj != null)
            minimapController = minimapObj.GetComponent<MinimapController>();
    }

    private void Start()
    {
        if (getAngleBtn != null) getAngleBtn.onClick.AddListener(OpenAngleMode);
        if (minimapBtn != null) minimapBtn.onClick.AddListener(OpenMinimapMode);
        if (rotate90Btn != null) rotate90Btn.onClick.AddListener(() => RotateModel(90));
        if (rotate180Btn != null) rotate180Btn.onClick.AddListener(() => RotateModel(180));
        if (resetAllBtn != null) resetAllBtn.onClick.AddListener(ResetAll);
        if (closeAngleBtn != null) closeAngleBtn.onClick.AddListener(CloseAngleMode);
        if (closeMinimapBtn != null) closeMinimapBtn.onClick.AddListener(CloseMinimapMode);

        if (targetModel != null)
        {
            initialPos = targetModel.localPosition;
            initialRot = targetModel.localRotation;
            initialScale = targetModel.localScale;
        }

        CloseAll();
        EnableRotationMode();
    }

    private void CloseAll()
    {

        if (angleVisualizer != null)
            angleVisualizer.ClearPoints();

        if (minimapObj != null)
            minimapObj.SetActive(false);

        if (closeAngleBtn != null)
            closeAngleBtn.gameObject.SetActive(false);
        if (closeMinimapBtn != null)
            closeMinimapBtn.gameObject.SetActive(false);

        isAngleMode = false;
        isMinimapMode = false;

        if (getAngleBtn != null) getAngleBtn.interactable = true;
        if (minimapBtn != null) minimapBtn.interactable = true;

        EnableRotationMode();
    }

    private void OpenAngleMode()
    {
        CloseAll();

        if (angleVisualizerObj != null)
        {

            angleVisualizerObj.SetActive(true);
            angleVisualizer.ClearPoints();
        }

        if (closeAngleBtn != null)
            closeAngleBtn.gameObject.SetActive(true);

        if (minimapBtn != null)
            minimapBtn.interactable = false;

        isAngleMode = true;
        isMinimapMode = false;

        DisableRotationMode();

        Debug.Log("Angle Mode Activated");
    }

    private void CloseAngleMode()
    {
        if (closeAngleBtn != null)
            closeAngleBtn.gameObject.SetActive(false);

        if (minimapBtn != null)
            minimapBtn.interactable = true;

        isAngleMode = false;
        EnableRotationMode();
        angleVisualizer.ResetVisualSystem();
        ResetAll();


        Debug.Log("Closed Angle Mode");
    }

    private void OpenMinimapMode()
    {
        CloseAll();

        if (minimapObj != null)
            minimapObj.SetActive(true);

        if (closeMinimapBtn != null)
            closeMinimapBtn.gameObject.SetActive(true);

        if (getAngleBtn != null)
            getAngleBtn.interactable = false;

        isMinimapMode = true;
        isAngleMode = false;

        DisableRotationMode();

        Debug.Log("Minimap Mode Activated");
    }

    private void CloseMinimapMode()
    {
        if (minimapObj != null)
            minimapObj.SetActive(false);

        if (closeMinimapBtn != null)
            closeMinimapBtn.gameObject.SetActive(false);

        if (getAngleBtn != null)
            getAngleBtn.interactable = true;

        isMinimapMode = false;
        EnableRotationMode();

        Debug.Log("Closed Minimap Mode");
    }

    private void RotateModel(float degrees)
    {
        if (targetModel == null) return;
        if (CanRotate())
            targetModel.Rotate(Vector3.right, degrees, Space.World);
    }

    private void ResetAll()
    {
        CloseAll();
        angleVisualizer?.ClearPoints();

        if (targetModel != null)
        {
            targetModel.localPosition = initialPos;
            targetModel.localRotation = initialRot;
            targetModel.localScale = initialScale;
        }

        var pivotTool = FindObjectOfType<DynamicPivotTool>();
        if (pivotTool != null)
            pivotTool.ResetAll();

        EnableRotationMode();
        angleVisualizer.ResetVisualSystem();
        Debug.Log("All systems reset to default.");
    }


    public bool CanRotate() => canRotate;

    public void EnableRotationMode()
    {
        canRotate = true;
        Debug.Log("Rotation Enabled");
    }

    public void DisableRotationMode()
    {
        canRotate = false;
        Debug.Log("Rotation Disabled");
    }

    public void SetTargetModel(Transform newTarget)
    {
        targetModel = newTarget;
        if (targetModel != null)
        {
            initialPos = targetModel.localPosition;
            initialRot = targetModel.localRotation;
            initialScale = targetModel.localScale;
        }
    }

    public bool IsAngleModeActive() => isAngleMode;
    public bool IsMinimapModeActive() => isMinimapMode;
}
