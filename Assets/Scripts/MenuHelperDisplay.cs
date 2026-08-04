using System.Collections.Generic;
using UnityEngine;
using System.Collections;



public class MenuHelperSpawner : MonoBehaviour
{
    [Header("Menu socket points (assign 1..N)")]
    [SerializeField] private Transform[] socketPoints;

    [Header("Helper prefabs (index = helperID - 1)")]
    [SerializeField] private GameObject[] helperPrefabs;

    [Header("Menu display")]
    [SerializeField] private float menuScaleMultiplier = 3f; // multiply helper scale in menu

    // Track spawned instances by slot number (1-based)
    private readonly Dictionary<int, GameObject> spawnedBySlot = new Dictionary<int, GameObject>();

    private bool isSpawning;

    private void Start()
    {
        StartCoroutine(SpawnHelpersCoroutine());
    }

    private void OnEnable()
    {
        // If menu is re-opened, refresh spawn
        StartCoroutine(SpawnHelpersCoroutine());
    }

    // Public API to force immediate refresh from other scripts (e.g. HelperSelection)
    public void RefreshMenuHelpers()
    {
        StopAllCoroutines();
        ClearSpawnedHelpers();
        StartCoroutine(SpawnHelpersCoroutine());
    }

    private void ClearSpawnedHelpers()
    {
        foreach (var kv in new List<KeyValuePair<int, GameObject>>(spawnedBySlot))
        {
            var go = kv.Value;
            if (go != null)
            {
                Destroy(go);
            }
            spawnedBySlot.Remove(kv.Key);
        }
    }

    // Coroutine so we can re-check after one or two frames (helps find other scripts disabling/destroying)
    private IEnumerator SpawnHelpersCoroutine()
    {
        if (isSpawning) yield break;
        isSpawning = true;
        SpawnHelpers();
        yield return null;
        yield return null;
        RecheckSpawnedHelpers();
        isSpawning = false;
    }

    private void SpawnHelpers()
    {
        if (socketPoints == null || socketPoints.Length == 0)
        {
            Debug.LogWarning("MenuHelperSpawner: socketPoints not set.");
            return;
        }

        if (helperPrefabs == null || helperPrefabs.Length == 0)
        {
            Debug.LogWarning("MenuHelperSpawner: helperPrefabs not set.");
            return;
        }

        for (int i = 0; i < socketPoints.Length; i++)
        {
            int slotNumber = i + 1; // PlayerPrefs uses 1-based slots
            int helperID = PlayerPrefs.GetInt("Socket_" + slotNumber + "_Assigned", 0);

            if (helperID <= 0) continue; // empty slot

            var socket = socketPoints[i];
            if (socket == null)
            {
                Debug.LogWarning($"MenuHelperSpawner: socketPoints[{i}] is null (slot {slotNumber}).");
                continue;
            }

            // If we already spawned and tracked a helper for this slot, skip
            if (spawnedBySlot.ContainsKey(slotNumber) && spawnedBySlot[slotNumber] != null)
            {
                Debug.Log($"MenuHelperSpawner: helper already present in tracked slot {slotNumber}, skipping spawn.");
                continue;
            }

            int prefabIndex = helperID - 1;
            if (prefabIndex < 0 || prefabIndex >= helperPrefabs.Length)
            {
                Debug.LogWarning($"MenuHelperSpawner: No prefab for helperID={helperID} (slot {slotNumber}).");
                continue;
            }

            var prefab = helperPrefabs[prefabIndex];
            if (prefab == null)
            {
                Debug.LogWarning($"MenuHelperSpawner: Prefab at index {prefabIndex} is null (helperID={helperID}).");
                continue;
            }

            // Instantiate at socket position/rotation and parent to socket (clear local transform)
            GameObject helper = Instantiate(prefab, socket.position, socket.rotation, socket);
            helper.transform.localPosition = Vector3.zero;
            helper.transform.localRotation = Quaternion.identity;

            // Apply menu scale multiplier (preserve original proportions)
            Vector3 localScale = helper.transform.localScale;
            if (Mathf.Abs(localScale.x) < 0.001f || Mathf.Abs(localScale.y) < 0.001f || Mathf.Abs(localScale.z) < 0.001f)
            {
                localScale = Vector3.one;
                Debug.LogWarning($"MenuHelperSpawner: Reset localScale for spawned helper (helperID={helperID}, slot={slotNumber}) because it was almost zero.");
            }

            helper.transform.localScale = localScale * menuScaleMultiplier;

            // Disable runtime behaviours and collisions for menu display
            var shooting = helper.GetComponentInChildren<AutoShooting>(true);
            if (shooting != null) shooting.enabled = false;

            var coll2D = helper.GetComponentInChildren<Collider2D>(true);
            if (coll2D != null) coll2D.enabled = false;

            var coll3D = helper.GetComponentInChildren<Collider>(true);
            if (coll3D != null) coll3D.enabled = false;

            // Ensure active
            if (!helper.activeSelf) helper.SetActive(true);

            // Attach a watcher to track if something disables or destroys the helper
            var watcher = helper.GetComponent<HelperVisibilityWatcher>();
            if (watcher == null) watcher = helper.AddComponent<HelperVisibilityWatcher>();
            watcher.Setup(helperID, slotNumber);

            // Track the spawned instance so we can remove it later
            spawnedBySlot[slotNumber] = helper;

            // Rename spawned instance to make debugging clearer
            helper.name = $"{prefab.name}_MenuHelper_slot{slotNumber}";

            // Log immediate diagnostic info
            LogHelperDiagnostics(helper, helperID, slotNumber);
        }
    }

