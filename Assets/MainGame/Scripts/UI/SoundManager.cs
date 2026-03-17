using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    Button,
    Win,
    Lose,
    HitBlock,
    GetCoin
}
public class SoundManager : Singleton<SoundManager>
{

    [System.Serializable]
    public struct Sound
    {
        public SoundType type;
        public AudioClip clip;
    }
    [SerializeField] private List<Sound> soundList;
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioSource music;
    private Dictionary<SoundType, AudioClip> soundDict = new();
    protected override void Awake()
    {
        base.Awake();
        foreach(var s in soundList)
        {
            if (!soundDict.ContainsKey(s.type)){
                soundDict.Add(s.type, s.clip);
            }
        }
    }
    

    public void PlaySFX(SoundType type)
    {
        if(soundDict.TryGetValue(type, out AudioClip clip))
        {
            sfx.PlayOneShot(clip);
        }
        else
        {
            Debug.Log($"Khong tim thay {type}");
        }
    }

    public void PlayMusic(SoundType type, bool loop = true)
    {
        if (soundDict.TryGetValue(type, out AudioClip clip))
        {
            music.clip = clip;
            music.loop = loop;
            music.Play();
        }
        else
        {
            Debug.Log($"Khong tim thay {type}");
        }
    }
}
