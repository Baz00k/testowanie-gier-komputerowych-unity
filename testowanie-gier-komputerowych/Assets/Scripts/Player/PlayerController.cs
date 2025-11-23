using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    private InputSystem_Actions playerActions;
    private Vector2 moveInput;

    private void Awake()
    {
        playerActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        playerActions.Player.Move.performed += OnMovePerformed;
        playerActions.Player.Move.canceled += OnMoveCanceled;
        playerActions.Player.Enable();
    }

    private void OnDisable()
    {
        playerActions.Player.Move.performed -= OnMovePerformed;
        playerActions.Player.Move.canceled -= OnMoveCanceled;
        playerActions.Player.Disable();
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    void Update()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        transform.Translate(move * speed * Time.deltaTime);
    }
}
