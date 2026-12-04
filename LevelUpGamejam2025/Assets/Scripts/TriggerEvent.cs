using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{

    public UnityEvent triggerEvent;
    public UnityEvent triggerEventLeft;
    public UnityEvent actualEventAction;
    public UnityEvent firstCutSceneEnd;
    PlayerMovement playerMovement;

    [SerializeField] bool isFirstCutscene;
    bool hasHappened;
    bool inBoundry;

  void Awake()
  {
     playerMovement = FindAnyObjectByType<PlayerMovement>();
  }

  // Update is called once per frame
  void Update()
    {
        if (inBoundry && Input.GetKeyDown(KeyCode.E)) { actualEventAction.Invoke(); }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && !isFirstCutscene)
        {
            triggerEvent.Invoke();
            inBoundry = true;
        }
        if (collision.tag == "Player" && isFirstCutscene && !hasHappened)
        {
            triggerEvent.Invoke();
            inBoundry = true;
            hasHappened = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            triggerEventLeft.Invoke();
            inBoundry = false;
        }
    }


    public void firstCameraCutscene()
    {
        StartCoroutine(firstCameraCutCoroutine());
        playerMovement.cannotMove(15, true);
    }

    IEnumerator firstCameraCutCoroutine()
    {
        yield return new WaitForSeconds(15f);
        firstCutSceneEnd.Invoke();
    }
   
}
