using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeStation : MonoBehaviour
{
    Animator anim;
    SpriteRenderer[] playerSRs;
    PlayerMovement playerMovement;
    ParticleController[] particleControllers;
    [SerializeField] Color playerDefaultColor;
    [SerializeField] Color playerTransparentColor;
    [SerializeField] float timeUpgrading;
    [SerializeField] float timeBufferForPlayerTransparency;
    [SerializeField] float bufferBeforeSettingPlayerToTransparent;
    [SerializeField] Transform playerPositionWhilstUpgrading;
    [SerializeField] RectTransform upgradePanel;
    [SerializeField] Sprite upgradedPlayerSprite;
    private bool hasBeenUsed = false;

    [Header("Upgrade")]
    [SerializeField] bool isWallClimbingUpgrade;
    [SerializeField] bool isGrapplingUpgrade;
    [SerializeField] bool isDashUpgrade;
    [SerializeField] float timeBeforeShowingUpgrade = 0.5f;

    [Header("Audio")]
    [SerializeField] AudioClip SFXunlockPowerup;
    [SerializeField] AudioClip SFXpipes;
    [SerializeField] AudioClip SFXsteam;
    AudioManager audioManager;

    void Awake()
    {
        anim = gameObject.GetComponent<Animator>();
        particleControllers = gameObject.GetComponentsInChildren<ParticleController>();
        audioManager = FindAnyObjectByType<AudioManager>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        //Player on top of the upgrade station
        if (other.tag == "Player" && !hasBeenUsed)
        {
            //Set animation
            anim.SetTrigger("playerUpgrade");

             
            //Play sfx
            audioManager.createSFX(SFXpipes, Camera.main.transform, 1);
            audioManager.createSFXDestroyAfterXSeconds(SFXsteam, Camera.main.transform, 0.7f, timeUpgrading);
            // Get player references
            playerSRs = other.GetComponentsInChildren<SpriteRenderer>();
            playerMovement = other.GetComponent<PlayerMovement>();

            StartCoroutine(playerMovement.cannotMove(timeUpgrading, true));

            //Reset player position on top of pipe
           
            Debug.Log(other.GetComponentInParent<Rigidbody2D>());
            other.transform.position = new Vector3(playerPositionWhilstUpgrading.transform.position.x, playerPositionWhilstUpgrading.transform.position.y, other.transform.position.z);
            other.GetComponentInParent<Rigidbody2D>().velocity = new Vector3(0, 0, 0);

           
            // Create particles
            foreach (ParticleController particleScript in particleControllers)
            {
                particleScript.InitializeParticle();
            }

            StartCoroutine(powerOffUpgradeStation());
            StartCoroutine(setPlayerTransparent(bufferBeforeSettingPlayerToTransparent));

        }
    }

    IEnumerator powerOffUpgradeStation()
    {

        yield return new WaitForSeconds(timeUpgrading);


        anim.SetTrigger("finishUpgrade");
        foreach (ParticleController particleScript in particleControllers)
        {
            Debug.Log("Particle destroying");
            particleScript.DestroyParticle(0);
        }

        yield return new WaitForSeconds(timeBufferForPlayerTransparency);
        foreach (SpriteRenderer playerSR in playerSRs)
        {
            playerSR.color = playerDefaultColor;
        }
        // player movement gets reenabled from within the playerMovement script automatically
        hasBeenUsed = true;
        audioManager.createSFX(SFXunlockPowerup, Camera.main.transform, 1);

        // Select which upgrade you want to add in
        if (isWallClimbingUpgrade)
        {
            StartCoroutine(wallJumpUpgrade());
        }

        if (isGrapplingUpgrade)
        {
            StartCoroutine(grapplingHookUpgrade());
        }

        if (isDashUpgrade)
        {
            StartCoroutine(dashUpgrade());
        }

    }

    IEnumerator setPlayerTransparent(float timeBeforehand)
    {
        yield return new WaitForSeconds(timeBeforehand);
        foreach (SpriteRenderer playerSR in playerSRs)
        {
            playerSR.color = playerTransparentColor;
        }
    }

    IEnumerator wallJumpUpgrade()
    {
        playerMovement.enableWallJump();

        foreach (SpriteRenderer playerSR in playerSRs)
        {
            if (playerSR.tag == "PlayerHead")
            {
                playerSR.sprite = upgradedPlayerSprite;
            }
        }
        yield return new WaitForSeconds(timeBeforeShowingUpgrade);
        upgradePanel.gameObject.SetActive(true);
        Time.timeScale = 0;
    }

    IEnumerator grapplingHookUpgrade()
    {
        playerMovement.enableGrappling();


        yield return new WaitForSeconds(timeBeforeShowingUpgrade);
        upgradePanel.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    
    IEnumerator dashUpgrade()
    {
        playerMovement.enableDash();

       
        yield return new WaitForSeconds(timeBeforeShowingUpgrade);
        upgradePanel.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
}
