using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class disableOnClick : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
        {
            gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
