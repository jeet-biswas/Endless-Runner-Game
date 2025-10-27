using UnityEngine;
using System;
using System.Collections; 
public class Audiomanager : MonoBehaviour
{
    public Sound[] sounds;         
    public static Audiomanager instance;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    void Start()
    {
        PlaySound("Mainbackground");
    }

    public void PlaySound(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (s == null)
        {
            Debug.LogWarning("⚠️ Sound not found: " + name);
            return;
        }

        Debug.Log("🎵 Playing sound: " + s.name);
        s.source.Play();
    }

    public void StopSound(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (s != null && s.source.isPlaying)
        {
            s.source.Stop();
            Debug.Log("🛑 Stopped sound: " + s.name);
        }
    }
    public void FadeMusicVolume(string name, float targetVolume, float duration)
{
    Sound s = Array.Find(sounds, sound => sound.name == name);
    if (s == null)
    {
        Debug.LogWarning("⚠️ Sound not found: " + name);
        return;
    }

    StartCoroutine(FadeVolumeCoroutine(s, targetVolume, duration));
}

private IEnumerator FadeVolumeCoroutine(Sound s, float targetVolume, float duration)
{
    float startVolume = s.source.volume;
    float time = 0f;

    while (time < duration)
    {
        s.source.volume = Mathf.Lerp(startVolume, targetVolume, time / duration);
        time += Time.deltaTime;
        yield return null;
    }

    s.source.volume = targetVolume;
}
}
