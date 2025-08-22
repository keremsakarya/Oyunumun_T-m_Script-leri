using UnityEngine;

public class BottleTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject[] npcs = GameObject.FindGameObjectsWithTag("NPCF");
            foreach (GameObject npc in npcs)
            {
                NPCFollow followScript = npc.GetComponent<NPCFollow>();
                if (followScript != null)
                {
                    followScript.StartFollowing();
                }
            }

            // Etkileşimden sonra bottle yok edilsin
            Destroy(gameObject);
        }
    }
}
