using UnityEngine;
using System.Collections;

public class Tower : MonoBehaviour
{
    public float visionRadius = 6f;
    public float checkInterval = 2.5f;
    public float fireRate = 1f;

    public GameObject bulletPrefab;
    public Transform firePoint;

    Transform currentTarget;
    float fireTimer;

    void Start()
    {
        StartCoroutine(CheckForEnemies());
    }

    void Update()
    {
        if (currentTarget == null) return;

        float dist = Vector3.Distance(transform.position, currentTarget.position);
        if (dist > visionRadius)
        {
            currentTarget = null;
            return;
        }

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    IEnumerator CheckForEnemies()
    {
        while (true)
        {
            FindNearestEnemy();
            yield return new WaitForSeconds(checkInterval);
        }
    }

    void FindNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, visionRadius);

        float nearestDist = Mathf.Infinity;
        Transform nearestEnemy = null;

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearestEnemy = hit.transform;
            }
        }

        currentTarget = nearestEnemy;
    }

    void Shoot()
    {
        if (currentTarget == null) return;

        GameObject bulletObj = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        bulletObj.GetComponent<Bullet>().SetTarget(currentTarget);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRadius);
    }
}
