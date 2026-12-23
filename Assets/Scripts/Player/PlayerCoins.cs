using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public int goldAmount;

    void Start()
    {
        goldAmount = PlayerPrefs.GetInt("GoldAmount");
    }

    public void CollectGold()
    {
        goldAmount += 1;
        PlayerPrefs.SetInt("GoldAmount", goldAmount);
    }
}
