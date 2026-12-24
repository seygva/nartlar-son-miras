using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public float range = 2.2f;
    public int damage = 25;
    public float cooldown = 0.65f;
    private float nextAttack;

    private void Update()
    {
        bool attack = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0) ||
                      (Application.isMobilePlatform && MobileControls.ConsumeAttack());
        if (!attack || Time.time < nextAttack) return;

        nextAttack = Time.time + cooldown;
        Vector3 center = transform.position + Vector3.up;
        Collider[] hits = Physics.OverlapSphere(center + transform.forward * 1.1f, range * 0.65f);
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null && hit.transform.root != transform.root && hit.GetComponentInParent<EnemyAI>() != null)
            {
                health.TakeDamage(damage);
                break;
            }
        }
    }
}
