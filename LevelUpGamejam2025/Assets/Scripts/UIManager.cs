using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] RectTransform PausedPanel;

    void Update()
    {
        if(PausedPanel != null) {pauseTheGame();}    
    }
    void pauseTheGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab))
        {
            PausedPanel.gameObject.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void resumeTheGame()
    {
            PausedPanel.gameObject.SetActive(false);
            Time.timeScale = 1;
    }
    
}
