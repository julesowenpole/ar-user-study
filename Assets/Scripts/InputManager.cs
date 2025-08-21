using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager: MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private SketchExporter sketchExporter;
    [SerializeField] private SceneLoader SceneLoader;

    private InputAction endSketchAction;

    void OnEnable()
    {
        // Get the action by name
        var map = inputActions.FindActionMap("Sketching");
        endSketchAction = map.FindAction("EndSketch");

        endSketchAction.Enable();
        endSketchAction.performed += OnEndSketch;
    }

    void OnDisable()
    {
        endSketchAction.performed -= OnEndSketch;
        endSketchAction.Disable();
    }

    private void OnEndSketch(InputAction.CallbackContext ctx)
    {
        Debug.Log("X button pressed - sketch export triggered!");
        //sketchExporter.ExportSketch();
        SceneLoader.LoadNextScene();

    }
}
