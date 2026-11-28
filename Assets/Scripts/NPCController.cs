using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class NPCController : MonoBehaviour
{
    private bool isSpeaking;
    private int currentLineIndex;
    [SerializeField] private GameObject triggerText;
    private Canvas dialogueBox;
    private TextMeshProUGUI shownText;
    private List<string> testText = new() {"hi", "how are you", "goodbye"};
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpeaking = false;
        currentLineIndex = 0;
        triggerText = GameObject.Find("TriggerText");
        dialogueBox = GetComponentInChildren<Canvas>();
        shownText = dialogueBox.GetComponentInChildren<TextMeshProUGUI>();
        dialogueBox.gameObject.SetActive(false);
        shownText.text = testText[0];
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(dialogueBox.name);
        //dialogueBox.text = testText[currentLineIndex];
        Debug.Log(testText[currentLineIndex]);
        if (Keyboard.current != null && Keyboard.current.enterKey.isPressed && isSpeaking)
        {
            currentLineIndex += 1;
        }
    }

    public void TriggerSpeaking()
    {
        dialogueBox.gameObject.SetActive(true);
        isSpeaking = true;
    }
}
