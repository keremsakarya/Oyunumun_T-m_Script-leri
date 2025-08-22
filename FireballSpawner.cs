using System.Collections;
using UnityEngine;

public class FireballSpawner : MonoBehaviour
{
    public GameObject fireballPrefab;
    public float spawnInterval = 4f;
    public bool spawnRight = true; // Inspector'dan ayarlanabilir

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            GameObject fireball = Instantiate(fireballPrefab, transform.position, Quaternion.identity);

            // moveRight bilgisini aktar
            Fireball fireballScript = fireball.GetComponent<Fireball>();
            if (fireballScript != null)
            {
                fireballScript.moveRight = spawnRight;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
