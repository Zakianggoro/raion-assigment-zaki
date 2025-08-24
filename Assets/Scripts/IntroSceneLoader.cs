using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroSceneLoader : MonoBehaviour
{
    // This method will show up in Animation Event inspector
    public void LoadNextScene()
    {
        SceneManager.LoadScene("TestingGameplay");
    }
}
