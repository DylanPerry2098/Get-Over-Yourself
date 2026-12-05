using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    [Header("Audio")] 
    public AudioSource audioSource;
    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonPress;
    
    [Header("Main Pause Screen")] 
    public Canvas mainPause;

    [Header("Menu Confirm Screen")]
    public Canvas menuConfirm;

    [Header("Quit Confirm Screen")]
    public Canvas quitConfirm;
    
    private void Awake()
    {
        buttonHover.LoadAudioData();
        buttonPress.LoadAudioData();
    }

    public void Start()
    {
        mainPause.enabled = false;
        menuConfirm.enabled = false;
        quitConfirm.enabled = false;
    }

    public void Update()
    {
        
    }

    public void CheckForPause()
    {
        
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
    
    private void PlayClip(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.time = 0.2f;
        audioSource.Play();
    }
}
