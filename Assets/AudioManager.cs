using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private AudioSource audioSource;

    void Awake()
    {
        // Create or find the AudioSource used for game sounds.
        instance = this;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.volume = 0.8f;
    }

    public void PlayCleanSound()
    {
        PlayTone(700f, 0.15f);
    }

    public void PlayCaughtSound()
    {
        PlayTone(400f, 0.6f);
    }

    public void PlayWinSound()
    {
        PlayTone(900f, 0.25f);
    }

    public void PlayPossessSound()
    {
        PlayTone(550f, 0.3f);
    }

    public void PlayWarningSound()
    {
        PlayTone(1000f, 0.12f);
    }

    public void PlayHideEnterSound()
    {
        PlayTone(280f, 0.25f);
    }

    public void PlayHideExitSound()
    {
        PlayTone(520f, 0.18f);
    }

    // Creates a simple sound tone at runtime.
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