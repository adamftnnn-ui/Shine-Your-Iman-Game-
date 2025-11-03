using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLogic : MonoBehaviour
{
    [Header("Main Menu Panels")]
    public GameObject PanelMainMenu;
    public GameObject PanelHowToPlay;
    public GameObject PanelAbout;
    public GameObject PanelSettings;

    public void OpenGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void OpenHowToPlay()
    {
        PanelMainMenu.SetActive(false);
        PanelHowToPlay.SetActive(true);
    }

    public void OpenAbout()
    {
        PanelMainMenu.SetActive(false);
        PanelAbout.SetActive(true);
    }

    public void OpenSettings()
    {
        PanelMainMenu.SetActive(false);
        PanelSettings.SetActive(true);
    }

    public void BackToMenu()
    {
        PanelHowToPlay.SetActive(false);
        PanelAbout.SetActive(false);
        PanelSettings.SetActive(false);
        PanelMainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
