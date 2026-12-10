using UnityEngine;
using UnityEngine.InputSystem;

public class RangedAttack : MonoBehaviour
{
    [SerializeField] InputActionReference rangedAttackAction;
    [SerializeField] float attackCooldown = 1f;
    private float attackTimer;
    [SerializeField] float projectileForce = 10f;

    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform shootPoint;

    private void OnEnable()
    {
        rangedAttackAction.action.Enable();
    }

    private void OnDisable()
    {
        rangedAttackAction.action.Disable();
    }

    private void Update()
    {
        attackTimer -= Time.deltaTime;
        if (rangedAttackAction.action.WasPressedThisFrame() && attackTimer < 0)
        {
            OnShoot();
        }
    }

    void OnShoot()
    {
        // Check to see if we have any ammo left. If not, do nothing
        if(GameManager.instance.ammo <= 0)
        {
            return;
        }

        // Subtract 1 ammo from the GameManager
        GameManager.instance.ammo -= 1;

        // Update the UI to reflect how much ammo we now have.
        UIManager.instance.UpdateAmmoText();

        // Resets the shoot timer
        attackTimer = attackCooldown;

        // Spawns the projectile, and stores it as the temporary variable named "projectile"
        GameObject projectile = Instantiate(projectilePrefab, transform.position, transform.rotation);

        // Adds a force to the projectile to shoot it forwards
        projectile.GetComponent<Rigidbody>().AddForce(transform.forward * projectileForce, ForceMode.Impulse);

        // Destroys the projectile after 10 seconds to keep the inspector clean.
        Destroy(projectile, 10f);
    }
}
