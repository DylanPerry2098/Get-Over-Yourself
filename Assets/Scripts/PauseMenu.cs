using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using UnityEngine.XR;
using Cursor = UnityEngine.Cursor;

public class PauseMenu : MonoBehaviour
{
    [Header("Audio")] 
    public AudioSource audioSource;
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonPress;

    [Header("Input Handler")]
    public InputHandler inputHandler;
    
    [Header("Main Pause Screen")] 
    public Canvas mainPause;

    [Header("Menu Confirm Screen")]
    public Canvas menuConfirm;

    [FormerlySerializedAs("quitConfirm")] [Header("Quit Confirm Screen")]
    public Canvas desktopConfirm;
    
    private void Awake()
    {
        buttonHover.LoadAudioData();
        buttonPress.LoadAudioData();
    }

    public void Start()
    {
        UnPauseGame();
    }

    public void Update()
    {
        HandleEscape();
    }

    public void HandleEscape()
    {
        if (!inputHandler.WantsToEsc())
        {
            return;
        }
        if (!mainPause.enabled && !menuConfirm.enabled && !desktopConfirm.enabled)
        {
            PauseGame();
        }
        else
        {
            UnPauseGame();
        }
    }

    public void PauseGame()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inputHandler.AllowMouseMovement(false);
        inputHandler.AllowGrapple(false);

        mainPause.enabled = true;
        Time.timeScale = 0;
        
    }

    public void UnPauseGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inputHandler.AllowMouseMovement(true);
        inputHandler.AllowGrapple(true);
        
        Time.timeScale = 1;
        mainPause.enabled = false;
        menuConfirm.enabled = false;
        desktopConfirm.enabled = false;
    }

    public void OnResumePressed()
    {
        UnPauseGame();
    }

    public void OnFirstMenuPressed()
    {
        mainPause.enabled = false;
        menuConfirm.enabled = true;
        desktopConfirm.enabled = false;
    }
    
    public void OnFirstDesktopPressed()
    {
        mainPause.enabled = false;
        menuConfirm.enabled = false;
        desktopConfirm.enabled = true;
    }

    public void OnBackButtonPressed()
    {
        mainPause.enabled = true;
        menuConfirm.enabled = false;
        desktopConfirm.enabled = false;
    }

    public void OnSecondMenuPressed()
    {
        SceneManager.LoadScene(0);
    }
    
    public void OnSecondDesktopPressed()
    {
        Application.Quit();
    }

    // <------ AUDIO ------>
    public void OnButtonHover()
    {
        Debug.Log("Pointer Hover");
        PlayClip(buttonHover);
    }

    public void OnButtonPress()
    {
        PlayClip(buttonPress);
    }
    
    private void PlayClip(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.time = 0.2f;
        audioSource.Play();
    }
}
