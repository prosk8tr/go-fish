using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip menuBGM;
    public AudioClip winBGM;
    public AudioClip lossBGM;
    public AudioClip[] gameBGM;
    private AudioSource source;
    private enum MusicState { MENU, GAME, WIN, LOSS }
    private MusicState state;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayMenuMusic() => PlayMusic(menuBGM, MusicState.MENU);
    public void PlayWinMusic() => PlayMusic(winBGM, MusicState.WIN);
    public void PlayLossMusic() => PlayMusic(lossBGM, MusicState.LOSS);
    public void PlayGameMusic()
    {
        state = MusicState.GAME;
        PlayRandom();
    }

    private void PlayMusic(AudioClip track, MusicState newState)
    {
        source.clip = track;
        state = newState;
        source.Play();
    }

    // https://discussions.unity.com/t/play-a-list-of-tracks-in-random-order/26442/3
    public void PlayRandom()
    {
        source.clip = gameBGM[Random.Range(0, gameBGM.Length)];
        source.Play();
    }

    private void Update()
    {
        if (state == MusicState.GAME && !source.isPlaying)
        {
            PlayRandom();
        }
    }
}
