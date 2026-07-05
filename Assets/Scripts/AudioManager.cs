using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip beachMusic;
    public AudioClip pickupSound;
    public AudioClip recycleSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        musicSource.clip = beachMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayPickup()
    {
        sfxSource.PlayOneShot(pickupSound);
    }

    public void PlayRecycle()
    {
        sfxSource.PlayOneShot(recycleSound);
    }

    public void PlayWin()
    {
        sfxSource.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        sfxSource.PlayOneShot(loseSound);
    }
}