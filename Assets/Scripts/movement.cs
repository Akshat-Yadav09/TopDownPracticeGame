using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerInput))]
public class Movement : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private InputActionMap gameplayMap;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Animator animator;
    [SerializeField] private Menu_Controller menuController;

    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        gameplayMap = playerInput.actions.FindActionMap("Player");

        if (animator != null) animator.applyRootMotion = false;
    }

    void Update()
{
    if (menuController != null && menuController.MenuOpen)
    {
        rb.velocity = Vector2.zero;
        return;
    }

    rb.velocity = moveInput * moveSpeed;
}

    public void Move(InputAction.CallbackContext context)
{
    // Always read input, but ignore it if menu is open
    Vector2 input = context.ReadValue<Vector2>();

    if (menuController != null && menuController.MenuOpen)
    {
        moveInput = Vector2.zero;
        animator.SetBool("isWalking", false);
        return;
    }

    moveInput = input;
    animator.SetFloat("Input_X", moveInput.x);
    animator.SetFloat("Input_Y", moveInput.y);

    if (context.canceled || moveInput == Vector2.zero)
    {
        animator.SetBool("isWalking", false);
    }
    else
    {
        animator.SetBool("isWalking", true);
        animator.SetFloat("LastinputX", moveInput.x);
        animator.SetFloat("LastinputY", moveInput.y);
    }
}
}