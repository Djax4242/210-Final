using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioClip[] shootAudio;
    [SerializeField] private AudioSource shootAudioSource;

    public void PlayShootAudio()
    {
        int randomAudio = Random.Range(0, shootAudio.Length);
        shootAudioSource.clip = shootAudio[randomAudio];
        shootAudioSource.pitch = Random.Range(0.9f, 1.1f);
        shootAudioSource.Play();
    }
}
