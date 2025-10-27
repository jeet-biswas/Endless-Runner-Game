using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name;          // The name you'll use to call it
    public AudioClip clip;       // The sound file

    [Range(0f, 1f)]
    public float volume = 1f;    // Control how loud it is

    [Range(0.1f, 3f)]
    public float pitch = 1f;     // Control pitch for variation

    public bool loop;            // Should it loop?
    [HideInInspector]
    public AudioSource source;   // The source used to play it
}
 