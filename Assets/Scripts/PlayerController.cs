using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum PlayerStates
{
    WALKING = 0,
    PLAYINGDEAD = 1,
    HIDING = 2,
    CAUGHT = 3,
}

public class PlayerController : MonoBehaviour
{
    [Header("Movement Controls")]
    [SerializeField] float walkSpeed = 6f;

    [Header("Sprites/Animations")]
    [SerializeField] Sprite normal;
    [SerializeField] Sprite playDead;

    // Movement Variables
    float currSpeed;
    Vector2 dir;
    Vector2 currVel;
    Rigidbody2D rb;

    // Sprite Variables
    Sprite currSprite;
    Animator animator;

    // State Variables
    public PlayerStates currState;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currSpeed = walkSpeed;
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        dir = context.ReadValue<Vector2>();
        currState = PlayerStates.WALKING;
        // set sprite/anim to walk
    }

    public void OnPlayDead(InputAction.CallbackContext context)
    {
        // QUESTION: Held, or Performed?
        if (!context.performed)
            currSpeed = walkSpeed;
        else
            currSpeed = 0;
        currState = PlayerStates.PLAYINGDEAD;
        // set sprite/anim to playdead
    }

    void MovePlayer()
    {
        // Make player walk
        Vector2 movement = new Vector2(Mathf.Round(dir.x), Mathf.Round(dir.y));
        rb.linearVelocity = Vector2.SmoothDamp(rb.linearVelocity, movement.normalized * currSpeed, ref currVel, 0.1f);

        rb.angularVelocity = 0;
    }
}
