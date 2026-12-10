using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public event Action GrappleStarted;
    public event Action GrappleEnded;

    [Header("Objects")] public CharacterController controller;
    public Animator animator;
    public Camera camera;
    public InputHandler inputHandler;
    
    // fields for dialogue
    private string _npcTag = "NPC";
    private int _npcToPlayerDist = 4;
    private GameObject _selectedNpc;
    private NPCController _npcScript;
    public bool isInteracting { get; private set; }
    
    [Header("Controls")] public float playerSpeed = 5.0f;
    public float jumpHeight = 10f;
    public float gravityMultiplier = 3.0f;
    public float maxFallSpeed = -25f;
    public Vector3 velocity;
    
    [Header("Grapple")]
    private const float TetherMinLength = 1f;
    private const float TetherMaxLength = 20f;
    private const float TetherShootLength = 15f;
    private const float TetherRetractExtendSpeed = 10f;
    private const float TetherShootPauseSeconds = 0.1f;
    private const float AimAssistRadius = 3f;
    private readonly Color _maxTensionColor = Color.mediumPurple;
    private readonly Color _slackColor = Color.softYellow;
    private const float TetherLengthToFullSlack = 2.5f;
    
    private Ray _tetherRaycast;
    private LineRenderer _lineRenderer;
    private Material _lineMaterial;
    
    private float _tetherCurrentLength;
    private float _distanceToGrapplePoint;
    private Vector3 _grapplePoint;
    private bool _tetherExtending;
    private Vector3 _lastFrameVelocity;
    private PullableCrystal _pullable;
    private Vector3 _grappleLocalOffset;
    
    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource airWooshAudioSource;
    [SerializeField] private AudioSource reelAudioSource;
    
    [SerializeField] private RandomAudioClip crystalChimeRandomClip;
    [SerializeField] private RandomAudioClip tetherThrowRandomClip;
    [SerializeField] private RandomAudioClip tetherUnthrowRandomClip;
    
    [SerializeField] private SurfaceAudioComponent footstepAudio;
    [SerializeField] private SurfaceAudioComponent jumpAudio;
    [SerializeField] private SurfaceAudioComponent landAudio;

    [SerializeField] private Canvas playerUI;
    
    [Header("Smoothing")]
    // [Range(0, 1)] 
    // public float speedDampTime = 0.1f;
    // [Range(0, 1)] 
    // public float velocityDampTime = 0.9f;
    // [Range(0, 1)] 
    // public float rotationDampTime = 0.2f;
    [Range(0, 1)]
    public float airControl = 0.75f;

    [Header("State Machine")] public StateMachine movementSm;

    public IdleState idleState;
    public MoveState moveState;
    public JumpState jumpState;
    public FallState fallState;
    public InteractState interactState;
    public SwingState swingState;
    [HideInInspector] public float gravityValue = -9.8f;
    [HideInInspector] public Vector3 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Instantiate(playerUI);
        _tetherCurrentLength = TetherMaxLength;
        camera = GetComponentInChildren<Camera>();
        _lineRenderer = GetComponent<LineRenderer>();
        _lineMaterial = _lineRenderer.material;
        _lineRenderer.enabled = false;
        
        _tetherRaycast = new Ray(transform.position, camera.transform.forward);
        
        velocity.y = -2.0f;
        movementSm.Initialize(idleState);
    }

    private void Update()
    {
        // Update the location of the thether (since it's not made for a movable object)
        if (_pullable != null && Time.deltaTime > 0f)
        {
            _grapplePoint = _pullable.transform.TransformPoint(_grappleLocalOffset);
        }   
        
        // Update line render visuals
        if (_lineRenderer.enabled)
        {
            _distanceToGrapplePoint = (transform.position - _grapplePoint).magnitude;
            UpdateLineColor();
            _lineRenderer.SetPosition(0, transform.position);
            if (_tetherExtending)
            {
                ExtendTether();
            }
            else
            {
                _lineRenderer.SetPosition(1, _grapplePoint);
            }
        }

        // Handle slowmo
        if (Time.timeScale != 0f)
        {
            Time.timeScale = inputHandler.WantsToSlowmo() ? 0.2f : 1.0f;
        }

        // Grapple controls
        if (inputHandler.WantsToGrapple())
        {
            ToggleGrapple();
        }

        if (inputHandler.WantsToRetract())
        {
            ExtendOrRetract(-Time.deltaTime * TetherRetractExtendSpeed);
            reelAudioSource.pitch = 1f;
        } else if (inputHandler.WantsToExtend())
        {
            ExtendOrRetract(Time.deltaTime * TetherRetractExtendSpeed);
            reelAudioSource.pitch = -3f;
        }
        else
        {
            reelAudioSource.volume = 0f;
        }

        LeashSelf();

        float volume = velocity.magnitude < 8f ? 0f : (velocity.magnitude-8f) / 20f;
        
        SetAirWooshAudioVolume(volume);

        _lastFrameVelocity = velocity;
    }

    private void UpdateLineColor()
    {
        _lineMaterial.color = Color.Lerp(_maxTensionColor, _slackColor, (_tetherCurrentLength - _distanceToGrapplePoint)/TetherLengthToFullSlack);
    }

    public void ToggleGrapple()
    {
        if (_lineRenderer.enabled)
        {
            _grapplePoint = Vector3.negativeInfinity;
            _lineRenderer.enabled = false;
            _tetherExtending = false;
            audioSource.PlayOneShot(tetherUnthrowRandomClip.GetClip(), 0.6f);
            reelAudioSource.Stop();
            _pullable = null;
            GrappleEnded?.Invoke();
            return;
        }
        _tetherRaycast.origin = transform.position;
        _tetherRaycast.direction = camera.transform.forward;
        // Debug.DrawRay(transform.position, _tetherRaycast.direction * TetherMaxLength, Color.red);

        if (!SearchForGrapplePoint(out _grapplePoint) || (_grapplePoint - transform.position).magnitude > TetherMaxLength)
        {
            return;
        }

        _pullable = null;
        var nearby = new Collider[4];
        int n = Physics.OverlapSphereNonAlloc(_grapplePoint, 0.5f, nearby, 1 << 6);
        for (int i = 0; i < n; i++)
        {
            if (nearby[i].attachedRigidbody != null &&
                nearby[i].attachedRigidbody.TryGetComponent(out _pullable))
            {
                _grappleLocalOffset = _pullable.transform.InverseTransformPoint(_grapplePoint);
                break;
            }
        }

        audioSource.PlayOneShot(tetherThrowRandomClip.GetClip(), 0.6f);
        reelAudioSource.Play();
        reelAudioSource.volume = 0f;
        AudioSource.PlayClipAtPoint(crystalChimeRandomClip.GetClip(), _grapplePoint);
        _lineRenderer.enabled = true;
        _tetherExtending = true;
        GrappleStarted?.Invoke();
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, transform.position);
        _tetherCurrentLength = (_grapplePoint - transform.position).magnitude;
        if (Time.timeScale == 0f)
        {
            return;
        }
        Time.timeScale = 0f;
        StartCoroutine(PauseGame(TetherShootPauseSeconds));
    }

    private bool SearchForGrapplePoint(out Vector3 grapplePoint)
    {
        grapplePoint = Vector3.zero;

        Vector3 searchEndPoint;
        
        if (Physics.Raycast(_tetherRaycast, out RaycastHit hit, TetherShootLength, 1 | 1 << 6))
        {
            if (hit.collider.gameObject.layer == 6)
            { // We hit a crystal, so return the hit point as is.
                grapplePoint = hit.point;
                return true;
            }
            
            if (SearchInSphereForCollider(out Collider c, hit.point, 1 << 6))
            { // There's a collider in range at the hit point, so return that.
                grapplePoint = c.gameObject.transform.position;
                return true;
            }

            searchEndPoint = hit.point; 
        }
        else
        {
            searchEndPoint = gameObject.transform.position + (_tetherRaycast.direction * TetherShootLength);
        }
        
        // Finally, try an iterative search from player to end point for last aim assist check.
        Vector3 searchPoint = gameObject.transform.position;
        Vector3 searchDirection = _tetherRaycast.direction;

        int searchSteps = (int) ( (searchPoint - searchEndPoint).magnitude / AimAssistRadius );
        
        for (int i = 0; i < searchSteps; i++)
        {
            searchPoint += searchDirection * (AimAssistRadius * 2);
            if (SearchInSphereForCollider(out Collider c, searchPoint, 1 << 6))
            {
                grapplePoint = c.gameObject.transform.position;
                return true;
            }
        }
        
        return false;
    }
    private bool HasLineOfSight(Collider target)
    {
        if (Physics.Linecast(_tetherRaycast.origin, target.bounds.center, out RaycastHit hit, 1 | 1 << 6))
        {
            return hit.collider == target; 
        }
        return true;
    }

    private bool SearchInSphereForCollider(out Collider collider, Vector3 searchPosition, int layerMask)
    {
        collider = null;
        Collider[] nearbyColliders = new Collider[10];
        int colliderCount = Physics.OverlapSphereNonAlloc(searchPosition, AimAssistRadius, nearbyColliders, layerMask);
            
        if (colliderCount == 0)
        {
            return false;
        }


        Collider closestCollider = nearbyColliders[0];
        float closestDistance = float.PositiveInfinity;

        for (int i = 0; i < colliderCount; i++)
        {
            Collider c = nearbyColliders[i];
            float distance = (searchPosition - c.gameObject.transform.position).magnitude;
            float diff = Vector3.Dot(_tetherRaycast.direction, (c.transform.position - transform.position).normalized); // Crystal must be close to line of sight
            
            if (distance < closestDistance && diff > 0.75f && HasLineOfSight(c))
            {
                closestCollider = c;
                closestDistance = distance;
            }
        }

        if (float.IsPositiveInfinity(closestDistance))
        {
            return false;
        } 
        collider = closestCollider;
        return true;
    }

    /**
     * Extends the line renderer until it reaches the grapple point.
     */
    private void ExtendTether()
    {
        _lineRenderer.SetPosition(1, 
            Vector3.Lerp(_lineRenderer.GetPosition(1), _grapplePoint, Time.unscaledDeltaTime * 10f)
            );
        if ((_lineRenderer.GetPosition(1) - _grapplePoint).magnitude < 0.5)
        {
            _tetherExtending = false;
            //print("reach ");
            _tetherCurrentLength = (transform.position-_grapplePoint).magnitude; // Set the current length again once reaching the desired position so there's no strange snappy movement
        }
    }


    private static IEnumerator PauseGame(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1f;
    }
     
    /**
     * Limits the player's position based on the current length of their tether, if enabled.
     */
    private void LeashSelf()
    {
        if (!_lineRenderer.enabled)
            return;

        Vector3 offset = transform.position - _grapplePoint;
        _distanceToGrapplePoint = offset.magnitude;

        if (_distanceToGrapplePoint > _tetherCurrentLength)
        {
            Vector3 targetPosition = _grapplePoint + offset.normalized * _tetherCurrentLength;

            Vector3 correction = targetPosition - transform.position;

            if (correction.magnitude > 0.5f)
            {
                //print("correction length of " + correction.magnitude);
            }

            if (_pullable != null && Time.deltaTime > 0f)
            {
                float maxStep = _pullable.maxPullSpeed * Time.deltaTime;
                Vector3 crystalMove = Vector3.ClampMagnitude(correction, maxStep);

                controller.Move(correction - crystalMove);
                _pullable.Body.linearVelocity = -crystalMove / Time.deltaTime;
            }
            else
            {
                controller.Move(correction);
            }
        }
    }

    /**
     * Extends or retracts the player's tether by the amount specified, capping out at a minimum/maximum length.
     */
    private void ExtendOrRetract(float distance)
    {
        if (!_lineRenderer.enabled || _tetherExtending)
            return;
        //print("Extend/retract");
        _tetherCurrentLength += distance;
        if (_tetherCurrentLength < TetherMinLength)
        {
            _tetherCurrentLength = TetherMinLength;
            reelAudioSource.volume = 0f;
        } else if (_tetherCurrentLength > TetherMaxLength)
        {
            //print("capping " + _tetherCurrentLength + " to max length");
            _tetherCurrentLength = TetherMaxLength;
            reelAudioSource.volume = 0f;
        } else
        {
            reelAudioSource.volume = 1f;
        } 
    }

    public bool IsTethered()
    {
        return _lineRenderer.enabled;
    }

    public Vector3 GetGrapplePoint()
    {
        return _grapplePoint;
    }

    public bool TetherIsMaxLength()
    {
        return _lineRenderer.enabled && _distanceToGrapplePoint >= _tetherCurrentLength;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        Cursor.lockState = hasFocus ? CursorLockMode.Locked : CursorLockMode.None;
    }


    public void PlayFootstepAudio()
    {
        PlaySurfaceAudio(footstepAudio, 0.45f);
    }

    public void PlayJumpAudio()
    {
        PlaySurfaceAudio(jumpAudio, 1f);
    }

    public void PlayLandAudio()
    {
        float hitGroundSpeed = _lastFrameVelocity.magnitude;
        PlaySurfaceAudio(landAudio, hitGroundSpeed / 30f);
    }
    
    private void PlaySurfaceAudio(SurfaceAudioComponent sac, float volume)
    {
        RaycastHit hit;
        
        Physics.Raycast(transform.position, Vector3.down, out hit, 2f);

        if (hit.collider == null)
        {
            return;
            
        }

        Collider colliderStandingOn = hit.collider;

        SurfaceAudioLibrary.SurfaceType surfaceType;

        if (colliderStandingOn is TerrainCollider)
        {
            TerrainCollider tc = colliderStandingOn as TerrainCollider;
            surfaceType = SurfaceSampler.GetSurfaceTypeFromTerrain(transform.position, tc);
        }
        else
        {
            GameObject objectStandingOn = colliderStandingOn.gameObject;
            string objectname = objectStandingOn.name;
            if (objectname.Contains("Pier"))
            {
                surfaceType = SurfaceAudioLibrary.SurfaceType.Wood;
            } else if (objectname.Contains("rock"))
            {
                surfaceType = SurfaceAudioLibrary.SurfaceType.Stone;
            }
            else
            {
                surfaceType = SurfaceAudioLibrary.SurfaceType.Dirt;    
            }
        }
        
        sac.PlaySound(
            surfaceType, volume
        );
    }
    

    private void SetAirWooshAudioVolume(float v)
    {
        airWooshAudioSource.volume = v;
    }

    public void TriggerInteract(bool trigger)
    {
        if (trigger)
        {
            isInteracting = true;
            movementSm.ChangeState(interactState);
        }
        else
        {
            isInteracting = false;
        }
    }

    public void LookForDialogue()
    {
        // new input system checks
        if (Mouse.current != null)
        {
            // send out a ray cast from the mouse position
            var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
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
                        _npcScript.RotateTowardPlayer(transform.position);
                        // only show the prompt if the NPC is not already speaking
                        if (!_npcScript.isSpeaking)
                        {
                            // show "Press T to talk" above the NPC
                            _npcScript.ShowTriggerText(true);
                            if (Keyboard.current != null &&
                                Keyboard.current.tKey.wasPressedThisFrame)
                            {
                                // if the player presses T, the dialogue begins
                                _npcScript.TriggerSpeaking(true);
                            }
                        }
                    }
                }
            }

            // get rid of the text above the NPC when the player is too far away/not looking
            if (!isWithinDist && _selectedNpc != null)
            {
                CancelLookForDialogue();
            }
        }
    }
    

    public void CancelLookForDialogue()
    {
        if (_npcScript != null && _selectedNpc != null)
        {
            _npcScript.ShowTriggerText(false);
            _selectedNpc = null;
        }
    }
}
