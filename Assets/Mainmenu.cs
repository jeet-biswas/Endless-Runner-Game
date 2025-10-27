using UnityEngine.SceneManagement;
using UnityEngine;

public class Mainmenu : MonoBehaviour
{
    public void Playgame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void Quitgame()
     {
#if UNITY_EDITOR
        // 🧪 Stop play mode when testing in the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 🚪 Quit the application in a build
        Application.Quit();
#endif
    }

}
