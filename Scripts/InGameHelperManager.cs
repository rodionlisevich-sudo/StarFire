using System;
using UnityEngine;

public class InGameHelperManager : MonoBehaviour
{
    [Header("Точки кріплення (Sockets)")]
    [SerializeField] private Transform[] socketPoints; // Перетягніть порожні об'єкти на кораблі (дочірні до гравця)

    [Header("Префаби помічників (index = helperID - 1)")]
    [SerializeField] private GameObject[] helperPrefabs; // Префаби дронів (ID 1..N)

    [Header("Налаштування польоту")]
    [SerializeField] private float followSpeed = 5f; // Швидкість слідування
    [SerializeField] private bool makeChild = false; // Якщо true - приклеюємо (transform parent), інакше - плавно літає за точкою

    // Container to keep spawned helpers organized in the hierarchy
    private Transform helpersContainer;

    private void Start()
    {
        ValidateConfiguration();
        EnsureHelpersContainer();
        SpawnAssignedHelpers();
    }

    private void ValidateConfiguration()
    {
        if (socketPoints == null || socketPoints.Length == 0)
        {
            Debug.LogError("InGameHelperManager: socketPoints не налаштовано. Додайте хоча б одну точку кріплення.");
        }

        if (helperPrefabs == null || helperPrefabs.Length == 0)
        {
            Debug.LogWarning("InGameHelperManager: helperPrefabs порожній. Немає префабів для спауна помічників.");
        }

        if (followSpeed <= 0f)
        {
            followSpeed = 5f;
            Debug.LogWarning("InGameHelperManager: followSpeed було некоректним, встановлено значення за замовчуванням.");
        }
    }

    private void EnsureHelpersContainer()
    {
        var go = GameObject.Find("HelpersContainer");
        if (go == null)
        {
            go = new GameObject("HelpersContainer");
#if UNITY_EDITOR
            // keep scene hierarchy clean during edit play mode
            go.hideFlags = HideFlags.DontSaveInBuild;
#endif
        }
        helpersContainer = go.transform;
    }

    private void SpawnAssignedHelpers()
    {
        if (socketPoints == null) return;
        int slotCount = socketPoints.Length;

        for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
        {
            int slotNumber = slotIndex + 1;
            // Use default 0 so empty slots remain empty unless explicitly assigned
            int helperID = PlayerPrefs.GetInt("Socket_" + slotNumber + "_Assigned", 0);

            if (helperID <= 0) continue; // пустий слот

            int prefabIndex = helperID - 1;
            if (helperPrefabs == null || prefabIndex < 0 || prefabIndex >= helperPrefabs.Length)
            {
                Debug.LogWarning($"InGameHelperManager: Немає префабу для helperID={helperID} (slot {slotNumber}). Перевірте helperPrefabs масив.");
                continue;
            }

            var prefab = helperPrefabs[prefabIndex];
            if (prefab == null)
            {
                Debug.LogWarning($"InGameHelperManager: Префаб для helperID={helperID} == null (slot {slotNumber}).");
                continue;
            }

            Transform socket = socketPoints[slotIndex];
            if (socket == null)
            {
                Debug.LogWarning($"InGameHelperManager: socketPoints[{slotIndex}] == null (slot {slotNumber}). Спавн пропущено.");
                continue;
            }

            SpawnHelper(prefab, socket, helperID, slotNumber);
        }
    }

