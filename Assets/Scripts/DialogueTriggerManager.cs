using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTriggerManager : MonoBehaviour
{
    [SerializeField] private string npcTag = "NPC";
    private int npcToPlayerDist = 3;

    private Camera mainCamera;
    private GameObject selectedNPC;
    private NPCController npcScript;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null)
        {
            var ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance: npcToPlayerDist))
            {
                var selection = hit.transform;
                if (selection.CompareTag(npcTag))
                {
                    Debug.Log(selection.tag);
                    selectedNPC = selection.gameObject;
                    npcScript = selectedNPC.GetComponent<NPCController>();
                    if (Keyboard.current != null && Keyboard.current.tKey.isPressed && npcScript != null)
                    {
                        Debug.Log("Speaking");
                        npcScript.TriggerSpeaking();
                    }
                }
            }
        }

    }
}
