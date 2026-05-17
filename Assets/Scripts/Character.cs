using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Character : MonoBehaviour
{
    public FootstepParticles footstepScript;
    private AudioSource footsteps;
    private AudioSource jumping;

    [SerializeField] private Animator animator;

    //Jump
    private bool isJumping = false;
    private float jumpCooldownTimer;
    private InputAction jumpAction;
    private Vector3 jumpVelocity;
    
    [SerializeField] private float jumpCooldown;
    [SerializeField] private float jumpSpeed;
    
    //CharacterMovement
    private CharacterController controller;
    private InputAction moveAction;
    
    [SerializeField] private float characterSpeed;
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float dampening;
    private Vector3 characterMovement;
    
    //Gravity
    [SerializeField] private float gravity;
    private Vector3 characterGravity;

    [SerializeField] private float maxHealth = 100.0f;
    private float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.currentHealth = this.maxHealth;
        this.animator = this.GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        this.jumpCooldownTimer = 0.0f;
        AudioSource[] audioSources = this.GetComponents<AudioSource>();
        this.footsteps = audioSources[0];
        this.jumping = audioSources[1];
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
    }

    public float GetCurrentHealth() => this.currentHealth;
    public float GetMaxHealth() => this.maxHealth;

    public void SetCurrentHealth(float newHealth) { this.currentHealth = newHealth; }

    private void FixedUpdate()
    {
        if (currentHealth <= 0) {
            Cursor.lockState= CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
            

        this.HandleJumping();

        var inputMovement = moveAction.ReadValue<Vector2>();
        var inputForwardDirection = this.cameraTransform.forward;
        var inputRightDirection = this.cameraTransform.right;

        inputRightDirection.y = 0.0f;
        inputForwardDirection.y = 0.0f;
        inputForwardDirection.Normalize();
        inputRightDirection.Normalize();

        this.SetAnimationState(inputMovement);
        this.SoundState(inputMovement);

        if (this.controller.isGrounded)
        {
            this.characterGravity.y = 0.0f;
        }
        
        this.characterGravity.y += this.gravity * Time.fixedDeltaTime;
        this.characterMovement += this.characterGravity * Time.fixedDeltaTime;
        this.characterMovement += this.jumpVelocity * Time.fixedDeltaTime;
        this.characterMovement += inputRightDirection * inputMovement.x * characterSpeed * Time.fixedDeltaTime;
        this.characterMovement += inputForwardDirection * inputMovement.y * characterSpeed * Time.fixedDeltaTime;

        GetPlatformVelocity();

        this.characterMovement *= (1.0f - this.dampening);

        Vector3 characterForward = this.characterMovement;
        characterForward.y = 0.0f;

        if (characterForward.sqrMagnitude > 0.0f && characterForward != Vector3.zero)
        {
            this.transform.forward = characterForward.normalized;
        }
        
        this.controller.Move(this.characterMovement);
    }

    void HandleJumping()
    {
        if (this.controller.isGrounded && this.isJumping && this.jumpCooldownTimer <= 0.0f)
        {
            this.jumpVelocity = Vector3.zero;
            this.isJumping = false;

        }

        if (this.controller.isGrounded && !this.isJumping && this.jumpAction.WasPressedThisFrame())
        {
            this.jumping.PlayOneShot(this.jumping.clip);
            this.characterGravity = Vector3.zero;
            this.jumpVelocity = Vector3.zero;
            this.jumpVelocity.y = this.jumpSpeed;
            this.jumpCooldownTimer = this.jumpCooldown;
            this.isJumping = true;
        }

        if (this.jumpVelocity.y > 0.0f)
        {
            this.jumpVelocity.y -= Time.fixedDeltaTime;
        }
        else
        {
            this.jumpVelocity = Vector3.zero;
        }

        this.jumpCooldownTimer -= Time.fixedDeltaTime;
    }

    private void GetPlatformVelocity()
    {
        LayerMask mask = LayerMask.GetMask("Platforms");
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, 0.1f, mask))
        {
            PlattformScript platform = hit.collider.gameObject.GetComponent<PlattformScript>();

            if (platform != null)
            {
                Vector3 platformVelocity = platform.GetVelocity();
                controller.Move(platformVelocity * Time.fixedDeltaTime);
            }
        }
    }

    void SetAnimationState(Vector2 inputMovement)
    {
        this.animator.SetBool("isJumping", this.isJumping);
        this.animator.SetBool("isRunning", inputMovement != Vector2.zero);
        this.animator.SetFloat("movementForward", inputMovement.magnitude);
    }

    void SoundState(Vector2 inputMovement) 
    {
        if (inputMovement != Vector2.zero && !this.footsteps.isPlaying && controller.isGrounded)
        {
            this.footsteps.PlayOneShot(footsteps.clip);
            this.footstepScript.PlayFootstep();
        }
        


    }

    void OnControllerColliderHit(ControllerColliderHit hit)

    {
        if (hit.normal.y < 0.7f) return;
        
        Flatten flatten = hit.collider.GetComponentInParent<Flatten>();
        if (flatten != null) flatten.Animate();
        
    }

    public void InflictDamage(float amount)
    {
        this.currentHealth -= amount;
        this.currentHealth = Mathf.Clamp(this.currentHealth, 0.0f, this.maxHealth);
    }

}