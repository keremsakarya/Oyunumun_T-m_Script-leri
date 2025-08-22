using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private AudioSource audioSrc;

    [Header("Follow")]
    public float moveSpeed = 9f;
    public float stopDistance = 2f;
    public float resumeDistance = 2.25f;
    public bool onlyHorizontal = true;

    [Header("Footstep")]
    public AudioClip footstepClip;
    public float footstepVolume = 1f;
    public float footstepCooldown = 0.1f;
    private float lastFootstepTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSrc = GetComponent<AudioSource>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (player == null) return;

        float dx = player.position.x - transform.position.x;
        float ax = Mathf.Abs(dx);

        //? Player' a bakma
        if (sr && Mathf.Abs(dx) > 0.01f) sr.flipX = dx < 0f;

        //? Takip etme
        if (ax <= stopDistance)
        {
            StopMoving();
        }
        else if (ax >= resumeDistance)
        {
            Move(Mathf.Sign(dx));
        }
        else
        {
            StopMoving();
        }
    }

    void Move(float dir)
    {
        if (onlyHorizontal)
            rb.velocity = new Vector2(dir * moveSpeed, rb.velocity.y);
        else
            rb.velocity = (player.position - transform.position).normalized * moveSpeed;

        //? Yürüme animasyonu
        anim.SetFloat("magnitude", 1f);
    }

    void StopMoving()
    {
        rb.velocity = new Vector2(0f, rb.velocity.y);

        //? Idle animasyonu
        anim.SetFloat("magnitude", 0f);
    }

    //? Mevcut state kontrolü
    bool IsInState(string stateName)
    {
        return anim.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }

    public void Footstep()
    {
        if (!audioSrc || !footstepClip) return;
        if (!IsInState("GauxuWalk")) return;
        if (Time.time - lastFootstepTime < footstepCooldown) return;
        audioSrc.PlayOneShot(footstepClip, footstepVolume);
        lastFootstepTime = Time.time;
    }
}
