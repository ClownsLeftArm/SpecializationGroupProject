using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject storePanel;
    [SerializeField] GameObject gameplayPanel;
    
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        gameplayPanel.SetActive(true);
        //storePanel.SetActive(true);
        //SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
    
    public void OpenSettings()
    {
        
    }

    public void OpenStore()
    {
        gameplayPanel.SetActive(false);
        storePanel.SetActive(true);
    }

    public void CloseStore()
    {
        storePanel.SetActive(false);
        gameplayPanel.SetActive(true);
    }
}
