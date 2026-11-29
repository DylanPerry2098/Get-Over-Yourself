using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTriggerManager : MonoBehaviour
{
    [SerializeField] private string npcTag = "NPC";
    [SerializeField] private GameObject player;
    
    private int npcToPlayerDist = 4;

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
        // checks I have to do with the new input system
        if (Mouse.current != null)
        {
            // send out a ray cast from the mouse position
            var ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            bool isWithinDist = Physics.Raycast(ray, out hit, maxDistance: npcToPlayerDist);
            
            // if it hits something, check that the object is an NPC
            if (isWithinDist)
            {
                var selection = hit.transform;
                if (selection.CompareTag(npcTag))
                {
                    // if it is an NPC, get the object and its controller script
                    selectedNPC = selection.gameObject;
                    npcScript = selectedNPC.GetComponent<NPCController>();
                    if (npcScript != null)
                    {
                       npcScript.RotateTowardPlayer(player.transform.position);
                       Debug.Log(selectedNPC.name);
                        // then show "Press T to talk" above the NPC
                        npcScript.ShowTriggerText(true);
                        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
                        {
                            // if the player presses T, the dialogue begins
                            npcScript.TriggerSpeaking(true);
                        }
                    }
                }
            }

            // get rid of the text above the NPC when the player is too far away/not looking
            if (!isWithinDist && selectedNPC != null)
            {
                npcScript.ShowTriggerText(false);
                selectedNPC = null;
            }
        }

    }
}
