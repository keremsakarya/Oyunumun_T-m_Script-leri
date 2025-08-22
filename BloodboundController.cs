using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodboundController : MonoBehaviour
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

        //? Flip
        if (player.position.x < transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);

        //? Movement
        if (distance <= detectionRange && !isPlayerInRange)
        {
            movement = (player.position - transform.position).normalized;
            rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
            animator.SetFloat("speed", 1f); //* LordRun
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            animator.SetFloat("speed", 0f); //* LordIdle
        }

        //? Attack
        attackTimer -= Time.deltaTime;
        if (isPlayerInRange && attackTimer <= 0f)
        {
            animator.SetInteger("attackType", Random.Range(1, 4));
            animator.SetTrigger("attackTrigger");
            attackTimer = attackCooldown;
        }
    }

    public void PlayFootstepSound()
    {
        if (footstepClip != null)
            audioSource.PlayOneShot(footstepClip);
    }

    //? Animation Event ile çağrılacak
    public void DealDamage()
    {
        bossHitbox.SetActive(true);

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

        // Hasar animasyonu (LordTakeHit)
        animator.SetTrigger("isHurt");

        if (currentHealth <= 0)
        {
            isDead = true;
            rb.velocity = Vector2.zero;

            // Ölüm animasyonu parametresi (LordDeath)
            animator.SetBool("isDead", true);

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
