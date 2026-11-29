using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ParticleLoopAudio : MonoBehaviour
{
    public ParticleSystem targetParticle;
    [Range(0f, 1f)] public float volume = 0.65f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;

        if (targetParticle == null)
            targetParticle = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (targetParticle == null) return;

        // Hentikan suara saat game di-pause (Time.timeScale == 0)
        if (Time.timeScale == 0f)
        {
            if (audioSource.isPlaying) audioSource.Pause();
            return;
        }

        if (targetParticle.isPlaying)
        {
            if (!audioSource.isPlaying) audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying) audioSource.Stop();
        }
    }
}