using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CinemachineZoomController : MonoBehaviour
{
    public CinemachineVirtualCamera virtualCamera;
    public Rigidbody2D rb;

    [Header("Zoom Settings")]
    public float zoomedInSize = 3.5f;
    public float zoomedOutSize = 6f;
    public float zoomInDuration = 3.5f;
    public float zoomOutDuration = 1.5f;
    public float movementTreshold = 0.1f;

    private float zoomVelocity = 0f;
    private float targetSize;
    // Start is called before the first frame update
    void Start()
    {
        if (virtualCamera == null || rb == null)
        {
            return;
        }

        //? İlk boyutta başlat
        targetSize = zoomedInSize;
        virtualCamera.m_Lens.OrthographicSize = zoomedInSize;
    }

    // Update is called once per frame
    void Update()
    {
        float currentSpeed = rb.velocity.magnitude;

        if (currentSpeed > movementTreshold)
        {
            //? Hareket halinde boyutu uzaklaştır
            targetSize = zoomedOutSize;
            virtualCamera.m_Lens.OrthographicSize = Mathf.SmoothDamp(
                virtualCamera.m_Lens.OrthographicSize,
                targetSize,
                ref zoomVelocity,
                zoomOutDuration
            );
        }
        else
        {
            //? Durma halinde boyutu yakınlaştır
            targetSize = zoomedInSize;
            virtualCamera.m_Lens.OrthographicSize = Mathf.SmoothDamp(
                virtualCamera.m_Lens.OrthographicSize,
                targetSize,
                ref zoomVelocity,
                zoomInDuration
            );
        }
    }
}
