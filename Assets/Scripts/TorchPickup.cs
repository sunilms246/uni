using UnityEngine;
using UnityEngine.InputSystem;

namespace WeldingTraining
{
    public class TorchPickup : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The player's right hand bone to attach the torch to.")]
        [SerializeField] Transform rightHand;
        
        [Tooltip("The torch GameObject.")]
        [SerializeField] GameObject torch;
        
        [Tooltip("The resting position on the workbench (where torch starts).")]
        [SerializeField] Transform restingPosition;
        
        [Header("Interaction")]
        [Tooltip("Distance at which the player can pick up the torch.")]
        [SerializeField] float pickupRange = 3f;
        
        [Header("Hand Offset")]
        [SerializeField] Vector3 localPosition = new Vector3(0.02f, -0.02f, 0.05f);
        [SerializeField] Vector3 localRotation = new Vector3(0f, 90f, 0f);
        
        [Header("Prompt")]
        [SerializeField] string pickupPrompt = "Press F to pick up torch";
        [SerializeField] string dropPrompt = "Press F to put down torch";
        
        
        [Header("Fire Hazard")]
        [SerializeField] float fireIgnitionDelay = 10f;
        float _heldDuration;
        bool _fireTriggeredWhileHolding;
bool _isHolding;
        bool _wasInPickupRange;
        bool _wasInDropRange;
        Collider _torchCollider;
        Rigidbody _torchRigidbody;
        FireEmergencySystem _fireSystem;
        
        void Awake()
        {
            // Auto-find if not set
            if (rightHand == null)
                rightHand = FindDeep(transform, "mixamorig:RightHand");
            
            if (torch == null)
                torch = GameObject.Find("Torch");
            
            _fireSystem = FindAnyObjectByType<FireEmergencySystem>();
            
            if (torch != null)
            {
                _torchCollider = torch.GetComponent<Collider>();
                _torchRigidbody = torch.GetComponent<Rigidbody>();
                if (_torchRigidbody == null && _torchCollider != null)
                    _torchRigidbody = torch.AddComponent<Rigidbody>();
            }
        }
        
