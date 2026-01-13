using UnityEngine;

public class EnemyRoam : MonoBehaviour
{
    public float speed = 2f;
    public float roamDistance = 3f;
    public float health = 100f;

    Vector3 startPos;
    bool moveRight = true;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Vector3.Distance(transform.position, startPos);

        if (offset >= roamDistance)
            moveRight = !moveRight;

        Vector3 dir = moveRight ? Vector3.right : Vector3.left;
        transform.Translate(dir * speed * Time.deltaTime);
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0)
            Destroy(gameObject);
    }
}
