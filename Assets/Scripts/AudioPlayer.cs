using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    // ENCAPSULATION
    public static AudioPlayer Instance { get; private set; }

    public List<AudioClip> playlist = new List<AudioClip>();

    private AudioSource audioSource;
    private float minPitch = 0.85f;
    private float maxPitch = 1.15f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void AudioPlaer(int trackNumber)
    {
        float randomPitch = Random.Range(minPitch, maxPitch);

        audioSource.pitch = randomPitch;

        if (trackNumber == 1)
        {
            audioSource.PlayOneShot(playlist[0], 1f);
        }
        if (trackNumber == 2)
        {
            audioSource.PlayOneShot(playlist[1], 0.8f);
        }
        if (trackNumber == 3)
        {
            audioSource.PlayOneShot(playlist[2], 0.5f);
        }
    }
}
