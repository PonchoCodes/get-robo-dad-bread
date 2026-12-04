using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.SocialPlatforms;
using UnityEngine.Animations;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using Unity.Mathematics;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float defaultDrag = 2f;
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float accelerationSpeed = 1.1f;
    [SerializeField] float deccelerationSpeed = 1.1f;
    [SerializeField] Vector2 rawInput;
    [SerializeField] AnimationClip movingAnimation;

    [Header("Jumping")]
    [SerializeField] float jumpPower = 5f;
    [SerializeField] float fallMultiplier = 2.5f;
    [SerializeField] float lowJumpMultiplier = 2f;
    [SerializeField] bool isFalling = false;

    [Header("Sliding")]
    [SerializeField] float slideSpeed = 3f;
    [SerializeField] float FasterSlideSpeed = 12f;
    [SerializeField] float wallJumpXSpeed = 2f;
    [SerializeField] float wallJumpPower = 15f;
    [SerializeField] bool wallJumping = false;
    [SerializeField] bool isWallSliding = false;
    [SerializeField] float CooldownOnWallSlideAfterJump = 0.2f;
    [SerializeField] float horizontalMovementCooldownOnWallJump = 0.15f;


    [Header("Dash")]
    [SerializeField] float dashSpeed = 30f;
    [SerializeField] float dashingTime = 0.5f;
    [SerializeField] float dashResistance = 5f;
    [SerializeField] bool canDash;
    [SerializeField] SpriteRenderer spriteRendererTop, afterImageSRTop, spriteRendererBottom, afterImageSRBottom;
    [SerializeField] float afterImageLifetime, timeBetweenAfterImages, afterImageCountDefault;
    [SerializeField] Color afterImageColor;
    [SerializeField] float dashRechargeTime = 2f;
    private bool dashCooldown;
    private float dashRechargeCount;
    private float afterImageCount;

    [Header("Conditions")]
    [SerializeField] LayerMask terrainLayer;
    [SerializeField] Vector3 colliderRightWallBottomOffset = new Vector3(0.5f, 0, 0);
    [SerializeField] Vector3 colliderRightWallTopOffset = new Vector3(-0.5f, 0, 0);
    [SerializeField] Vector3 colliderLeftWallBottomOffset = new Vector3(0.5f, 0, 0);
    [SerializeField] Vector3 colliderLeftWallTopOffset = new Vector3(-0.5f, 0, 0);
    [SerializeField] Vector3 colliderBottomOffsetLeft = new Vector3(0, -0.5f, 0);
    [SerializeField] Vector3 colliderBottomOffsetRight = new Vector3(0, -0.5f, 0);
    [SerializeField] float colliderRadius = 0.5f;
    [SerializeField] bool onWall;
    [SerializeField] bool onFloor;
    [SerializeField] bool jumpedOffRope;
    [SerializeField] bool canMoveHorizontally = true;
    [SerializeField] bool canMove = true;

    [Header("Unlocking")]
    [SerializeField] bool dashUnlocked = false;
    [SerializeField] bool grapplingUnlocked = false;
    [SerializeField] bool wallClimbingUnlocked = false;
    [SerializeField] GameObject grapplingHookGameobject;
    [SerializeField] GameObject dashingEyesGameObject;
    [SerializeField] bool UnlockingSomething;

    [Header("Limiters")]
    [SerializeField] float maxVerticalVelocity = 15f;
    [SerializeField] float maxHorizontalVelocity = 20f;

    [Header("Audio")]
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip SFXjump;
    [SerializeField] AudioClip SFXLand;
    [SerializeField] AudioClip SFXDash;
    [SerializeField] AudioClip SFXWalk;
    [SerializeField] AudioClip SFXWallSlide;
    AudioManager audioManager;
    [SerializeField] AudioSource playerMovingSFX;
    private Coroutine wallSlideSFXCoroutine;

    [Header("Debug")]
    [SerializeField] bool godMode = false;


    //References
    Rigidbody2D rb;
    Animator anim;
    GrapplingHook grapplingHook;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<Animator>();
        grapplingHook = gameObject.GetComponent<GrapplingHook>();
        audioManager = FindAnyObjectByType<AudioManager>();
        anim.StopPlayback();
    }

   
    private void Start()
    {
        playerMovingSFX.Play();
        playerMovingSFX.Pause();
    }

    // Get input vector from player
    private void OnMove(InputValue value)
    {
        rawInput = value.Get<Vector2>();
        // Animations
        if (rawInput.x < 0)
        {
            FlipLeft();
        }
        else if (rawInput.x > 0)
        {
            FlipRight();
        }
    }

    private void OnJump()
    {
        if (canMove)
        {
            // Wall Jump
            if (grapplingHook.GetOnRope() == false && onWall && wallClimbingUnlocked)
            {
                wallJumping = true;
                //Wall is on the left
                if (transform.localScale.x < 0)
                {
                    audioManager.createSFXWithVariedPitch(SFXjump, Camera.main.transform, 0.7f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
                    rb.velocity = new Vector2(wallJumpXSpeed * 1, 1 * wallJumpPower);
                    StartCoroutine(TemporarilyDisableHorizontalMovement(horizontalMovementCooldownOnWallJump, 0));
                }
                //Wall is on the right
                if (transform.localScale.x > 0)
                {
                    rb.velocity = new Vector2(wallJumpXSpeed * -1, 1 * wallJumpPower);
                    StartCoroutine(TemporarilyDisableHorizontalMovement(horizontalMovementCooldownOnWallJump, 0));
                }
                StartCoroutine(StopWallJumping());
            }

            //Regular Jump
            if (grapplingHook.GetOnRope() == false && onFloor || grapplingHook.GetOnRope() == false && godMode)
            {
                audioManager.createSFXWithVariedPitch(SFXjump, Camera.main.transform, 0.7f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
                rb.velocity = new Vector2(rb.velocity.x, 1 * jumpPower);
            }
        }
    }

    private void OnWallSlide()
    {
         
        if (onWall && !onFloor && !wallJumping && wallClimbingUnlocked == true)
        {
            if (wallSlideSFXCoroutine == null) { wallSlideSFXCoroutine = StartCoroutine(wallSlidingSFX()); }
            
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, -slideSpeed);
        }

        if (onWall && !onFloor && !wallJumping && wallClimbingUnlocked == true && (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)))
        {
            rb.velocity = new Vector2(rb.velocity.x, -FasterSlideSpeed);
        }
    }

    IEnumerator wallSlidingSFX()
    {
        audioManager.createSFXWithVariedPitch(SFXWallSlide, Camera.main.transform, 0.2f, UnityEngine.Random.Range(0.7f - pitchVariance, 0.7f + pitchVariance));
        yield return new WaitForSeconds(SFXWallSlide.length);
        wallSlideSFXCoroutine = null;
    }



    private void OnDash()
    {
        if (canDash && !dashCooldown && dashUnlocked && canMove)
        {
            audioManager.createSFXWithVariedPitch(SFXDash, Camera.main.transform, 0.7f, UnityEngine.Random.Range(1.5f - pitchVariance, 1.5f + pitchVariance));
            afterImageCount = 0;
            StartCoroutine(TemporarilyDisableHorizontalMovement(dashingTime, 0));
            rb.velocity = Vector2.zero;
            rb.drag += dashResistance;
            rb.velocity += rawInput.normalized * dashSpeed;
            StartCoroutine(showAfterImage());
            StartCoroutine(DashCooldown());
            canDash = false;
        }
    }
    void Update()
    {
        checkPlayerConditions();
        //If not on dialogue move
        if (canMove) { Move(); }
        OnWallSlide();
        speedCheck();
        manageAnimations();


    }

    void Move()
    {
        // -------------------- MOVEMENT -----------------
        if (canMoveHorizontally)
        {
            //Desired Speed
            float desiredVelocity = rawInput.x * movementSpeed;
            //Current Speed
            float currentSpeed = rb.velocity.x;
            float newVelocityX;

            // Calculate new Velocity along the X axis
            if (rawInput.x == 0 && !wallJumping)
            {
                newVelocityX = Mathf.MoveTowards(currentSpeed, 0f, deccelerationSpeed);
            }
            else
            {
               
                newVelocityX = Mathf.MoveTowards(currentSpeed, desiredVelocity, accelerationSpeed * Time.deltaTime);
            }

            // Apply the velocity to the player
            rb.velocity = new Vector2(newVelocityX, rb.velocity.y);
        }


        // -------------------- Jumping -----------------

        if (rb.velocity.y < -0.5 && !isWallSliding)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if
        (
            rb.velocity.y > 0 &&
            !grapplingHook.GetOnRope() &&
            (!Input.GetButton("Jump") && !Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.UpArrow) || jumpedOffRope) &&
            !isWallSliding
        )
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 1 && grapplingHook.GetOnRope())
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * 1.5f * Time.deltaTime;
        }

    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Terrain" && isFalling)
        {
            isFalling = false;
            anim.SetBool("isFalling", false);
            anim.SetTrigger("hitGround");
            anim.SetBool("isJumping", false);
            audioManager.createSFXWithVariedPitch(SFXLand, Camera.main.transform, 0.7f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
        }

        if (other.gameObject.tag == "Terrain")
        {
            anim.SetBool("OnGround", true);
        }
    }

    void speedCheck()
    {
        float finalVelX = Mathf.Clamp(rb.velocity.x, -maxHorizontalVelocity, maxHorizontalVelocity);
        float finalVelY = Mathf.Clamp(rb.velocity.y, -maxVerticalVelocity, maxVerticalVelocity);
        rb.velocity = new Vector2(finalVelX, finalVelY);
    }

    void checkPlayerConditions()
    {
        //Is the player grabbing onto a wall on the rightside
        onWall = Physics2D.OverlapCircle(transform.position + colliderRightWallBottomOffset, colliderRadius, terrainLayer)
        || Physics2D.OverlapCircle(transform.position + colliderRightWallTopOffset, colliderRadius, terrainLayer)
        //What about on the left?
        || Physics2D.OverlapCircle(transform.position + colliderLeftWallTopOffset, colliderRadius, terrainLayer)
        || Physics2D.OverlapCircle(transform.position + colliderLeftWallBottomOffset, colliderRadius, terrainLayer)
        ;
        if (onWall)
        {
            canDash = true;
            jumpedOffRope = false;
        }
        else if (!onWall)
        {
            isWallSliding = false;
        }
        //Is the player grounded?
        onFloor = Physics2D.OverlapCircle(transform.position + colliderBottomOffsetLeft, colliderRadius, terrainLayer)
        || Physics2D.OverlapCircle(transform.position + colliderBottomOffsetRight, colliderRadius, terrainLayer);
        if (onFloor)
        {
            canDash = true;
            jumpedOffRope = false;
        }

        //Rotate player if it approaches wall facing left
        bool approachedRightWall = Physics2D.OverlapCircle(transform.position + colliderRightWallBottomOffset, colliderRadius, terrainLayer)
        || Physics2D.OverlapCircle(transform.position + colliderRightWallTopOffset, colliderRadius, terrainLayer);
        if (approachedRightWall) { FlipRight(); }

        //Rotate player if it approaches wall facing left
        bool approachedLeftWall = Physics2D.OverlapCircle(transform.position + colliderLeftWallBottomOffset, colliderRadius, terrainLayer)
        || Physics2D.OverlapCircle(transform.position + colliderLeftWallTopOffset, colliderRadius, terrainLayer);
        if (approachedLeftWall) { FlipLeft(); }

        // Set when the player can move RN its only used for dialogue
        if (!DialogueManager.GetInstance().dialogueIsPlaying && !UnlockingSomething)
        {
            canMove = true;
        }
        else if (DialogueManager.GetInstance().dialogueIsPlaying)
        {
            canMove = false;
            rb.velocity = new Vector3(0, 0, 0);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Wall
        Gizmos.DrawWireSphere(transform.position + colliderRightWallBottomOffset, colliderRadius);
        Gizmos.DrawWireSphere(transform.position + colliderRightWallTopOffset, colliderRadius);
        Gizmos.DrawWireSphere(transform.position + colliderLeftWallBottomOffset, colliderRadius);
        Gizmos.DrawWireSphere(transform.position + colliderLeftWallTopOffset, colliderRadius);
        // Ground
        Gizmos.DrawWireSphere(transform.position + colliderBottomOffsetLeft, colliderRadius);
        Gizmos.DrawWireSphere(transform.position + colliderBottomOffsetRight, colliderRadius);
    }

    IEnumerator StopWallJumping()
    {
        yield return new WaitForSeconds(CooldownOnWallSlideAfterJump);
        wallJumping = false;
    }

    public IEnumerator TemporarilyDisableHorizontalMovement(float timeToDisableFor, float bufferBeforeDisabling)
    {
        yield return new WaitForSeconds(bufferBeforeDisabling);
        canMoveHorizontally = false;
        yield return new WaitForSeconds(timeToDisableFor);
        rb.drag = defaultDrag;
        canMoveHorizontally = true;
    }

    IEnumerator DashCooldown()
    {
        dashCooldown = true;
        yield return new WaitForSeconds(dashRechargeTime);
        dashCooldown = false;
    }

    void manageAnimations()
    {
        // Jumping
        if (rb.velocity.y >= 0)
        {
            anim.SetBool("isFalling", false);
            if (rb.velocity.y > 1)
            {
                anim.SetBool("isJumping", true);
                anim.SetBool("OnGround", false);
            }
        }

        // Falling
        if (rb.velocity.y < 0)
        {
            anim.SetBool("isJumping", false);
            if (rb.velocity.y < -3)
            {
                isFalling = true;
                anim.SetBool("isFalling", true);
            }
        }

        // Moving
        if (Input.GetButton("Horizontal"))
        {
            if (playerMovingSFX != null)
            {
                if (!playerMovingSFX.isPlaying && onFloor)
                {
                    playerMovingSFX.UnPause();
                }
                else if (playerMovingSFX.isPlaying && !onFloor)
                {
                    playerMovingSFX.Pause();
                }
            }
            anim.SetFloat("conveyorSpeed", 1f);
        }
        else
        {   
            if (playerMovingSFX != null && (playerMovingSFX.isPlaying || !onFloor))
            {
                playerMovingSFX.Pause();
            }
            anim.SetFloat("conveyorSpeed", 0f);
        }
    }

    public void FlipLeft()
    {
        gameObject.transform.localScale = new Vector3(-1, gameObject.transform.localScale.y);
    }

    public void FlipRight()
    {
        gameObject.transform.localScale = new Vector3(1, gameObject.transform.localScale.y);
    }
    public void launchPlayer(float xBoost, float yBoost, float baseX, float baseY, float dividerX, float dividerY)
    {
        rb.velocity = new Vector2((baseX * rawInput.x) + (xBoost * (rb.velocity.x * dividerX)), baseY + (yBoost * (rb.velocity.y * dividerY)));
    }



    IEnumerator showAfterImage()
    {
        while (afterImageCount < afterImageCountDefault)
        {
            // Instantiate Player Head AfterImage
            SpriteRenderer afterImageTop = Instantiate(afterImageSRTop, transform.position, quaternion.identity);
            afterImageTop.sprite = spriteRendererTop.sprite;
            afterImageTop.transform.localScale = transform.localScale;
            afterImageTop.color = afterImageColor;
            // Instantiate Player Bottom AfterImage
            SpriteRenderer afterImageBottom = Instantiate(afterImageSRBottom, transform.position, quaternion.identity);
            afterImageBottom.sprite = spriteRendererBottom.sprite;
            afterImageBottom.transform.localScale = transform.localScale;
            afterImageBottom.color = afterImageColor;

            Destroy(afterImageTop.gameObject, afterImageLifetime);
            Destroy(afterImageBottom.gameObject, afterImageLifetime);
            yield return new WaitForSeconds(timeBetweenAfterImages);
            afterImageCount++;
        }
    }

    public bool GetOnWall()
    {
        return onWall;
    }

    public bool GetGrapplingUnlocked()
    {
        return grapplingUnlocked;
    }

    public void enableWallJump()
    {
        wallClimbingUnlocked = true;
    }

    public void enableGrappling()
    {
        grapplingUnlocked = true;
        if (grapplingHookGameobject != null) { grapplingHookGameobject.SetActive(true); }
    }

    public void enableDash()
    {
        dashUnlocked = true;
        if (dashingEyesGameObject != null) { dashingEyesGameObject.SetActive(true); }
    }

    public void jumpedOffTheRope()
    {
        canDash = true;
        jumpedOffRope = true;
    }

    public void SetCanDash(bool trueOrFalse)
    {
        canDash = trueOrFalse;
    }

    public IEnumerator cannotMove(float timeBeforeCanMoveAgain, bool Unlocking)
    {
        if (Unlocking)
        {
            UnlockingSomething = true;
        }
        rb.velocity = new Vector3(0, 0, 0);
        canMove = false;
        yield return new WaitForSeconds(timeBeforeCanMoveAgain);
        UnlockingSomething = false;
        canMove = true;

    }
}
