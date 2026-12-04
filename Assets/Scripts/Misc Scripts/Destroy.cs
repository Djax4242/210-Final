using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Destroy : MonoBehaviour
{
    [SerializeField] private float time;
    [SerializeField] private AudioClip[] fireballExplosionAudio;
    [SerializeField] private AudioSource explosionAudioSource;
    
    

    private void Awake() => StartCoroutine(DestroyTimer());

    IEnumerator DestroyTimer()
    {
        int randomClip = Random.Range(0, fireballExplosionAudio.Length);
        explosionAudioSource.clip = fireballExplosionAudio[randomClip];
        explosionAudioSource.pitch = Random.Range(0.5f, 2f);
        explosionAudioSource.Play();
        
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}
