using System.Collections;
using UnityEngine;

public class EnemyChaseAndAttack : MonoBehaviour
{
    [Header("Movement & Detection")]
    public float detectionRange = 5f;
    public float moveSpeed = 2f;

    [Header("Health & Death")]
    public int maxHealth = 5;
    public GameObject explosionPrefab;
    public AudioClip deathSfx;

    private int currentHealth;
    private bool recentlyHit = false;

    [Header("Animation & Audio")]
    public AudioClip deathSound;
    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private AudioSource audioSource;
    private bool isAttacking = false;
    private bool hasDealtDamage = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null || isAttacking) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);

            // Yönü çevir
            spriteRenderer.flipX = direction.x < 0;

            animator.SetFloat("magnitude", Mathf.Abs(direction.x));
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            animator.SetFloat("magnitude", 0f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && !hasDealtDamage)
        {
            isAttacking = true;
            rb.velocity = Vector2.zero;
            animator.SetTrigger("attack");
            StartCoroutine(DealDamageCoroutine(collision.collider));
        }
    }

    IEnumerator DealDamageCoroutine(Collider2D playerCollider)
    {
        yield return new WaitForSeconds(0.2f); // animasyon ortasında vur

        PlayerHealth playerHealth = playerCollider.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead())
        {
            playerHealth.TakeDamage(1);
        }

        hasDealtDamage = true;
        yield return new WaitForSeconds(0.5f); // tekrar vurmak için bekle
        isAttacking = false;
        hasDealtDamage = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox") && !recentlyHit)
        {
            Debug.Log("Düşman hasar aldı!");
            currentHealth--;

            if (currentHealth <= 0)
            {
                if (explosionPrefab != null)
                    Instantiate(explosionPrefab, transform.position, Quaternion.identity);

                if (deathSfx != null)
                    AudioSource.PlayClipAtPoint(deathSfx, transform.position);

                Destroy(gameObject);
            }
            else
            {
                StartCoroutine(HitCooldown());
            }
        }
    }

    IEnumerator HitCooldown()
    {
        recentlyHit = true;
        yield return new WaitForSeconds(0.3f);
        recentlyHit = false;
    }
}

