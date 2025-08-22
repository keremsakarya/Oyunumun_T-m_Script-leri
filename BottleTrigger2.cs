using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BottleTrigger2 : MonoBehaviour
{
    public Vector3 targetPosition = new Vector3(115.19f, -4.6f, -13.342f); //? NPC'nin ışınlanacağı konum

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bottle"))
        {
            GameObject npc = GameObject.FindGameObjectWithTag("NPC");
            if (npc != null)
            {
                npc.transform.position = targetPosition;
            }
        }
    }
}