    private void SpawnHelper(GameObject prefab, Transform targetSocket, int helperID, int slotNumber)
    {
        GameObject helper;

        if (makeChild)
        {
            // Instantiate as child and snap local transform to zero (attached drone)
            helper = Instantiate(prefab, targetSocket);
            helper.transform.localPosition = Vector3.zero;
            helper.transform.localRotation = Quaternion.identity;
        }
        else
        {
            // Instantiate at the socket world position and add SmoothFollow to follow it
            helper = Instantiate(prefab, targetSocket.position, targetSocket.rotation);
            helper.transform.SetParent(helpersContainer, true); // keep root organized
            // Ensure a SmoothFollow exists and initialize it
            SmoothFollow follower = helper.GetComponent<SmoothFollow>();
            if (follower == null)
            {
                follower = helper.AddComponent<SmoothFollow>();
            }
            follower.Initialize(targetSocket, followSpeed);
        }

        // If prefab was accidentally inactive, activate it
        if (!helper.activeSelf)
        {
            helper.SetActive(true);
            Debug.Log($"InGameHelperManager: Activated helper GameObject (helperID={helperID}, slot={slotNumber}).");
        }

        // Diagnostic info: position, scale, parent, renderer presence
        var renderer = helper.GetComponentInChildren<Renderer>(true);
        string rendererInfo = renderer != null ? $"Renderer enabled={renderer.enabled}, sharedMeshOrMaterial={(renderer is MeshRenderer ? "mesh/meshRenderer" : renderer.GetType().Name)}" : "no renderer found";
        Debug.Log($"InGameHelperManager: Spawned helperID={helperID}, slot={slotNumber}, name={helper.name}, pos={helper.transform.position}, scale={helper.transform.lossyScale}, parent={(helper.transform.parent ? helper.transform.parent.name : "none")}, layer={LayerMask.LayerToName(helper.layer)}. {rendererInfo}");

        // Setup combat / weapon config
        SetupHelperCombat(helper, helperID);
    }

    private void SetupHelperCombat(GameObject helper, int id)
    {
        if (helper == null) return;

        // Prefer searching for shooting script on the helper or its children, allowing for inactive children
        var shooting = helper.GetComponentInChildren<AutoShooting>(true);
        if (shooting == null)
        {
            // Not all helpers may have shooting; just return quietly
            Debug.Log($"InGameHelperManager: AutoShooting not found on helper {helper.name} (id={id}).");
            return;
        }

        shooting.weaponID = "HelperType_" + id;

        if (!shooting.enabled)
        {
            shooting.enabled = true;
        }

        Debug.Log($"InGameHelperManager: Spawned helper {id} with weaponID={shooting.weaponID}");
    }

    // Draw socket positions in the editor to verify placement quickly
    private void OnDrawGizmosSelected()
    {
        if (socketPoints == null) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < socketPoints.Length; i++)
        {
            var s = socketPoints[i];
            if (s == null) continue;
            Gizmos.DrawWireSphere(s.position, 0.25f);
            UnityEditor.Handles.Label(s.position + Vector3.up * 0.25f, $"Socket {i + 1}");
        }
    }
}

public class SmoothFollow : MonoBehaviour
{
    private Transform target;
    private float speed = 5f;

    // If the target is lost, wait this long before destroying the follower (helps debugging)
    private const float MissingTargetTimeout = 2f;
    private float missingTargetTimer;

    public void Initialize(Transform targetTransform, float followSpeed)
    {
        target = targetTransform;
        speed = Mathf.Max(0.01f, followSpeed);
        missingTargetTimer = 0f;

        if (target != null)
        {
            transform.position = target.position;
            transform.rotation = target.rotation;
        }

        Debug.Log($"SmoothFollow: Initialized for target={(target ? target.name : "null")} with speed={speed}");
    }

    private void Update()
    {
        if (target == null)
        {
            missingTargetTimer += Time.deltaTime;
            if (missingTargetTimer >= MissingTargetTimeout)
            {
                Debug.LogWarning($"SmoothFollow: target missing for {MissingTargetTimeout}s. Destroying helper {name} to avoid orphaned object.");
                Destroy(gameObject);
            }
            // Wait a bit before destroying to help inspector checks
            return;
        }

        missingTargetTimer = 0f;

        float t = Mathf.Clamp01(Time.deltaTime * speed);
        transform.position = Vector3.Lerp(transform.position, target.position, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, t);
    }
}