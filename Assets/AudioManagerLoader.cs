using UnityEngine;

public class AudioManagerLoader : MonoBehaviour
{
    public GameObject audioManagerPrefab;

    void Awake()
    {
        // ✅ Check if AudioManager already exists
        if (FindAnyObjectByType<Audiomanager>() == null)
        {
            Instantiate(audioManagerPrefab);
        }
    }
}
