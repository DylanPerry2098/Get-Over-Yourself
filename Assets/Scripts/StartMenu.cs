using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class StartMenu : MonoBehaviour
{
    public InputHandler inputHandler;
    
    public Canvas start;
    public Canvas credits;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonPress;

    private void Awake()
    {
        buttonHover.LoadAudioData();
        buttonPress.LoadAudioData();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inputHandler.AllowMouseMovement(false);
        inputHandler.AllowGrapple(false);
        
        credits.enabled = false;
        audioSource.volume = 1f;
        
    }

    public void OnButtonHover()
    {
        Debug.Log("Pointer Hover");
        PlayClip(buttonHover);
    }

    public void OnButtonPress()
    {
        PlayClip(buttonPress);
    }

    public void NewGame()
    {
        PlayClip(buttonPress);
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inputHandler.AllowMouseMovement(true);
        inputHandler.AllowGrapple(true);
        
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

    private void PlayClip(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.time = 0.2f;
        audioSource.Play();
    }
}
