using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.MainMenu
{
    public class MenuController : MonoBehaviour
    {
        public string gameSceneName = "GameScene";
        public GameObject mainMenu;
        public GameObject settingsMenu;
        public GameObject shopMenu;
        

        public void OpenSettings()
        {
            mainMenu.SetActive(false);
            settingsMenu.SetActive(true);
        }

        public void CloseSettings()
        {
            settingsMenu.SetActive(false);
            mainMenu.SetActive(true);
        }
                
        public void OpenShop()
        {
            mainMenu.SetActive(false);
            shopMenu.SetActive(true);
        }

        public void CloseShop()
        {
            shopMenu.SetActive(false);
            mainMenu.SetActive(true);
        }
                
        public void PlayGame()
        {
            SceneManager.LoadScene(gameSceneName);
        }

        public void QuitGame()
        {
            Application.Quit();
            Debug.Log("Гра закрита");
        }
    }
}