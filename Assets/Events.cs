using UnityEngine;
using UnityEngine.SceneManagement;

public class Events : MonoBehaviour
{
    public void replaygame()
    {
        // 🔁 Reload the main scene
        SceneManager.LoadScene("SampleScene");

        // 🎧 Fade the background music back up to 0.2 after replay
        if (Audiomanager.instance != null)
            Audiomanager.instance.FadeMusicVolume("Mainbackground", 0.2f, 0.5f);
    }

    public void quitgame()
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
