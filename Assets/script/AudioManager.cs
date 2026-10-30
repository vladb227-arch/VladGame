using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Аудиоисточники")]
    public AudioSource musicSource;

    [Header("Аудиоклипы")]
    public AudioClip backgroundMusic;
    public AudioClip deathMusic;
    public AudioClip victoryMusic; // Поле для победной музыки

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic() => PlayTrack(backgroundMusic);
    public void PlayDeathMusic() => PlayTrack(deathMusic);
    public void PlayVictoryMusic() => PlayTrack(victoryMusic);
    
    // Для музыки в комнатах
    public void PlayCustomMusic(AudioClip newMusic) => PlayTrack(newMusic);
    public void ResumeBackgroundMusic() => PlayTrack(backgroundMusic);

    private void PlayTrack(AudioClip track)
    {
        if (track != null && musicSource != null)
        {
            if (musicSource.clip == track && musicSource.isPlaying) return;

            musicSource.Stop();
            musicSource.clip = track;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}