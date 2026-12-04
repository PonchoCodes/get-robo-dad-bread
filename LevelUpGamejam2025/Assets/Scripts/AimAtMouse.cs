using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Diagnostics;
using UnityEngine.UIElements;

public class AimAtMouse : MonoBehaviour
{
    PlayerMovement playerMovement;
    GrapplingHook grapplingHook;
    // Start is called before the first frame update
    void Awake()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        grapplingHook = FindFirstObjectByType<GrapplingHook>();
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 aimDirection = (mousePosition - transform.position).normalized;
        //Gets angle in degrees by converting to radians and then degrees.
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

        if (aimDirection.x < -0.04 && !grapplingHook.GetOnRope())
        {
            if (!playerMovement.GetOnWall()) {playerMovement.FlipLeft();}
            transform.localScale = new Vector3(-1, -1, 0);
            transform.eulerAngles = new Vector3(0, 0, angle);  
        }
        else if (aimDirection.x > 0.2 && !grapplingHook.GetOnRope())
        {
            if (!playerMovement.GetOnWall()) {playerMovement.FlipRight();}
            transform.localScale = new Vector3(1, 1, 0);
            transform.eulerAngles = new Vector3(0, 0, angle);    
        }
    }
}
