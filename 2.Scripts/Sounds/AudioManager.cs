using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixer music, effects;

    public AudioSource backgroundMusic,hit, enemyDead, gems, arrow;

    public static AudioManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    { // Play background music at the start
        PlayAudio(backgroundMusic);
    }

    void Update()
    {

    }

    public void PlayAudio(AudioSource audio)
    {
        audio.Play();
    }

}
