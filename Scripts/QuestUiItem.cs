using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class QuestUIItem : MonoBehaviour
{
    public TextMeshProUGUI descText;
    public Slider progressSlider;
    public TextMeshProUGUI progressText;
    public Button rewardButton;
    public TextMeshProUGUI rewardAmountText;

    private QuestData currentQuest;
    private bool isClaimedToday = false;

    public void Setup(QuestData data, int currentProgress)
    {
        currentQuest = data ?? throw new ArgumentNullException(nameof(data));

        descText.text = data.description;
        rewardAmountText.text = data.rewardCoins.ToString();

        // Configure slider
        progressSlider.maxValue = data.goalValue;
        progressSlider.value = currentProgress;
        progressText.text = $"{currentProgress} / {data.goalValue}";

        // Compute completion and claim status
        bool isCompleted = currentProgress >= data.goalValue;
        string key = GetQuestClaimKey(data);
        string lastClaimDate = PlayerPrefs.GetString(key, string.Empty);
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        isClaimedToday = lastClaimDate == today;

        // Button interactable only if completed and not claimed today
        bool canClaim = isCompleted && !isClaimedToday;
        rewardButton.interactable = canClaim;

        Debug.Log($"Quest '{data.description}' completed={isCompleted}, claimedToday={isClaimedToday}, buttonEnabled={canClaim}");

        // Ensure we don't add duplicate listeners
        rewardButton.onClick.RemoveAllListeners();
        rewardButton.onClick.AddListener(ClaimReward);

        // If already claimed today, show feedback
        if (isClaimedToday)
        {
            var label = rewardButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = "Claimed";
        }
    }

    void ClaimReward()
    {
        if (currentQuest == null)
        {
            Debug.LogWarning("No quest assigned to this UI item.");
            return;
        }

        // Re-check to prevent race conditions
        string key = GetQuestClaimKey(currentQuest);
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        string lastClaimDate = PlayerPrefs.GetString(key, string.Empty);
        if (lastClaimDate == today)
        {
            Debug.Log("Reward already claimed today for quest: " + currentQuest.questID);
            rewardButton.interactable = false;
            rewardButton.GetComponentInChildren<TextMeshProUGUI>().text = "Claimed";
            return;
        }

        Debug.Log($"Claiming reward {currentQuest.rewardCoins} for quest '{currentQuest.description}'");

        // Grant reward
        GameDataManager.Money += currentQuest.rewardCoins;
        GameDataManager.Save();

        // Mark claimed today
        PlayerPrefs.SetString(key, today);
        PlayerPrefs.Save();
        isClaimedToday = true;

        // Update UI
        rewardButton.interactable = false;
        var label = rewardButton.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = "Claimed";
    }

    private string GetQuestClaimKey(QuestData quest)
    {
        // Use questID if provided; fallback to a hashed description to keep uniqueness
        if (!string.IsNullOrEmpty(quest.questID))
            return $"QuestClaim_{quest.questID}";

        // Fallback: use description hash to avoid collisions as much as possible
        int hash = quest.description != null ? quest.description.GetHashCode() : 0;
        return $"QuestClaim_fallback_{hash}";
    }
}