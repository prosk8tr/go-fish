using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip menuBGM;
    public AudioClip winBGM;
    public AudioClip lossBGM;
    public AudioClip[] gameBGM;
    private AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
        source.volume = PlayerPrefs.GetFloat("VolumeKey", 1f);
    }

    public void PlayMenuMusic()
    {
        source.clip = menuBGM;
        source.Play();
    }

    public void PlayWinMusic()
    {
        source.clip = winBGM;
        source.Play();
    }

    public void PlayLossMusic()
    {
        source.clip = lossBGM;
        source.Play();
    }

    // https://discussions.unity.com/t/play-a-list-of-tracks-in-random-order/26442/3
    private void Update()
    {
        if (!source.isPlaying)
        {
            PlayRandom();
        }
    }
    public void PlayRandom()
    {
        source.clip = gameBGM[Random.Range(0, gameBGM.Length)];
        source.Play();
    }

    public void SetVolume(float newVolume)
    {
        source.volume = Mathf.Clamp01(newVolume);
        PlayerPrefs.SetFloat("MusicVolume", source.volume);
    }
}
