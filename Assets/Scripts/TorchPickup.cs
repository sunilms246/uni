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
        [SerializeField] Vector3 localPosition = new Vector3(0f, 0.02f, 0.10f);
        [SerializeField] Vector3 localRotation = new Vector3(-20f, 0f, 0f);
        
        [Header("Prompt")]
        [SerializeField] string pickupPrompt = "Press F to pick up torch";
        [SerializeField] string dropPrompt = "Press F to put down torch";
        
        
        [Header("Fire Hazard")]
        [SerializeField] float fireIgnitionDelay = 3.5f;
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

            

            // Once the emergency system is reset, release the torch onto the floor automatically.
            if (_isHolding && _fireTriggeredWhileHolding && _fireSystem != null && !_fireSystem.IsActive)
            {
                DropTorchToFloor();
                return;
            }

            // Note: Fire outbreak is now centrally managed by ScenarioProgressionManager as Scenario 1.
            if (ScenarioProgressionManager.Instance == null)
            {
                UpdateHeldTorchHazard();
            }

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

            // Make sure FireEmergency object is active so flame/smoke particles can emit
            var room = GameObject.Find("WeldingTrainingRoom");
            if (room != null)
            {
                var fe = room.transform.Find("FireEmergency");
                if (fe != null && !fe.gameObject.activeSelf)
                    fe.gameObject.SetActive(true);
            }

            if (_fireSystem == null)
                _fireSystem = FindAnyObjectByType<FireEmergencySystem>();

            if (_fireSystem == null) return;

            _fireTriggeredWhileHolding = true;
            _fireSystem.TriggerEmergency();
        }

        
        

