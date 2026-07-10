using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    PlayerControls controls;
    public Vector2 MoveInput { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        controls = new PlayerControls();
    }

    void OnEnable()
    {
        controls.TopDown.Enable();
        controls.TopDown.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        controls.TopDown.Move.canceled += ctx => MoveInput = Vector2.zero;
    }

    void OnDisable() => controls.TopDown.Disable();
}