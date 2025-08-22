using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraFocusController : MonoBehaviour
{
    [Header("General Settings")]
    public bool enableBossFocus = true;
    public Transform player;
    public Transform boss;
    public CinemachineVirtualCamera virtualCam;

    [Header("Zoom Settings")]
    public float zoomInSize = 5f;
    public float zoomOutSize = 7f;
    public float zoomSpeed = 3f;
    public float moveTreshold = 0.1f;

    [Header("Focus Transition")]
    public float focusLerpSpeed = 5f;

    private Transform followTarget;
    private Rigidbody2D playerRb;

    void Start()
    {
        //? Ortak takip listesi
        GameObject followObj = new GameObject("FollowTarget");
        followTarget = followObj.transform;
        virtualCam.Follow = followTarget;

        playerRb = player.GetComponent<Rigidbody2D>();
    }


    void LateUpdate()
    {
        Vector3 targetPos;

        if (enableBossFocus && boss != null)
        {
            //? Boss sahnedeyse orta noktayı hesapla
            targetPos = (player.position + boss.position) / 2f;
        }
        else
        {
            //? Boss yoksa player'a odaklan
            targetPos = player.position;
        }

        //? Kamerayı yumuşak geçişle taşıyoruz
        followTarget.position = Vector3.Lerp(followTarget.position, targetPos, Time.deltaTime * focusLerpSpeed);

        //? Player'a göre zoom ayarlama
        float targetSize = (playerRb.velocity.magnitude > moveTreshold) ? zoomOutSize : zoomInSize;
        virtualCam.m_Lens.OrthographicSize = Mathf.Lerp(
            virtualCam.m_Lens.OrthographicSize,
            targetSize,
            Time.deltaTime * zoomSpeed
        );
    }
}
