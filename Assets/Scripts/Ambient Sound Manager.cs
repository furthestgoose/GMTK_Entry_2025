using UnityEngine;

public class AmbientSoundManager : MonoBehaviour
{
    [Header("Ambient Audio Sources")]
    public AudioSource fanSource;        // Fan sound
    public AudioSource industrialSource; // Industrial noise
    public AudioSource machineSource;    // Machine noise
    public AudioSource monsterSource;    // Monster noise

    [Header("Settings")]
    public float minDelay = 5f;   // Minimum time between sounds
    public float maxDelay = 15f;  // Maximum time between sounds

    private AudioSource currentPlayingSource;

    void Start()
    {
        // Ensure all audio sources are set up
        ConfigureSource(fanSource);
        ConfigureSource(industrialSource);
        ConfigureSource(machineSource);
        ConfigureSource(monsterSource);

        // Begin random ambient playback
        ScheduleNextSound();
    }

    void ConfigureSource(AudioSource source)
    {
        if (source != null)
        {
            source.loop = false;         // Play only once per trigger
            source.playOnAwake = false;
        }
    }

    void ScheduleNextSound()
    {
        float delay = Random.Range(minDelay, maxDelay);
        Invoke(nameof(PlayRandomAmbientSound), delay);
    }

    void PlayRandomAmbientSound()
    {
        // Stop any currently playing sound
        if (currentPlayingSource != null && currentPlayingSource.isPlaying)
            currentPlayingSource.Stop();

        // Pick a random sound
        int choice = Random.Range(0, 4);
        switch (choice)
        {
            case 0: PlaySound(fanSource); break;
            case 1: PlaySound(industrialSource); break;
            case 2: PlaySound(machineSource); break;
            case 3: PlaySound(monsterSource); break;
        }

        // Schedule the next sound
        ScheduleNextSound();
    }

    void PlaySound(AudioSource source)
    {
        if (source != null)
        {
            currentPlayingSource = source;
            source.Play();
        }
    }
}