        void Start()
        {
            // Ensure torch starts at resting position
            if (!_isHolding && restingPosition != null && torch != null)
            {
                PlaceAtRestingPosition();
            }
            else if (!_isHolding && torch != null)
            {
                // If no resting position, just ensure it's not in hand
                DetachTorch();
            }
        }
        
void Update()
        {
            if (!Application.isPlaying) return;

            UpdateHeldTorchHazard();

            // Use this transform (worker) for distance check instead of camera
            // This avoids issues with camera rig moving independently
            var playerTransform = transform;

            float distToTorch = torch != null ? Vector3.Distance(playerTransform.position, torch.transform.position) : float.MaxValue;
            bool inPickupRange = !_isHolding && distToTorch <= pickupRange;
            bool inDropRange = _isHolding;

            // Check if fire alarm takes priority (alarm active and near emergency button)
            bool fireAlarmPriority = _fireSystem != null && _fireSystem.IsActive;

            if (inPickupRange && !_wasInPickupRange && !fireAlarmPriority)
            {
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.ShowPrompt(pickupPrompt);
                _wasInPickupRange = true;
            }
            else if ((!inPickupRange || fireAlarmPriority) && _wasInPickupRange)
            {
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.HidePrompt();
                _wasInPickupRange = false;
            }

            if (inDropRange && !_wasInDropRange && !fireAlarmPriority)
            {
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.ShowPrompt(dropPrompt);
                _wasInDropRange = true;
            }
            else if ((!inDropRange || fireAlarmPriority) && _wasInDropRange)
            {
                if (FireAlarmPromptUI.Instance != null)
                    FireAlarmPromptUI.Instance.HidePrompt();
                _wasInDropRange = false;
            }

            var kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
            {
                if (!_isHolding && inPickupRange && !fireAlarmPriority)
                    PickupTorch();
                else if (_isHolding && !fireAlarmPriority)
                    DropTorch();
            }
        }

void UpdateHeldTorchHazard()
        {
            if (!_isHolding || _fireTriggeredWhileHolding) return;

            _heldDuration += Time.deltaTime;
            if (_heldDuration < Mathf.Max(0f, fireIgnitionDelay)) return;

            if (_fireSystem == null)
                _fireSystem = FindAnyObjectByType<FireEmergencySystem>();

            if (_fireSystem == null) return;

            _fireTriggeredWhileHolding = true;
            _fireSystem.TriggerEmergency();
        }

        
        public void PickupTorch()
        {
            UnityEngine.Debug.Log($"TorchPickup.PickupTorch: torch={torch != null}, rightHand={rightHand != null}, _isHolding={_isHolding}");
            if (torch == null || rightHand == null) return;
            
            _isHolding = true;
            _heldDuration = 0f;
            _fireTriggeredWhileHolding = false;

            
            // Attach to hand
            torch.transform.SetParent(rightHand, true);
            torch.transform.localPosition = localPosition;
            torch.transform.localRotation = Quaternion.Euler(localRotation);
            
            // Disable collider/rigidbody to prevent interference
            if (_torchCollider != null) _torchCollider.enabled = false;
            if (_torchRigidbody != null)
            {
                _torchRigidbody.isKinematic = true;
                _torchRigidbody.useGravity = false;
            }
            
            // Hide pickup prompt, show drop prompt
            if (FireAlarmPromptUI.Instance != null)
                FireAlarmPromptUI.Instance.ShowPrompt(dropPrompt);
            
            _wasInPickupRange = false;
            _wasInDropRange = false; // Will trigger show on next frame
            
            UnityEngine.Debug.Log($"TorchPickup.PickupTorch DONE: torch parent={torch.transform.parent?.name}, _isHolding={_isHolding}");
        }
        
        public void DropTorch()
        {
            if (torch == null) return;
            
            _isHolding = false;
            _heldDuration = 0f;
            _fireTriggeredWhileHolding = false;

            
            // Detach and place in front of player
            DetachTorch();
            PlaceInFrontOfPlayer();
            
            // Re-enable physics
            if (_torchCollider != null) _torchCollider.enabled = true;
            if (_torchRigidbody != null)
            {
                _torchRigidbody.isKinematic = false;
                _torchRigidbody.useGravity = true;
                _torchRigidbody.linearVelocity = Vector3.zero;
                _torchRigidbody.angularVelocity = Vector3.zero;
            }
            
            // Hide drop prompt
            if (FireAlarmPromptUI.Instance != null)
                FireAlarmPromptUI.Instance.HidePrompt();
            
            _wasInDropRange = false;
        }
        
        void DetachTorch()
        {
            if (torch == null) return;
            torch.transform.SetParent(null);
        }
        
        void PlaceAtRestingPosition()
        {
            if (torch == null || restingPosition == null) return;
            
            torch.transform.SetParent(null);
            torch.transform.position = restingPosition.position;
            torch.transform.rotation = restingPosition.rotation;
        }
        
        void PlaceInFrontOfPlayer()
        {
            if (torch == null) return;
            
            // Use player transform (this script is on the worker)
            var playerTransform = transform;
            
            // Place 1m in front of player at waist height
            Vector3 dropPos = playerTransform.position + playerTransform.forward * 1f;
            dropPos.y = playerTransform.position.y - 0.5f; // waist height
            
            // Raycast down to find floor
            if (Physics.Raycast(dropPos + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f))
            {
                dropPos.y = hit.point.y + 0.1f; // slightly above surface
            }
            
            torch.transform.position = dropPos;
            torch.transform.rotation = Quaternion.Euler(0, playerTransform.eulerAngles.y, 0);
        }
        
        Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var r = FindDeep(root.GetChild(i), name);
                if (r != null) return r;
            }
            return null;
        }
        
        public bool IsHolding => _isHolding;
    }
}