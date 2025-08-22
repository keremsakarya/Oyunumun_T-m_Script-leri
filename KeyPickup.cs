using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public AudioClip pickupSound;
    private AudioSource audioSource;
    private bool hasBeenCollected = false;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasBeenCollected && collision.CompareTag("Player"))
        {
            hasBeenCollected = true;

            if (pickupSound != null)
                audioSource.PlayOneShot(pickupSound);

            GameObject door = GameObject.FindGameObjectWithTag("FirstDoor");
            if (door != null)
                Destroy(door);
        }
    }
}