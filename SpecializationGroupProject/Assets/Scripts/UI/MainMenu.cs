using UnityEngine;

namespace UI
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] GameObject mainMenuPanel;
        [SerializeField] GameObject storePanel;
        [SerializeField] GameObject gameplayPanel;
        [SerializeField] GameObject dungeonPanel;
        [SerializeField] GameObject dungeonSelectPanel;
        private PlayerSim playerSimRef;
        [SerializeField] GameObject dungeonDoor;


        private void Start()
        {
            playerSimRef =  FindAnyObjectByType<PlayerSim>();
        }
    
        public void StartGame()
        {
            mainMenuPanel.SetActive(false);
            gameplayPanel.SetActive(true);
            dungeonPanel.SetActive(true);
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
            dungeonPanel.SetActive(false);
        }

        public void CloseStore()
        {
            storePanel.SetActive(false);
            gameplayPanel.SetActive(true);
            dungeonPanel.SetActive(true);
        }

        public void HeadToDungeon()
        {
            playerSimRef.currentGlobalState = PlayerSim.GlobalState.DungeonState;
            playerSimRef.MoveTo(dungeonDoor.transform.position, PlayerSim.State.Idle);
        }

        public void OpenDungeonSelectMenu()
        {
         gameplayPanel.SetActive(false);
         dungeonSelectPanel.SetActive(true);
        }
    }
}
