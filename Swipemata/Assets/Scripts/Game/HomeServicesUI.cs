
using UnityEngine;
using TMPro;
using Swipemata;

public class HomeServicesUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;

    private const string CoinsKey = "dna_sparks";

    private void Start()
    {
        Refresh();
    }

    public void AddTenCoins()
    {
        if (!Services.IsReady)
            return;

        int coins = Services.Save.GetInt(CoinsKey, 100);
        Services.Save.SetInt(CoinsKey, coins + 10);

        Refresh();
    }

    private void Refresh()
    {
        if (!Services.IsReady)
        {
            Debug.LogError("Start the game from Bootstrap.");
            return;
        }

        if (coinsText != null)
        {
            int coins = Services.Save.GetInt(CoinsKey, 100);
            coinsText.text = "DNA Sparks: " + coins;
        }
    }
}
