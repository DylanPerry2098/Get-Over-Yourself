using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    
    public void NewGame()
    {
        // load the game scene
        SceneManager.LoadScene(1);
    }
}
