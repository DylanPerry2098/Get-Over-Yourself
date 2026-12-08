using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SporadicMusicPlayer : MonoBehaviour
{
    public AudioClip musicClip;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    void Start()
    {
        if (musicClip != null)
        {
            StartCoroutine(PlaySporadically());
        }
    }

    private IEnumerator PlaySporadically()
    {
        while (true)
        {
            audioSource.clip = musicClip;
            audioSource.Play();

            yield return new WaitForSeconds(musicClip.length);

            float randomGap = Random.Range(100f, 200f);
            yield return new WaitForSeconds(randomGap);
        }
    }
}
