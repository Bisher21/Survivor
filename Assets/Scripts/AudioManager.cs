using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource pause;
    public AudioSource unPause;
    public AudioSource enemyDie;
    public AudioSource upgradeButton;
    public AudioSource AreaWeaponGrowing;
    public AudioSource AreaWeaponShrinking;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void playSound(AudioSource sound)
    {
        sound.Stop();
        sound.Play();
    }
    public void playModifiedSound(AudioSource sound)
    {
        sound.pitch = Random.Range(0.7f, 1.3f);
        sound.Stop();
        sound.Play();
    }
}
