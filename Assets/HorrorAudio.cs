using UnityEngine;

public class HorrorAudio : MonoBehaviour
{
    public PlayerStatus player;

    [Header("Audio Clips")]
    public AudioClip ambienceClip;
    public AudioClip whisperClip;

    private AudioSource ambienceSource;
    private AudioSource whisperSource;

    void Start()
    {
        // buat AudioSource via script
        ambienceSource = gameObject.AddComponent<AudioSource>();
        whisperSource = gameObject.AddComponent<AudioSource>();

        // setup ambience
        ambienceSource.clip = ambienceClip;
        ambienceSource.loop = true;
        ambienceSource.playOnAwake = true;
        ambienceSource.volume = 0.2f;
        ambienceSource.spatialBlend = 0f;
        ambienceSource.Play();

        // setup whisper
        whisperSource.clip = whisperClip;
        whisperSource.loop = true;
        whisperSource.playOnAwake = false;
        whisperSource.volume = 0f;
        whisperSource.spatialBlend = 0f;
    }

    void Update()
    {
        float sanityPercent = player.currentSanity / player.maxSanity;

        // ambience naik saat sanity turun
        ambienceSource.volume = Mathf.Lerp(0.2f, 0.6f, 1f - sanityPercent);

        // whisper muncul saat sanity rendah
        if (sanityPercent < 0.4f)
        {
            if (!whisperSource.isPlaying)
                whisperSource.Play();

            whisperSource.volume = Mathf.Lerp(0f, 1f, 1f - sanityPercent);
        }
        else
        {
            whisperSource.Stop();
        }
    }
}