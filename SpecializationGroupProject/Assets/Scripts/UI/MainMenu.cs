using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject storePanel;

    private void Awake()
    {
        GetComponentInChildren<Button>();
    }
    
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        storePanel.SetActive(true);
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
}
