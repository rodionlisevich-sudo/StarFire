using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class LootUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    private void Awake()
    {
        // Try to auto-assign from self or children
        if (iconImage == null)
            iconImage = GetComponent<Image>() ?? GetComponentInChildren<Image>(true);

        if (iconImage == null)
            Debug.LogWarning($"LootUI ({name}): iconImage not assigned in inspector and not found in children.");
    }

    public void Setup(Sprite sprite)
    {
        // Lazy attempt to resolve iconImage if missing (covers cases where prefab structure differs)
        if (iconImage == null)
        {
            iconImage = GetComponent<Image>() ?? GetComponentInChildren<Image>(true);
        }

        if (iconImage == null)
        {
            // Detailed diagnostics to find why the prefab has no Image
            var sb = new StringBuilder();
            sb.AppendLine($"LootUI.Setup: iconImage is null on '{name}'. Children listing:");
            foreach (Transform child in transform)
            {
                sb.AppendLine($" - {child.name} (active={child.gameObject.activeSelf})");
                var images = child.GetComponentsInChildren<Image>(true);
                foreach (var img in images)
                    sb.AppendLine($"    -> Image on {img.gameObject.name}");
            }
            sb.AppendLine("Check the prefab: put an Image component on the same GameObject or assign the field in the inspector.");
            Debug.LogError(sb.ToString());
            return;
        }

        iconImage.sprite = sprite;
        // optional: iconImage.SetNativeSize();
    }
}
