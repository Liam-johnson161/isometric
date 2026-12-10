using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    /// CONTEXT:
    /// This is the script where we are going to create the EnemyController's logic

    /// TASK:
    /// Research to see what the "NavMesh" system in Unity is
    /// What does it do for us? 
    /// How does it help us?
    /// How do we use it?

    // This is a reference to the navmesh agent component on this gameobject.
    [SerializeField] NavMeshAgent agent;

    // This is the Transform component of the thing that we want the enemy to chance (this will probably be the Player...)
    [SerializeField] Transform target;

    [SerializeField] float followDistance = 5f;

    [SerializeField] float maxVisionDistance;

    [SerializeField] int enemyHealth = 100;

    [Header("Attack Variables")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] public float attackRange = 2f;
    [Range(1f, 180f), SerializeField] private float maxAttackAngle;
    [SerializeField] private float windupSpeed;
    private float windingTimer;
    [SerializeField] private float attackCooldownTime; // The time between an attack ending, and a new one begining
    private float cooldownTimer;

    private bool preparingToAttack;

    [SerializeField] private Color telegraphColour;
    private MeshRenderer meshRenderer;
    private Color baseColour;

    private float temporaryInvinciblity;

    private void Start()
    {
        // This assigns the NavMeshAgent from this object to be "agent"
        agent = GetComponent<NavMeshAgent>();

        target = GameObject.FindGameObjectWithTag("Player").transform;

        meshRenderer = GetComponent<MeshRenderer>();
        baseColour = meshRenderer.material.color;
    }

    private void Update()
    {
        /// TASK
        /// Currently, the enemies will find and follow the player from anywhere in the scene.
        /// We would like there to be a maximum distance before they stop following us.
        /// Your task is to:
        /// - Check the distance to the player
        /// - If the distance to the player is less than "followDistance":
        ///     - Then get the enemy to follow the player.
        ///
        /// HINT: You have already calculated distance elsewhere. You can recycle that code here too...

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance < followDistance)
        {
            /// TASK:
            /// Check to see if there is "line of sight" to the player, before telling the agent to move.
            /// HINT: 
            /// Search on Google for how to use Physics.Raycast()
            /// ANSWER:
            /// This shoots an invisible laser
            if(Physics.Raycast(transform.position, target.position - transform.position, out RaycastHit hit , maxVisionDistance))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    /// ANSWER:
                    /// This sets the "destination" variable inside of the NavMeshAgent component to be the player's position
                    agent.destination = target.position;
                }
            }
        }

        cooldownTimer += Time.deltaTime;

        if (distance < attackRange && attackCooldownTime < cooldownTimer)
        {
            preparingToAttack = true;
        }

        if (preparingToAttack)
        {
            windingTimer += windupSpeed * Time.deltaTime;

            if (windingTimer >= 1)
            {
                OnAttack(distance);
            }
        }
        else
        {
            windingTimer -= windupSpeed * Time.deltaTime;
        }

        windingTimer = Mathf.Clamp01(windingTimer);

        meshRenderer.material.color = Color.Lerp(baseColour, telegraphColour, windingTimer);

        temporaryInvinciblity -= Time.deltaTime;
    }

    void OnAttack(float distanceToPlayer)
    {
        // Reset telegraphing variables
        preparingToAttack = false;
        windingTimer = 0;
        // Reset the cooldown timer to stop an immediate attack
        cooldownTimer = 0f;

        // Calculate the Dot Product (Angle without left/right) to the player
        Vector3 toPlayer = (target.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);

        // Convert our angle from degrees to Dot Product
        float maxAttackDOT = Mathf.Cos(maxAttackAngle * Mathf.Deg2Rad);

        // If the player is within our attack angle AND the player is within out attacking distance...
        if (dot >= maxAttackDOT && distanceToPlayer < attackRange)
        {
            // Deal damage to the player
            GameManager.instance.DamagePlayer(attackDamage);
        }
    }

    public void DamagePlayer(int damageTaken)
    {
        // This provides the enemy a short invincibility
        if(temporaryInvinciblity > 0)
        {
            return;
        }
        temporaryInvinciblity = 0.1f;

        // Subract from the enemy health
        enemyHealth -= damageTaken;

        // Check to see if the enemy is dead
        if(enemyHealth <= 0)
        {
            EnemyDeath();
        }

    }

    void EnemyDeath()
    {
        /// CONTEXT:
        /// This function handles destroying the enemy. 
        /// If we want to spawn something else as well (such as a particle effect) we can do that in here as well.
        Destroy(this.gameObject);
    }
}
