using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundAudioTrigger : MonoBehaviour
{
    public AudioSource townAudio;
    public AudioSource sewerAudio;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            townAudio.Stop();
            sewerAudio.Play();
        }
    }
}
