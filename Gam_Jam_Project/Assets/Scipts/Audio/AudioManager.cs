using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager instance;

    public Sound[] sounds;


    private void Awake()
    {
        foreach(Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;

            s.source.loop = s.loop;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        //PlaySound("Main Theme");
    }
    private Sound FindSound(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning($"{name} not found");
            return s;
        }
        if (s.TURN_THIS_OFF == true)
        {
            Debug.LogWarning($"{name} is turned off under inspector");
            return s;
        }

        return s;
    }
    public void PlaySound(string name)
    {
        Sound s = FindSound(name);

        if (!s.source.isPlaying)
            s.source.Play();
    }

    public void StopSound(string name) 
    {
        Sound s = FindSound(name);
        s.source.Stop();
    }

   

}
