using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GrapplingHook : MonoBehaviour
{   
    [Header("Rope")]
    [SerializeField] float defaultGrappleLength;
    [SerializeField] float grappleLength;
    [SerializeField] LayerMask grappleLayer;
    [SerializeField] LineRenderer rope;
    [SerializeField] Transform ropeCreationPoint;
    [SerializeField] float maxRopeLength = 12f;
    [SerializeField] float minRopeLength = 2f;
    [SerializeField] float ropeLifetime = 0f;
    Vector3 grapplePoint;
    DistanceJoint2D joint;
    [SerializeField] bool cooldown = false;
    private bool onRope = false;

    [Header("Player")]
    [SerializeField] float maxGrapplingDistance = 20f;
    [SerializeField] float grapplingCooldown = 4f;
    [SerializeField] float ropeShorteningSpeed = 2f;
    [SerializeField] GameObject playerHead;
    [SerializeField] GameObject playerBottom;
    private Vector3 lookAtDirection;

    [Header("Boost")]
    [SerializeField] float horizontalBoostMultiplier = 2f;
    [SerializeField] float verticalBoostMultiplier = 2f;
    [SerializeField] float baseXSpeed = 2f;
    [SerializeField] float baseYSpeed = 2f;
    [SerializeField] float xSpeedFraction = 0.2f;
    [SerializeField] float ySpeedFraction = 0.2f;
    [SerializeField] float minRopeTimeToBoost = 0.2f;

    [Header("Audio")]
    [SerializeField] float pitchVariance = 0.3f;
    [SerializeField] AudioClip SFXShootRope;
    [SerializeField] AudioClip SFXDestroyRope;
    AudioManager audioManager;


    //References
    PlayerMovement playerMovement;
   
    private void Awake()
    {
         audioManager = FindAnyObjectByType<AudioManager>();
    }
    void Start()
    {
        joint = gameObject.GetComponent<DistanceJoint2D>();
        playerMovement = gameObject.GetComponent<PlayerMovement>();
        joint.enabled = false;
        rope.enabled = false;
        StartCoroutine("RunGrapplingMechanics");
    }

    // Update is called once per frame
    void Update()
    {
        if (playerMovement.GetGrapplingUnlocked())
        {
            RunGrapplingMechanics();
            RopeShortening();
            LookAtGrappling();    
        }
    }

    void RunGrapplingMechanics()
    {
        if (cooldown == false)
        {
            if (Input.GetMouseButtonDown(0))
            {
                ropeLifetime = 0;
                Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 origin = Camera.main.transform.position;
                Vector2 direction = ((Vector2)mouseWorldPos - origin).normalized;
                RaycastHit2D hit = Physics2D.Raycast
                (
                    origin: origin,
                    direction: direction,
                    distance: Mathf.Infinity,
                    layerMask: grappleLayer
                );
                //Checks if the thing we hit is actually a thing
                if (hit.collider != null && hit.distance < maxGrapplingDistance)
                {
                    grapplePoint = hit.point;
                    grapplePoint.z = 0;
                    //Sets the anchor of the grappling hook to the grapple points location which is on the mouse
                    joint.connectedAnchor = grapplePoint;
                    joint.enabled = true;
                    joint.distance = grappleLength;
                    rope.enabled = true;
                    UpdateRopePosition();
                    onRope = true;
                    StartCoroutine(ropeLifetimeTracker());
                    audioManager.createSFXWithVariedPitch(SFXShootRope, Camera.main.transform, 1f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance));
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                DestroyRope();
            }

            if (rope.enabled)
            {
                UpdateRopePosition();
            }
        }
    }

    void RopeShortening()
    {
        if (Input.GetKey(KeyCode.Space) && onRope || Input.GetKey(KeyCode.W) && onRope || Input.GetKey(KeyCode.UpArrow) && onRope)
        {
            grappleLength -= Time.deltaTime * ropeShorteningSpeed;
        }

        if (Input.GetKey(KeyCode.S) && onRope|| Input.GetKey(KeyCode.DownArrow) && onRope)
        {
            grappleLength +=  Time.deltaTime * ropeShorteningSpeed;
        }
        grappleLength = Mathf.Clamp(grappleLength, minRopeLength, maxRopeLength);
        joint.distance = grappleLength;
    }

    void ResetCooldown()
    {
        cooldown = false;
    }

    void UpdateRopePosition()
    {
        //Renders the rope
        rope.SetPosition(0, grapplePoint);
        rope.SetPosition(1, ropeCreationPoint.position);
    }

    public void DestroyRope()
    {
        playerMovement.jumpedOffTheRope();
        grappleLength = defaultGrappleLength;
        joint.enabled = false;
        rope.enabled = false;
        cooldown = true; // Exits out of the rope mechanics loop
        Invoke("ResetCooldown", grapplingCooldown);

        if (playerMovement != null && ropeLifetime > minRopeTimeToBoost) { playerMovement.launchPlayer(horizontalBoostMultiplier, verticalBoostMultiplier, baseXSpeed, baseYSpeed, xSpeedFraction, ySpeedFraction); }
        onRope = false;

        // Rotate player back (Considering an overhaul where I add a way to check the direction the player should be facing where I dont rely on the local scale of the player empty)
        playerBottom.transform.localScale = new Vector3(1, 1, 0);
        playerHead.transform.localScale = new Vector3(1, 1, 0);
        playerHead.transform.eulerAngles = new Vector3(0, 0, 0);
        playerBottom.transform.eulerAngles = new Vector3(0, 0, 0);
        audioManager.createSFXWithVariedPitch(SFXDestroyRope, Camera.main.transform, 1f, UnityEngine.Random.Range(1 - pitchVariance, 1 + pitchVariance)); 
    }

    public void LookAtGrappling()
    {
        Vector2 lookAtOrigin = Camera.main.transform.position;
        Vector2 direction = ((Vector2)grapplePoint - lookAtOrigin).normalized;
        lookAtDirection = direction;
        //Gets angle in degrees by converting to radians and then degrees.
        float angle = Mathf.Atan2(lookAtDirection.y, lookAtDirection.x) * Mathf.Rad2Deg;

        // Considering making these a function where I just pass in the game object.
        // Player Head: If im on the rope stare at the rope location 
        if (lookAtDirection.x < -0.04 && onRope)
        {
            if (!playerMovement.GetOnWall()) { playerMovement.FlipLeft(); }
            playerHead.transform.localScale = new Vector3(-1, -1, 0);
            playerHead.transform.eulerAngles = new Vector3(0, 0, angle);
        }
        else if (lookAtDirection.x > 0.2 && onRope)
        {
            if (!playerMovement.GetOnWall()) { playerMovement.FlipRight(); }
            playerHead.transform.localScale = new Vector3(1, 1, 0);
            playerHead.transform.eulerAngles = new Vector3(0, 0, angle);
        }

         // Player Bottom: If im on the rope stare at the rope location 
        if (lookAtDirection.x < -0.04 && onRope)
        {
            if (!playerMovement.GetOnWall()) { playerMovement.FlipLeft(); }
            playerBottom.transform.localScale = new Vector3(-1, -1, 0);
            playerBottom.transform.eulerAngles = new Vector3(0, 0, angle);
        }
        else if (lookAtDirection.x > 0.2 && onRope)
        {
            if (!playerMovement.GetOnWall()) { playerMovement.FlipRight(); }
            playerBottom.transform.localScale  = new Vector3(1, 1, 0);
            playerBottom.transform.eulerAngles = new Vector3(0, 0, angle);
        }
    }

    IEnumerator ropeLifetimeTracker()
    {
        while (onRope)
        {
            ropeLifetime += 1 * Time.deltaTime;
            yield return null;
        }
    }
    //Getters
    public bool GetOnRope()
    {
        return onRope;
    }
   
}
