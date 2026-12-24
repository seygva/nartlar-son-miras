using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public float detectionRange = 11f;
    public float attackRange = 1.7f;
    public float moveSpeed = 2.2f;
    public int damage = 8;
    public float attackCooldown = 1.4f;
    private Transform target;
    private Health playerHealth;
    private Health ownHealth;
    private float nextAttack;

    private void Awake()
    {
        ownHealth = GetComponent<Health>();
        ownHealth.onDied.AddListener(Die);
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) { target = player.transform; playerHealth = player.GetComponent<Health>(); }
    }

    private void Update()
    {
        if (target == null || ownHealth.CurrentHealth <= 0) return;
        Vector3 offset = target.position - transform.position;
        offset.y = 0;
        float d = offset.magnitude;
        if (d > detectionRange) return;

        if (d > attackRange)
        {
            Vector3 direction = offset.normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 8f * Time.deltaTime);
        }
        else if (Time.time >= nextAttack && playerHealth != null)
        {
            nextAttack = Time.time + attackCooldown;
            playerHealth.TakeDamage(damage);
        }
    }

    private void Die()
    {
        Destroy(gameObject, 0.15f);
    }
}
