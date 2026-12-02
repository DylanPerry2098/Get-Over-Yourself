using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class StartMenu : MonoBehaviour
{
    public Canvas start;
    public Canvas credits;

    private void Start()
    {
        credits.enabled = false;
    }

    public void NewGame()
    {
        // load the game scene
        SceneManager.LoadScene(1);
    }

    public void EnterCredits()
    {
        start.enabled = false;
        credits.enabled = true;
    }

    public void LeaveCredits()
    {
        start.enabled = true;
        credits.enabled = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
