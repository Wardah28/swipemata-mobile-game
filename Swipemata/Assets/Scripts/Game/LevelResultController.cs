


using UnityEngine;
using UnityEngine.SceneManagement;
using Swipemata;

public class LevelResultController : MonoBehaviour
{
    private bool levelFinished = false;

    public void WinLevel()
    {
        FinishLevel(true);
    }

    public void LoseLevel()
    {
        FinishLevel(false);
    }

    private void FinishLevel(bool won)
    {
        if (levelFinished)
            return;

        if (!Services.IsReady || Services.Config?.Economy == null)
        {
            Debug.LogError("Game services are not ready.");
            return;
        }

        levelFinished = true;

        if (won)
        {
            EconomyConfig economy = Services.Config.Economy;

            int coins = Services.Save.GetInt(
                "dna_sparks", economy.StartingCoins);

            Services.Save.SetInt(
                "dna_sparks", coins + economy.WinReward);

            Debug.Log("Level won! Reward granted.");
        }
        else
        {
            Debug.Log("Level lost. No reward.");
        }

        SceneManager.LoadScene("Home");
    }
}





/*
using UnityEngine;

public class LevelResultController : MonoBehaviour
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