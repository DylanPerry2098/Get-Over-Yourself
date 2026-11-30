using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTriggerManager : MonoBehaviour
{
    public GameObject player;
    
    private string _npcTag = "NPC";
    private int _npcToPlayerDist = 4;
    
    private Camera _mainCamera;
    private GameObject _selectedNpc;
    private NPCController _npcScript;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        // checks I have to do with the new input system
        if (Mouse.current != null)
        {
            // send out a ray cast from the mouse position
            var ray = _mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            bool isWithinDist = Physics.Raycast(ray, out hit, maxDistance: _npcToPlayerDist);
            
            // if it hits something, check that the object is an NPC
            if (isWithinDist)
            {
                var selection = hit.transform;
                if (selection.CompareTag(_npcTag))
                {
                    // if it is an NPC, get the object and its controller script
                    _selectedNpc = selection.gameObject;
                    _npcScript = _selectedNpc.GetComponent<NPCController>();
                    if (_npcScript != null)
                    {
                       _npcScript.RotateTowardPlayer(player.transform.position);
                       Debug.Log(_selectedNpc.name);
                        // then show "Press T to talk" above the NPC
                        _npcScript.ShowTriggerText(true);
                        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
                        {
                            // if the player presses T, the dialogue begins
                            _npcScript.TriggerSpeaking(true);
                        }
                    }
                }
            }

            // get rid of the text above the NPC when the player is too far away/not looking
            if (!isWithinDist && _selectedNpc != null)
            {
                _npcScript.ShowTriggerText(false);
                _selectedNpc = null;
            }
        }

    }
}
