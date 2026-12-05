
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFlow : MonoBehaviour
{
    public void OpenLevel()
    {
        SceneManager.LoadScene("Level");
    }

    public void OpenHome()
    {
        SceneManager.LoadScene("Home");
    }
}
