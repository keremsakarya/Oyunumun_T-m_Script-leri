using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 13f;
    public int damage = 1;
    public bool moveRight = true;
    public AudioClip fireballSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        rb.velocity = (moveRight ? Vector2.right : Vector2.left) * speed;

        if (fireballSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireballSound);
        }

        // Sprite yönü
        Vector3 newScale = transform.localScale;
        newScale.x = moveRight ? Mathf.Abs(newScale.x) : -Mathf.Abs(newScale.x);
        transform.localScale = newScale;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            PlayerDamageReceiver damageReceiver = collision.GetComponent<PlayerDamageReceiver>();
            if (damageReceiver != null)
            {
                damageReceiver.GetComponent<PlayerHealth>().TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