    // Run a quick re-check after a couple frames
    private void RecheckSpawnedHelpers()
    {
        // Remove entries that were destroyed externally
        var keysToRemove = new List<int>();
        foreach (var kv in spawnedBySlot)
        {
            if (kv.Value == null)
            {
                keysToRemove.Add(kv.Key);
                Debug.LogWarning($"MenuHelperSpawner: spawned helper for slot {kv.Key} was destroyed externally — will be removed from tracking.");
                continue;
            }

            // Ensure the watcher exists and is enabled (some scripts can disable components on start)
            var watcher = kv.Value.GetComponent<HelperVisibilityWatcher>();
            if (watcher == null)
            {
                watcher = kv.Value.AddComponent<HelperVisibilityWatcher>();
                watcher.Setup(GetHelperIDFromName(kv.Value.name), kv.Key);
                Debug.LogWarning($"MenuHelperSpawner: Re-added HelperVisibilityWatcher on {kv.Value.name}");
            }
            else if (!watcher.enabled)
            {
                watcher.enabled = true;
                Debug.LogWarning($"MenuHelperSpawner: Re-enabled HelperVisibilityWatcher on {kv.Value.name}");
            }

            // Quick renderer visibility check
            var renderers = kv.Value.GetComponentsInChildren<Renderer>(true);
            bool hasVisibleRenderer = false;
            foreach (var r in renderers)
            {
                if (r != null && r.enabled && r.gameObject.activeInHierarchy)
                {
                    hasVisibleRenderer = true;
                    break;
                }
            }
            if (!hasVisibleRenderer)
            {
                Debug.LogWarning($"MenuHelperSpawner: helper '{kv.Value.name}' slot {kv.Key} has no visible renderer. Check prefab visuals/layers/culling.");
            }
        }

        foreach (var k in keysToRemove) spawnedBySlot.Remove(k);
    }

    private int GetHelperIDFromName(string name)
    {
        // Attempt to parse "TinyShip10_MenuHelper_slot3" -> extract number 10
        var idx = name.IndexOf('_');
        if (idx > 0)
        {
            var prefix = name.Substring(0, idx);
            // try to take trailing digits
            int num = 0;
            for (int i = prefix.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(prefix[i])) break;
                // continue
            }
            // fallback
        }
        return 0;
    }

    private void LogHelperDiagnostics(GameObject helper, int helperID, int slotNumber)
    {
        string name = helper.name;
        Vector3 worldPos = helper.transform.position;
        Vector3 lossyScale = helper.transform.lossyScale;
        string parent = helper.transform.parent ? helper.transform.parent.name : "none";
        string layerName = LayerMask.LayerToName(helper.layer);
        var renderers = helper.GetComponentsInChildren<Renderer>(true);
        int totalRenderers = renderers.Length;
        int enabledRenderers = 0;
        foreach (var r in renderers)
        {
            if (r != null && r.enabled) enabledRenderers++;
        }

        Debug.Log($"MenuHelperSpawner: Spawned helperID={helperID}, slot={slotNumber}, name={name}, pos={worldPos}, lossyScale={lossyScale}, parent={parent}, layer={layerName}, renderers={enabledRenderers}/{totalRenderers}.");
    }

    // Small runtime helper component to log disable/destroy events (helps find external scripts removing objects)
    public class HelperVisibilityWatcher : MonoBehaviour
    {
        private int helperID;
        private int slotNumber;
        public void Setup(int id, int slot)
        {
            helperID = id;
            slotNumber = slot;
        }
        private void OnDisable()
        {
            Debug.LogWarning($"HelperVisibilityWatcher: helper (id={helperID}, slot={slotNumber}, name={gameObject.name}) OnDisable called. activeInHierarchy={gameObject.activeInHierarchy} frame={Time.frameCount}");
        }
        private void OnEnable()
        {
            // small confirmation that watcher is active
            Debug.Log($"HelperVisibilityWatcher: helper (id={helperID}, slot={slotNumber}, name={gameObject.name}) OnEnable called. activeInHierarchy={gameObject.activeInHierarchy}");
        }
        private void OnDestroy()
        {
            Debug.LogWarning($"HelperVisibilityWatcher: helper (id={helperID}, slot={slotNumber}, name={gameObject.name}) was Destroyed.");
        }
    }
}