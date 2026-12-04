using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class SceneManagerCode : MonoBehaviour
{
    [SerializeField] public bool gameIsInEnglish;
    [SerializeField] public bool gameIsInSpanish;
    public void LoadMainMenu()
    {
        if (gameIsInEnglish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
        }
        else if (gameIsInSpanish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(3);
            Time.timeScale = 1;
        }

    }

    public void LoadGame()
    {
        if (gameIsInEnglish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(1);
            Time.timeScale = 1;
        }
        else if (gameIsInSpanish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(4);
            Time.timeScale = 1;
        }
    }

    public void LoadIntro()
    {
        if (gameIsInEnglish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(2);
            Time.timeScale = 1;
        }
        else if (gameIsInSpanish)
        {
            //Loads Game Scene
            SceneManager.LoadScene(5);
            Time.timeScale = 1;
        }
    }

    public void setGameToSpanish()
    {
        gameIsInSpanish = true;
        gameIsInEnglish = false;
        Invoke("LoadMainMenu", 1f);
    }

    public void setGameToEnglish()
    {
        gameIsInSpanish = false;
        gameIsInEnglish = true;
        Invoke("LoadMainMenu", 1f);
    }
}
