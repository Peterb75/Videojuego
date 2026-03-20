using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    //Variables
    public Transform player;
    public float speed = 3f;
    public float detectionRange = 5f;
    public float stopDistance = 1.2f;
    public int damage = 10;
    public float attackCooldown = 1f;

    private float lastAttackTime = 0f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // Seguir al juador si esta cerca
        if (distance <= detectionRange && distance > stopDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }
        // si esta cerca ataca
        else if (distance <= stopDistance)
        {
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            player.GetComponent<PlayerMovement>().TakeDamage(damage);
            lastAttackTime = Time.time;
        }
    }
}
