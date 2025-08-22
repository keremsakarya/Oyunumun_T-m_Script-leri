using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("General")]
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public int maxHealth = 10;
    public BossHealthBar healthBar;
    private int currentHealth;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1.5f;
    private float attackTimer = 0f;
    public GameObject bossHitbox;
    public AudioClip attackSound;
    public AudioClip deathSound;
    public AudioClip footstepClip;

    [Header("Effects")]
    public Animator animator;
    public Rigidbody2D rb;
    public Transform player;
    public AudioSource audioSource;

    private bool isDead = false;
    private bool isPlayerInRange = false;
    private Vector2 movement;
    private Vector3 initialScale;

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
            healthBar.SetMaxHealth(maxHealth);

        initialScale = transform.localScale;

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDead) return;

        float distance = Vector2.Distance(transform.position, player.position);
        isPlayerInRange = distance <= attackRange;

        //? Flip kısmı
        if (player.position.x < transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);

        //? Movement kısmı
        if (distance <= detectionRange && !isPlayerInRange)
        {
            movement = (player.position - transform.position).normalized;
            rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
            animator.SetFloat("magnitude", 1f);
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            animator.SetFloat("magnitude", 0f);
        }

        //? Attack kısmı
        attackTimer -= Time.deltaTime;
        if (isPlayerInRange && attackTimer <= 0f)
        {
            animator.SetTrigger("attack");
            attackTimer = attackCooldown;
        }
    }

    public void PlayFootstepSound()
    {
        if (footstepClip != null)
            audioSource.PlayOneShot(footstepClip);
    }

    public void DealDamage()
    {
        //? Hitbox u aktif eder
        bossHitbox.SetActive(true);

        //? Ses ve ekran sarsıntısı
        if (attackSound != null)
            audioSource.PlayOneShot(attackSound);

        CameraShake.Instance.Shake(0.3f, 0.2f);

        Invoke(nameof(DisableHitbox), 0.1f);
    }

    void DisableHitbox()
    {
        bossHitbox.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            animator.SetBool("isDead", true);
            rb.velocity = Vector2.zero;

            if (deathSound != null)
                audioSource.PlayOneShot(deathSound);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox") && !isDead)
        {
            TakeDamage(1);
        }
    }
}
