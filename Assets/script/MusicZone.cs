using UnityEngine;

public class MusicZone : MonoBehaviour
{
    [Header("Музыка для этой комнаты")]
    public AudioClip roomMusic;

    // Срабатывает, когда игрок ВХОДИТ в зону
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AudioManager.instance != null && roomMusic != null)
            {
                AudioManager.instance.PlayCustomMusic(roomMusic);
            }
        }
    }

    // Срабатывает, когда игрок ВЫХОДИТ из зоны (опционально)
    // Если хотите, чтобы при выходе возвращалась фоновая музыка, раскомментируйте код ниже
    /*
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.ResumeBackgroundMusic();
            }
        }
    }
    */
}