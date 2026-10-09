using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Game Sounds")]
    public AudioClip cleanSound;
    public AudioClip caughtSound;
    public AudioClip winSound;
    public AudioClip possessSound;
    public AudioClip warningSound;
    public AudioClip hideEnterSound;
    public AudioClip hideExitSound;
    public AudioClip investigatorAlertSound;

    private AudioSource audioSource;

    void Awake()
    {
        instance = this;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.volume = 1.3f;
    }

    public void PlayCleanSound()
    {
        PlayClip(cleanSound, 700f, 0.15f);
    }

    public void PlayCaughtSound()
    {
        PlayClip(caughtSound, 400f, 0.6f);
    }

    public void PlayWinSound()
    {
        PlayClip(winSound, 900f, 0.25f);
    }

    public void PlayPossessSound()
    {
        PlayClip(possessSound, 550f, 0.3f);
    }

    public void PlayWarningSound()
    {
        PlayClip(warningSound, 1000f, 0.12f);
    }

    public void PlayHideEnterSound()
    {
        PlayClip(hideEnterSound, 280f, 0.25f);
    }

    public void PlayHideExitSound()
    {
        PlayClip(hideExitSound, 520f, 0.18f);
    }

    public void PlayInvestigatorAlertSound()
    {
        PlayClip(investigatorAlertSound, 800f, 0.2f);
    }

    private void PlayClip(AudioClip clip, float backupFrequency, float backupDuration)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            PlayTone(backupFrequency, backupDuration);
        }
    }

    // Backup tone used only if an audio file is missing.
    private void PlayTone(float frequency, float duration)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);

        AudioClip clip = AudioClip.Create(
            "GeneratedTone",
            sampleCount,
            1,
            sampleRate,
            false
        );

        float[] data = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float fade = 1f - ((float)i / sampleCount);

            data[i] =
                Mathf.Sin(2f * Mathf.PI * frequency * time)
                * fade
                * 0.5f;
        }

        clip.SetData(data, 0);
        audioSource.PlayOneShot(clip);
    }
}