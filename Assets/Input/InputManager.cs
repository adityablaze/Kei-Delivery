using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public InputActionAsset myActions;
    private InputActionMap defaultMap;
    private InputAction horizontal;
    private InputAction accceleration;

    public float horizontalAxis;
    public float accelerationAxis;

    void OnEnable()
    {
        defaultMap = myActions.FindActionMap("Default");
        horizontal = defaultMap.FindAction("Horizontal");
        accceleration = defaultMap.FindAction("Accelerator");
        horizontal.Enable();
        accceleration.Enable();
    }

    void Update()
    {
        horizontalAxis = horizontal.ReadValue<float>();
        accelerationAxis = accceleration.ReadValue<float>();
    }

    void OnDisable()
    {
        horizontal.Disable();
        accceleration.Disable();
    }


}