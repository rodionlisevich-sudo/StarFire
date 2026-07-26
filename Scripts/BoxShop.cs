using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BoxShop : MonoBehaviour
{
    // public TextMeshProUGUI infoText; // Текст результату (напр. "Ви отримали Дрона №2!")
    public TextMeshProUGUI priceText; // Текст для відображення ціни бокса

    public GameObject OpenedBoxPanel;
    public GameObject OpenBoxButon;

    public TextMeshProUGUI infoText;

    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI expText;
    public TextMeshProUGUI goldText;

    public TextMeshProUGUI HelperChanceText;
    public TextMeshProUGUI BoosterChanceText;

    public TextMeshProUGUI HelperGroup1ChanceText;
    public TextMeshProUGUI HelperGroup2ChanceText;
    public TextMeshProUGUI HelperGroup3ChanceText;
    public TextMeshProUGUI HelperGroup4ChanceText; // Текст для відображення назви бокса


    public LootUI lootPrefab;         // Наш префаб з Image
    public ItemData[] possibleLoot;   // Список можливих предметів

    public GameObject LootSpace; // Простір для розміщення візуалізацій отриманих предметів

    public int BoxPrice = 0;
    public int HeleperChance = 0;
    public int BoosterChance = 0; // interpreted as percent chance per extra booster
    public int HelperGroup1Chance = 0;
    public int HelperGroup2Chance = 0;
    public int HelperGroup3Chance = 0;
    public int HelperGroup4Chance = 0; // fallback group = 100 - (g1+g2+g3)

    // spacing between multiple booster visuals (local UI units)
    public float boosterSpacing = 80f;

    private Coroutine gainDisplayCoroutine;

    private LootUI VisualLoot;

            // max number of additional boosters we will attempt to drop (in addition to guaranteed one)
    private const int MaxAdditionalBoostAttempts = 2;

    public void DestroyVisualLoot()
    {
        foreach (Transform child in LootSpace.transform)
        {
            Destroy(child.gameObject);
        }

    }
    public void Start()
    {
        priceText.text = BoxPrice.ToString();
        HelperChanceText.text = "Helper: " + HeleperChance.ToString() + "%";
        BoosterChanceText.text = "Booster: " + BoosterChance.ToString() + "%";
        HelperGroup1ChanceText.text = "Usual: " + HelperGroup1Chance.ToString() + "%";
        HelperGroup2ChanceText.text = "Rare: " + HelperGroup2Chance.ToString() + "%";
        HelperGroup3ChanceText.text = "Epic: " + HelperGroup3Chance.ToString() + "%";
        HelperGroup4ChanceText.text = "Legendary: " + (100 - HelperGroup1Chance - HelperGroup2Chance - HelperGroup3Chance).ToString() + "%";
    }
    public void BuyBox()
    {
        UniversalBox(BoxPrice, HeleperChance, BoosterChance);
        Debug.Log("Box bought!"); // Додайте цей рядок для перевірки, чи викликається метод
    }
    // Central helper: add resources, save, and show gained amounts on UI temporarily
    private void AddRewards(int moneyAdd, int expAdd, int metalAdd)
    {
        int prevMoney = GameDataManager.Money;
        int prevExp = GameDataManager.Experience;
        int prevMetal = GameDataManager.Metal;
        if (moneyAdd != 0) GameDataManager.Money += moneyAdd;
        if (expAdd != 0) GameDataManager.Experience += expAdd;
        if (metalAdd != 0) GameDataManager.Metal += metalAdd;
        GameDataManager.Save();
        int actualMoneyGain = GameDataManager.Money - prevMoney;
        int actualExpGain = GameDataManager.Experience - prevExp;
        int actualMetalGain = GameDataManager.Metal - prevMetal;
        ShowGainsTemporary(actualMoneyGain, actualExpGain, actualMetalGain);
    }
    // По моєму воно тут лишнє, 
    private void ShowGainsTemporary(int moneyGain, int expGain, int metalGain, float duration = 10f)
    {
        // Stop previous display if any
        if (gainDisplayCoroutine != null) StopCoroutine(gainDisplayCoroutine);
        gainDisplayCoroutine = StartCoroutine(ShowGainsCoroutine(moneyGain, expGain, metalGain, duration));
    }
    private IEnumerator ShowGainsCoroutine(int moneyGain, int expGain, int metalGain, float duration)
    {
        // Format: +123  (or 0 => show 0)
        moneyText.text = moneyGain >= 0 ? $"+{moneyGain}" : moneyGain.ToString();
        expText.text = expGain >= 0 ? $"+{expGain}" : expGain.ToString();
        goldText.text = metalGain >= 0 ? $"+{metalGain}" : metalGain.ToString();
        yield return new WaitForSeconds(duration);
        gainDisplayCoroutine = null;
    }

    // determine helper group using cumulative thresholds (1..4)
    private int DetermineHelperGroup(int rnd)
    {
        int g1 = HelperGroup1Chance;
        int g2 = HelperGroup2Chance;
        int g3 = HelperGroup3Chance;
        int g4 = 100 - (g1 + g2 + g3);

        int cumulative = 0;
        cumulative += g1;
        if (rnd < cumulative) return 1;
        cumulative += g2;
        if (rnd < cumulative) return 2;
        cumulative += g3;
        if (rnd < cumulative) return 3;
        return 4;
    }

    // updated: spawn visual under OpenedBoxPanel with a local offset to avoid overlaps
    private LootUI TrySpawnVisual(ItemData item, Vector2 localOffset)
    {
        if (lootPrefab == null || item == null || OpenedBoxPanel == null) return null;

        var visual = Instantiate(lootPrefab, LootSpace.transform, false);
        visual.transform.localPosition = new Vector3(localOffset.x, localOffset.y, 0f);
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;
        visual.Setup(item.itemIcon);
        VisualLoot = visual;
        return visual;
    }

    // Guarantee at least one booster drop. BoosterChance defines chance per extra attempt to drop another booster.
    public void UniversalBox(int boxPrice, int helperChance, int boosterChance)
    {
        int currentGold = GameDataManager.Metal; // use central source of truth
        if (currentGold >= boxPrice)
        {
            OpenedBoxPanel?.GetComponent<DoTweenPanel>()?.ShowPanel();
            OpenedBoxPanel?.GetComponent<OpenedBoxPanelShower>()?.Show();

            GameDataManager.Metal -= boxPrice;
            GameDataManager.Save();

            AddRewards(Random.Range(1, 200), Random.Range(1, 50), Random.Range(1, 10));

            bool helperDropped = false;
            int droppedHelperID = 0;

            // Helper drop (independent chance) - can co-occur with boosters
            if (Random.value < helperChance / 100f)
            {
                int rnd = Random.Range(0, 100);
                int helperGroup = DetermineHelperGroup(rnd);

                switch (helperGroup)
                {
                    case 1: droppedHelperID = Random.Range(1, 6); break;
                    case 2: droppedHelperID = Random.Range(6, 11); break;
                    case 3: droppedHelperID = Random.Range(11, 16); break;
                    case 4: droppedHelperID = Random.Range(16, 21); break;
                }

                if (droppedHelperID > 0)
                {
                    helperDropped = true;
                    int helperKey = PlayerPrefs.GetInt("HelperInventory_" + droppedHelperID, 0);
                    Debug.Log($"Dropped Helper ID: {droppedHelperID}, Inventory Key: {helperKey}");

                    // reward if already owned
                    if (helperKey == 1)
                    {
                        AddRewards(Random.Range(200, 1200), 50, 30);
                    }

                    // mark owned
                    PlayerPrefs.SetInt("HelperInventory_" + droppedHelperID, 1);
                    PlayerPrefs.Save();
                }
            }

            // Boosters: guarantee one, then attempt additional drops up to MaxAdditionalBoostAttempts
            int guaranteed = 1;
            var grantedBoosters = new List<int>();

            for (int i = 0; i < guaranteed; i++)
            {
                int t = Random.Range(1, 4);
                grantedBoosters.Add(t);
                GrantBoosterByType(t);
            }

            for (int attempt = 0; attempt < MaxAdditionalBoostAttempts; attempt++)
            {
                if (Random.value < boosterChance / 100f)
                {
                    int t = Random.Range(1, 4);
                    grantedBoosters.Add(t);
                    GrantBoosterByType(t);
                }
            }

            // spawn visuals for helper and boosters with offsets to avoid overlap
            // helper placed left (-120), boosters centered and spaced by boosterSpacing
            if (helperDropped && droppedHelperID > 0)
            {
                ItemData helperItem = (possibleLoot != null && possibleLoot.Length >= droppedHelperID) ? possibleLoot[droppedHelperID - 1] : null;
                // helper offset left
                TrySpawnVisual(helperItem, new Vector2(-120f, 0f));
            }

            int boostersCount = grantedBoosters.Count;
            if (possibleLoot != null && possibleLoot.Length >= 23 && boostersCount > 0)
            {
                float half = (boostersCount - 1) * 0.5f;
                for (int i = 0; i < boostersCount; i++)
                {
                    int b = grantedBoosters[i];
                    int index = b == 1 ? 22 : (b == 2 ? 21 : 20);
                    ItemData boosterItem = (index >= 0 && index < possibleLoot.Length) ? possibleLoot[index] : null;
                    float x = (i - half) * boosterSpacing;
                    TrySpawnVisual(boosterItem, new Vector2(x, 0f));
                }
            }

            OpenBoxButon?.SetActive(false);
            Debug.Log($"Boosters granted: {grantedBoosters.Count}");
        }
        else
        {
            infoText.text = "Not enough Gold!";
            infoText.GetComponent<DoTweenPanel>()?.ShowPanel();
        }
    }

    private void GrantBoosterByType(int type)
    {
        switch (type)
        {
            case 1:
                GameDataManager.BoosterHealth += 1;
                break;
            case 2:
                GameDataManager.BoosterShooting += 1;
                break;
            case 3:
                GameDataManager.BoosterShield += 1;
                break;
        }
        GameDataManager.Save();
    }
}