public void PickupTorch()
        {
            // Resolve references again at interaction time in case Awake ran before the rig was ready.
            if (rightHand == null)
                rightHand = FindDeep(transform, "mixamorig:RightHand");
            if (torch == null)
                torch = GameObject.Find("Torch");
            if (torch != null && _torchCollider == null)
            {
                _torchCollider = torch.GetComponent<Collider>();
                _torchRigidbody = torch.GetComponent<Rigidbody>();
                if (_torchRigidbody == null && _torchCollider != null)
                    _torchRigidbody = torch.AddComponent<Rigidbody>();
            }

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
            DropTorchCore(false);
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
            Vector3 restingPoint = restingPosition.position;
            var benchCollider = restingPosition.GetComponentInParent<Collider>();
            if (benchCollider != null && !benchCollider.isTrigger)
                restingPoint.y = benchCollider.bounds.max.y + 0.065f;

            torch.transform.position = restingPoint;
            torch.transform.rotation = restingPosition.rotation;

            // Keep the resting tool visual-only so it cannot snag or push other room objects.
            if (_torchCollider != null) _torchCollider.enabled = false;
            if (_torchRigidbody != null)
            {
                _torchRigidbody.linearVelocity = Vector3.zero;
                _torchRigidbody.angularVelocity = Vector3.zero;
                _torchRigidbody.isKinematic = true;
                _torchRigidbody.useGravity = false;
            }
        }
        
        void PlaceInFrontOfPlayer()
        {
            if (torch == null) return;

            var playerTransform = transform;
            Vector3 dropPos = playerTransform.position + playerTransform.forward * 0.85f;
            float floorY = 0f;

            RaycastHit hit;
            if (Physics.Raycast(dropPos + Vector3.up * 1.5f, Vector3.down, out hit, 4f, ~0, QueryTriggerInteraction.Ignore))
            {
                floorY = hit.point.y;
            }
            else
            {
                var floor = GameObject.Find("Floor");
                if (floor != null)
                {
                    var floorCollider = floor.GetComponent<Collider>();
                    var floorRenderer = floor.GetComponent<Renderer>();
                    if (floorCollider != null) floorY = floorCollider.bounds.max.y;
                    else if (floorRenderer != null) floorY = floorRenderer.bounds.max.y;
                }
            }

            torch.transform.localScale = Vector3.one;
            torch.transform.rotation = Quaternion.Euler(0f, playerTransform.eulerAngles.y, 0f);
            torch.transform.position = new Vector3(dropPos.x, floorY + 0.08f, dropPos.z);

            Physics.SyncTransforms();
            Bounds toolBounds;
            if (TryGetTorchWorldBounds(out toolBounds))
            {
                if (toolBounds.min.y < floorY + 0.005f)
                {
                    torch.transform.position += Vector3.up * ((floorY + 0.005f) - toolBounds.min.y);
                }
            }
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
    

void DropTorchCore(bool placeOnFloor)
        {
            if (torch == null) return;

            _isHolding = false;
            _heldDuration = 0f;
            _fireTriggeredWhileHolding = false;

            DetachTorch();
            if (placeOnFloor)
                PlaceInFrontOfPlayer();
            else
                PlaceInFrontOfPlayerOnTable();

            // Keep the dropped tool stationary and non-colliding with room objects.
            if (_torchCollider != null) _torchCollider.enabled = false;
            if (_torchRigidbody != null)
            {
                _torchRigidbody.linearVelocity = Vector3.zero;
                _torchRigidbody.angularVelocity = Vector3.zero;
                _torchRigidbody.isKinematic = true;
                _torchRigidbody.useGravity = false;
            }

            if (FireAlarmPromptUI.Instance != null)
                FireAlarmPromptUI.Instance.HidePrompt();

            _wasInDropRange = false;
        }


void DropTorchToFloor()
        {
            DropTorchCore(true);
        }


void PlaceInFrontOfPlayerOnTable()
        {
            if (torch == null) return;

            var playerTransform = transform;
            var camera = Camera.main;
            Ray aimRay = camera != null
                ? new Ray(camera.transform.position, camera.transform.forward)
                : new Ray(playerTransform.position + Vector3.up * 1.2f, playerTransform.forward);

            Collider targetSurface = null;
            Vector3 targetPoint = Vector3.zero;
            float maxTableDistance = 2.4f;
            float nearestHit = maxTableDistance;
            RaycastHit[] hits = Physics.RaycastAll(aimRay, nearestHit, ~0, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                // Only place on upward-facing surfaces (tabletops)
                if (hit.normal.y < 0.65f) continue;

                Transform candidate = hit.collider.transform;
                while (candidate != null)
                {
                    bool isPlacementSurface = candidate.name == "WeldingMachine" ||
                                              candidate.name == "WeldBench_Top";
                    if (isPlacementSurface)
                    {
                        if (hit.distance < nearestHit)
                        {
                            nearestHit = hit.distance;
                            targetSurface = hit.collider;
                            targetPoint = hit.point;
                        }
                        break;
                    }
                    candidate = candidate.parent;
                }
            }

            // If the camera ray misses, use the player-forward point when it falls over the bench or box.
            if (targetSurface == null)
            {
                Vector3 forwardPoint = playerTransform.position + playerTransform.forward * 0.85f;
                string[] supportNames = { "WeldBench_Top", "WeldingMachine" };
                foreach (var supportName in supportNames)
                {
                    var support = GameObject.Find(supportName);
                    var supportCollider = support != null ? support.GetComponent<Collider>() : null;
                    if (supportCollider == null || supportCollider.isTrigger) continue;
                    Bounds supportBounds = supportCollider.bounds;
                    if (forwardPoint.x >= supportBounds.min.x && forwardPoint.x <= supportBounds.max.x &&
                        forwardPoint.z >= supportBounds.min.z && forwardPoint.z <= supportBounds.max.z)
                    {
                        targetSurface = supportCollider;
                        targetPoint = forwardPoint;
                        break;
                    }
                }
            }

            if (targetSurface == null)
            {
                PlaceInFrontOfPlayer();
                return;
            }

            torch.transform.rotation = Quaternion.Euler(0f, aimRay.direction.y < -0.98f ? playerTransform.eulerAngles.y :
                (camera != null ? camera.transform.eulerAngles.y : playerTransform.eulerAngles.y), 0f);

            Bounds surfaceBounds = targetSurface.bounds;
            Bounds bodyBounds;
            float halfWidth = 0.12f;
            float halfDepth = 0.12f;
            if (TryGetTorchWorldBounds(out bodyBounds))
            {
                halfWidth = bodyBounds.extents.x;
                halfDepth = bodyBounds.extents.z;
            }

            float marginX = Mathf.Min(halfWidth + 0.025f, Mathf.Max(0.02f, surfaceBounds.extents.x - 0.02f));
            float marginZ = Mathf.Min(halfDepth + 0.025f, Mathf.Max(0.02f, surfaceBounds.extents.z - 0.02f));
            float x = Mathf.Clamp(targetPoint.x, surfaceBounds.min.x + marginX, surfaceBounds.max.x - marginX);
            float z = Mathf.Clamp(targetPoint.z, surfaceBounds.min.z + marginZ, surfaceBounds.max.z - marginZ);
            float topY = surfaceBounds.max.y;

            torch.transform.localScale = Vector3.one;
            torch.transform.position = new Vector3(x, topY + 0.08f, z);
            Physics.SyncTransforms();
            if (TryGetTorchWorldBounds(out bodyBounds))
            {
                if (bodyBounds.min.y < topY + 0.005f)
                {
                    torch.transform.position += Vector3.up * ((topY + 0.005f) - bodyBounds.min.y);
                }
            }
        }

        bool TryGetTorchWorldBounds(out Bounds bounds)
        {
            bounds = new Bounds();
            if (torch == null) return false;

            var renderers = torch.GetComponentsInChildren<Renderer>(true);
            if (renderers != null && renderers.Length > 0)
            {
                bool hasBounds = false;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && renderers[i].enabled)
                    {
                        if (!hasBounds)
                        {
                            bounds = renderers[i].bounds;
                            hasBounds = true;
                        }
                        else
                        {
                            bounds.Encapsulate(renderers[i].bounds);
                        }
                    }
                }
                if (hasBounds && bounds.size.sqrMagnitude > 0f) return true;
            }

            var col = torch.GetComponentInChildren<Collider>(true);
            if (col != null)
            {
                bounds = col.bounds;
                return bounds.size.sqrMagnitude > 0f;
            }

            return false;
        }
}
}