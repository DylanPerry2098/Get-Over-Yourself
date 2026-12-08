using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;

public class NPCController : MonoBehaviour
{
    public PlayerController playerScript;
    
    private TextMeshPro triggerText; 
    [SerializeField] Canvas dialogueBox;
    TextMeshProUGUI shownText;

    [SerializeField] public bool rotateTowardsPlayer = true; 
    
    // manually input the dialogue
    [SerializeField, TextArea(2, 5)] private string[] dialogueLines;
    public bool isSpeaking { get; private set; }
    private int currentLineIndex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpeaking = false;
        currentLineIndex = 0; 
        triggerText = GetComponentInChildren<TextMeshPro>();
        dialogueBox = Instantiate(dialogueBox);
        shownText = dialogueBox.GetComponentInChildren<TextMeshProUGUI>();
        triggerText.enabled = false;
        dialogueBox.gameObject.SetActive(false);
        shownText.text = dialogueLines[0];

        if (playerScript == null)
        {
            playerScript = FindAnyObjectByType<PlayerController>(); // Fallback
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        // show the current line of dialogue
        shownText.text = dialogueLines[currentLineIndex]; 
        
        // progress the dialogue when pressing Enter
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && isSpeaking)
        {
            if (currentLineIndex + 1 < dialogueLines.Length)
            {
                currentLineIndex += 1;
            }
            else 
            {
                // if there are no more lines, end interaction
                TriggerSpeaking(false);
            }
        }
    }

    public void TriggerSpeaking(bool trigger)
    {
        dialogueBox.gameObject.SetActive(trigger);
        isSpeaking = trigger;
        currentLineIndex = 0;
        playerScript.TriggerInteract(trigger);
    }

    public void ShowTriggerText(bool show)
    {
        triggerText.enabled = !isSpeaking && show;
    }

    public void RotateTowardPlayer(Vector3 playerPos)
    {
        if (!rotateTowardsPlayer)
        {
            return; // Signs shouldn't rotate towards player.
        }
        Vector3 direction = playerPos - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction) 
                             * Quaternion.Euler(0f, -90f, 0f); // REMOVE ONCE MODEL IS IMPORTED
    }
}
