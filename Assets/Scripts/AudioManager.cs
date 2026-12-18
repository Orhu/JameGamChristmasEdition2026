using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;
    private Dictionary<string, Sound> soundDictionary = new Dictionary<string, Sound>();

    private void Start()
    {
      foreach(Sound s in sounds)
        {
            s.source = this.gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.name = s.name;
            s.source.volume = s.volume;
            s.source.loop = s.loop;
            soundDictionary[s.name] = s;


        }
    }

   public void PlaySound(string name)
    {
        if (!soundDictionary.ContainsKey(name)) 
        { return; }
            soundDictionary[name].source.Play();
      
    }
}
