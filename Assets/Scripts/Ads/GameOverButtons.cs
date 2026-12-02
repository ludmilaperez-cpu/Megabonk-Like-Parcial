using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void WatchAd()
    {
        Time.timeScale = 1f;

        Debug.Log("WatchAd pulsado. TimeScale = " + Time.timeScale);

        if (AdManager.instance != null)
        {
            AdManager.instance.ShowRewardedAd();
        }
    }
}
