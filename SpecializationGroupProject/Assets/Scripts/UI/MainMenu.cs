using UnityEngine;

namespace UI
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] GameObject mainMenuPanel;
        [SerializeField] GameObject storePanel;
        [SerializeField] GameObject furnitureStorePanel;
        [SerializeField] GameObject adventureStorePanel;
        [SerializeField] GameObject gameplayPanel;
        [SerializeField] GameObject dungeonPanel;
        [SerializeField] GameObject dungeonSelectPanel;
        [SerializeField] GameObject dungeonDoor;
        [SerializeField] GameObject dungeonLog;
        [SerializeField] ObjectGrid placementGrid;
        private PlayerSim playerSimRef;


        private void Start()
        {
            playerSimRef =  FindAnyObjectByType<PlayerSim>();
        }
    
        public void StartGame()
        {
            mainMenuPanel.SetActive(false);
            gameplayPanel.SetActive(true);
            playerSimRef.currentGlobalState = PlayerSim.GlobalState.HomeState;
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

        public void CloseDungeonSelectMenu()
        {
            playerSimRef.gameObject.SetActive(true);
            playerSimRef.currentGlobalState = PlayerSim.GlobalState.HomeState;
            playerSimRef.MoveTo(dungeonDoor.transform.position, PlayerSim.State.Roam);
            dungeonSelectPanel.SetActive(false);
            gameplayPanel.SetActive(true);
        }

        public void OpenFurnitureStore()
        {
            furnitureStorePanel.SetActive(true);
            adventureStorePanel.SetActive(false);
        }

        public void OpenEquipmentStore()
        {
            furnitureStorePanel.SetActive(false);
            adventureStorePanel.SetActive(true);
        }

        public void StartPlacementMode()
        {
            if (Inventory.heldItem == null) 
            {
                if (placementGrid.ObjToPlace != null)
                {
                    storePanel.SetActive(false);
                    placementGrid.SwitchState(ObjectGrid.GridState.placing);
                    gameplayPanel.SetActive(true);
                }
                return;
            }
            if (placementGrid.ObjToPlace != null)
            {
                DestroyImmediate(placementGrid.ObjToPlace.gameObject);
                Debug.Log("Dstroying Object!");
            }
            
            if (Inventory.heldItem.myItem.slotTag != SlotTag.Tfurniture) return;
            storePanel.SetActive(false);
            placementGrid.SelectObj(Inventory.heldItem.myItem.furniturePrefab);
            placementGrid.SwitchState(ObjectGrid.GridState.placing);
            Destroy(Inventory.heldItem.gameObject);
            gameplayPanel.SetActive(true);
        }
    }
}
