
using UnityEngine;
using UnityEngine.SceneManagement;
using Swipemata;

public class Bootstrapper : MonoBehaviour
{
    private void Start()
    {
        Services.Initialize();

        if (!Services.IsReady)
        {
            Debug.LogError("Services initialization failed.");
            return;
        }

        Debug.Log("Opening Home scene");
        SceneManager.LoadScene("Home");
    }
}
