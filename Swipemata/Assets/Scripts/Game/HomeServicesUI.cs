
using UnityEngine;
using TMPro;
using Swipemata;

public class HomeServicesUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text soundText;

    private const string CoinsKey = "dna_sparks";

    private void Start()
    {
        Refresh();
    }
/*
    public void AddTenCoins()
    {
        if (!Services.IsReady)
            return;

        int coins = Services.Save.GetInt(CoinsKey, Services.Config.Economy.StartingCoins);  //Services.Save.GetInt(CoinsKey, 100);
        Services.Save.SetInt(CoinsKey, coins + 10);

        Refresh();
    }
*/
    public void ToggleSound()
    {
        if (!Services.IsReady)
            return;

        Services.Settings.ToggleSound();
        Refresh();
    }

    public void Refresh()   //private void Refresh()
    {
        if (!Services.IsReady)
        {
            Debug.LogError("Start the game from Bootstrap.");
            return;
        }

        if (coinsText != null)
        {
            int coins = Services.Save.GetInt(CoinsKey, Services.Config.Economy.StartingCoins);
            //int coins = Services.Save.GetInt(CoinsKey, 100);
            coinsText.text = "DNA Sparks: " + coins;
        }

        if (soundText != null)
        {
            soundText.text = Services.Settings.SoundOn
                ? "Sound: ON"
                : "Sound: OFF";
        }
    }
}


/*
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
*/