using UnityEngine;

public class Purchaser : MonoBehaviour
{
    public void BuyGold500() 
    { 
    GameDataManager.Metal += 500;
        GameDataManager.Save();
    }
}
