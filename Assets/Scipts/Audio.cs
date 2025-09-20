using UnityEngine;

public class Audio : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundAudioSource;
    [SerializeField] private AudioSource effectAudioSource;
    [SerializeField] private AudioClip backgroundClip;
    [SerializeField] private AudioClip plantClip;
    [SerializeField] private AudioClip walkingClip;
    [SerializeField] private AudioClip buttonClip;
    void Start()
    {
        PlaybackgroundMusic();
    }

    void Update()
    {

    }

    public void PlaybackgroundMusic()
    {
        backgroundAudioSource.clip = backgroundClip;
        backgroundAudioSource.Play();
    }

    public void PlayPlantSound()
    {
        effectAudioSource.PlayOneShot(plantClip);
    }

    public void PlayButtonSound()
    {
        effectAudioSource.PlayOneShot(buttonClip);
    }

    public void PlayWalkSound()
    {
        effectAudioSource.PlayOneShot(walkingClip);
    }
}
