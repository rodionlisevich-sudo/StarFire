using UnityEngine;
using System.Diagnostics;

public class ChooseRewardButton : MonoBehaviour
{

    public enum RewardType
    {
        Money,
        Metal,
        Experience,
        BoosterHealth,
        BoosterShooting,
        BoosterShield,
        Renaissance,
        X2
    }

    public RewardType currentRewardType;

    public void SetRewardType(int rewardType)
    {
        currentRewardType = (RewardType)rewardType;
        UnityEngine.Debug.Log("ChooseRewardButton.SetRewardType: Вибрана нагорода: " + currentRewardType + " rewardType: " + rewardType);
        RewardedAdsButton rewardedAdsButton = Object.FindAnyObjectByType<RewardedAdsButton>();
        if (rewardedAdsButton != null)
        {
            // Pass this specific button instance so the ad-granting code knows which reward to give.
            rewardedAdsButton.ShowAdFor(this);
        }
        else
        {
            UnityEngine.Debug.LogError("RewardedAdsButton не знайдено на сцені.");
        }
    }

    public void GiveReward()
    {
        UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Giving reward: " + currentRewardType);
        switch (currentRewardType)
        {
            case RewardType.Money:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.Money += 5000;
                GameDataManager.Save();
                break;
            case RewardType.Metal:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.Metal += 10;
                GameDataManager.Save();
                break;
            case RewardType.Experience:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.Experience += 1500;
                GameDataManager.Save();
                break;
            case RewardType.BoosterHealth:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.BoosterHealth += 1;
                GameDataManager.Save();
                break;
            case RewardType.BoosterShooting:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.BoosterShooting += 1;
                GameDataManager.Save();
                break;
            case RewardType.BoosterShield:
                UnityEngine.Debug.Log("ChooseRewardButton.GiveReward: Отримано нагороду: " + currentRewardType);
                GameDataManager.BoosterShield += 1;
                GameDataManager.Save();
                break;
            case RewardType.Renaissance:
                // Find the player by tag to avoid picking an enemy Health instance
                UnityEngine.Debug.LogWarning("ChooseRewardButton.GiveReward: Renaissance reward selected.");
                var playerGO = GameObject.FindWithTag("Player");
                if (playerGO != null)
                {
                    var playerHealth = playerGO.GetComponent<Health>();
                    if (playerHealth != null)
                    {
                        playerHealth.Renaissance();
                    }
                    else
                    {
                        UnityEngine.Debug.LogWarning("ChooseRewardButton.GiveReward: Health component not found on Player.");
                    }
                }
                else
                {
                    UnityEngine.Debug.LogWarning("ChooseRewardButton.GiveReward: Player GameObject with tag 'Player' not found.");
                }
                break;
            case RewardType.X2:
                // implement x2 reward
                InGameUI inGameUI = Object.FindAnyObjectByType<InGameUI>();
                if (inGameUI != null)
                {
                    inGameUI.X2();
                }
                else
                {
                    UnityEngine.Debug.LogError("ChooseRewardButton.GiveReward: InGameUI не знайдено на сцені.");
                }
                break;
        }
    }
}