    using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] int damage = 25;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyController>().DamagePlayer(damage);
        }

        Destroy(gameObject);
    }
}
