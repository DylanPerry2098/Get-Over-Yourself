using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class NPCController : MonoBehaviour
{
    private bool isSpeaking;
    private int currentLineIndex;
    private TextMeshPro triggerText;
    private Canvas dialogueBox;
    private TextMeshProUGUI shownText;
    private List<string> testText = new() {"hi", "how", "are", "you", "goodbye"};
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpeaking = false;
        currentLineIndex = 0; 
        triggerText = GetComponentInChildren<TextMeshPro>();
        dialogueBox = GetComponentInChildren<Canvas>();
        shownText = dialogueBox.GetComponentInChildren<TextMeshProUGUI>();
        triggerText.enabled = false;
        dialogueBox.gameObject.SetActive(false);
        shownText.text = testText[0];
    }

    // Update is called once per frame
    void Update()
    {
        shownText.text = testText[currentLineIndex];
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && isSpeaking)
        {
            if (currentLineIndex + 1 < testText.Count)
            {
                currentLineIndex += 1;
            }
            else
            {
                TriggerSpeaking(false);
            }
        }
    }

    public void TriggerSpeaking(bool trigger)
    {
        dialogueBox.gameObject.SetActive(trigger);
        isSpeaking = trigger;
        currentLineIndex = 0;
    }

    public void ShowTriggerText(bool show)
    {
        triggerText.enabled = !isSpeaking && show;
    }

    public void RotateTowardPlayer(Vector3 playerPos)
    {
        Vector3 direction = playerPos - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction) 
                             * Quaternion.Euler(0f, -90f, 0f); // REMOVE ONCE MODEL IS IMPORTED
    }
}
