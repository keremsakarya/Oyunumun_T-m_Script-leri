using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCFollow : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 2f;
    private Animator animator;
    private bool canFollow = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canFollow || target == null) return;

        Vector2 direction = (target.position - transform.position).normalized;
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

        //? Animator için magnitude
        animator.SetFloat("magnitude", direction.magnitude);
    }

    public void StartFollowing()
    {
        canFollow = true;
    }
}
