

using UnityEngine;
using TMPro;
using Swipemata;

public class UpgradeShopUI : MonoBehaviour
{
    [SerializeField] private TMP_Text upgradeText;
    [SerializeField] private HomeServicesUI homeServicesUI;


    private const string CoinsKey = "dna_sparks";
    private const string UpgradeKey = "robot_upgrade_level";

    private void Start()
    {
        Refresh();
    }

    public void BuyUpgrade()
    {
        if (!Services.IsReady || Services.Config == null)
            return;

        var economy = Services.Config.Economy;
        int level = Services.Save.GetInt(UpgradeKey, 0);
        int coins = Services.Save.GetInt(
            CoinsKey, economy.StartingCoins);

        int price = GetPrice(level);

        if (coins < price)
        {
            Debug.Log("Not enough DNA Sparks!");
            return;
        }

        Services.Save.SetInt(CoinsKey, coins - price);
        Services.Save.SetInt(UpgradeKey, level + 1);

        Debug.Log("Robot upgrade purchased!");
        Refresh();
        
        if (homeServicesUI != null)
            homeServicesUI.Refresh();
    }


    private int GetPrice(int level)
    {
        var economy = Services.Config.Economy;

        return Mathf.FloorToInt(
            economy.UpgradeBasePrice *
            Mathf.Pow(economy.UpgradePriceGrowth, level) + 0.5f);
    }

    /*
    private int GetPrice(int level)
    {
        var economy = Services.Config.Economy;

        return Mathf.CeilToInt(
            economy.UpgradeBasePrice *
            Mathf.Pow(economy.UpgradePriceGrowth, level)
        );
    }
    */
    private void Refresh()
    {
        if (!Services.IsReady || Services.Config == null)
            return;

        int level = Services.Save.GetInt(UpgradeKey, 0);

        if (upgradeText != null)
        {

            upgradeText.text = "Robot Lv. " + level +
                "\nUpgrade: " + GetPrice(level) + " DNA";

            /*
            upgradeText.text =
                "Robot Lv. " + level +
                " | Upgrade: " + GetPrice(level) + " DNA";
        */
        }
    }
}




/*
using UnityEngine;

public class UpgradeShopUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
*/