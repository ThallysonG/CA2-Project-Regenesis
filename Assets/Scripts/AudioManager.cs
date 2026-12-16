using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Sound Effects")]
    public AudioClip shootSound;
    public AudioClip jumpSound;
    public AudioClip dnaCollectSound;
    public AudioClip playerDamageSound;
    public AudioClip enemyDeathSound;
    public AudioClip missionCompleteSound;
    public AudioClip missionFailedSound;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayShoot()
    {
        PlaySound(shootSound);
    }

    public void PlayJump()
    {
        PlaySound(jumpSound);
    }

    public void PlayDNACollect()
    {
        PlaySound(dnaCollectSound);
    }

    public void PlayPlayerDamage()
    {
        PlaySound(playerDamageSound);
    }

    public void PlayEnemyDeath()
    {
        PlaySound(enemyDeathSound);
    }

    public void PlayMissionComplete()
    {
        PlaySound(missionCompleteSound);
    }

    public void PlayMissionFailed()
    {
        PlaySound(missionFailedSound);
    }
}