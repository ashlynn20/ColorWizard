using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMove : MonoBehaviour
{
    #region Variables
    [Header("References")]
    [SerializeField] private float speed = 7f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private ParticleSystem dustEffect;
    [SerializeField] private float sprintForce = 1.5f;

    [Header("Input")]
    public Rigidbody2D rb;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public GameObject doubleJump1;
    public GameObject doubleJump2;
    public bool isJumping = false;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private bool isFacingRight = true;
    private bool isSprinting = false;
    public int extraJumpCount = 0;
    public int extraJumps;
    private Vector2 particlesStartPosition;

    [Header("Platform")]
    public MovingPlatform currentPlatform;
    #endregion
    
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        particlesStartPosition = dustEffect.transform.localPosition;
        extraJumps = extraJumpCount;
    }
    void Update()
    {
        animator.SetFloat("val_x", Mathf.Abs(rb.linearVelocity.x));

        if (!isFacingRight && horizontalInput > 0f)
        {
            Flip();
        }
        else if (isFacingRight && horizontalInput < 0f)
        {
            Flip();
        }

        if(doubleJump1 == null || doubleJump2 == null)
        {
            if(doubleJump1 == null && doubleJump2 == null)
            {
                extraJumpCount = 2;
            }
            else
            {
                extraJumpCount = 1;
            }
        }

        if(IsGrounded())
        {
            extraJumps = extraJumpCount;
        }

        StartStopDustEffect();
    }

    void FixedUpdate()
    {
        float currentMoveSpeed = isSprinting ? speed * sprintForce : speed;
        Vector2 platformVelocity = Vector2.zero;

        if(currentPlatform != null)
        {
            platformVelocity = currentPlatform.currentVelocity;
        }

        rb.linearVelocity = new Vector2(horizontalInput * currentMoveSpeed + platformVelocity.x, rb.linearVelocity.y);
        animator.SetFloat("val_x", Mathf.Abs(rb.linearVelocity.x));
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(IsGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                animator.SetBool("IsJumping", true);
            }
            else if(extraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                animator.SetBool("IsJumping", true);
                extraJumps--;  
            }
        }

        if (context.canceled)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            animator.SetBool("IsJumping", false);
        }
    }
    
    public void Sprint(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
        {
            isSprinting = true;
        }
        else if (context.canceled)
        {
            isSprinting = false;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void StartStopDustEffect()
    {
        if (Mathf.Abs(rb.linearVelocity.y) > 0.1f || Mathf.Abs(rb.linearVelocity.x) < 0.1f)
        {
            if(dustEffect.isPlaying)
            {
                dustEffect.Stop();
            }
        }
        else
        {
            if (!dustEffect.isPlaying)
            {
                dustEffect.Play();
            }
        }
    }
    
    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        Vector2 particlesPosition = particlesStartPosition;
        particlesPosition.x *= -1;
        scale.x *= -1;
        transform.localScale = scale;
        dustEffect.transform.localPosition = particlesPosition;
        dustEffect.transform.rotation = Quaternion.Euler(0f, 0f, isFacingRight ? 0f : 180f);
    }

    private void Move(InputAction.CallbackContext context)
    {
        Vector2 v = context.ReadValue<Vector2>();
        horizontalInput = v.x;
    }

    public void SetCurrentPlatform(MovingPlatform platform)
    {
        currentPlatform = platform;
    }

}