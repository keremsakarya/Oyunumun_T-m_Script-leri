using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraZoomAndSmoothFocus : MonoBehaviour
{
    public CinemachineVirtualCamera virtualCam;
    public Transform player;
    public float defaultSize = 6f;
    public float zoomedSize = 20f;
    public float zoomSpeed = 2f;

    private float targetSize;
    private Transform originalFollowTarget;

    private void Start()
    {
        if (virtualCam != null)
        {
            targetSize = defaultSize;
            originalFollowTarget = virtualCam.Follow;
        }
    }

    private void Update()
    {
        if (virtualCam != null)
        {
            // Zoom geçişi
            float currentSize = virtualCam.m_Lens.OrthographicSize;
            virtualCam.m_Lens.OrthographicSize =
                Mathf.Lerp(currentSize, targetSize, Time.deltaTime * zoomSpeed);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetSize = zoomedSize;

            // Player takibini bırak
            virtualCam.Follow = null;

            // Kamerayı alanın merkezine taşı
            Vector3 areaCenter = transform.position;
            areaCenter.z = virtualCam.transform.position.z; // Z ekseni sabit
            virtualCam.transform.position = areaCenter;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetSize = defaultSize;

            // Player takibini geri getir
            virtualCam.Follow = originalFollowTarget;
        }
    }
}