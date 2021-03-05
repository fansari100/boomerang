using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject Enemy;
    [SerializeField] private float SpawnCooldown = 1f;

    // Update is called once per frame
    bool CanSpawn = true;
    void Update()
    {
        if (CanSpawn)
        {
            GameObject newEnemy = Instantiate(Enemy, Vector3.zero, Quaternion.identity);
            if (newEnemy != null)
            {
                newEnemy.transform.parent = gameObject.transform;
            }
            CanSpawn = false;
            StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(SpawnCooldown);
        CanSpawn = true;
    }
}
