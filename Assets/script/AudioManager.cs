using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Аудиоисточники")]
    public AudioSource musicSource;

    [Header("Аудиоклипы")]
    public AudioClip backgroundMusic;
    public AudioClip deathMusic;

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
        if (musicSource == null) musicSource = GetComponent<AudioSource>();
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        PlayTrack(backgroundMusic);
    }

    public void PlayDeathMusic()
    {
        if (deathMusic != null && musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = deathMusic;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    // === НОВЫЙ МЕТОД ДЛЯ СМЕНЫ МУЗЫКИ В КОМНАТАХ ===
    public void PlayCustomMusic(AudioClip newMusic)
    {
        PlayTrack(newMusic);
    }

    // Если нужно вернуть стандартную музыку (например, при выходе из комнаты)
    public void ResumeBackgroundMusic()
    {
        PlayTrack(backgroundMusic);
    }

    // Вспомогательный метод, который играет любой переданный трек
    private void PlayTrack(AudioClip track)
    {
        if (track != null && musicSource != null)
        {
            // Если этот трек уже играет, не перезапускаем его
            if (musicSource.clip == track && musicSource.isPlaying) return;

            musicSource.Stop();
            musicSource.clip = track;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}