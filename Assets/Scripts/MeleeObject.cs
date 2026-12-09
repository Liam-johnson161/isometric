using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeObject : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionReference meleeAction;

    [SerializeField] private int damage;
    private bool isAttacking;
    private Animator animator;
    private float swingTime;
    private float meleeTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Enemy") && isAttacking)
        {
            Debug.Log("The enemy: " + other.transform.name + ", was hit by: " + transform.name);
            EnemyController enemy = other.transform.GetComponent<EnemyController>();
            enemy.DamagePlayer(damage);
        }
    }

    private void OnEnable()
    {
        meleeAction.action.Enable();
    }

    private void OnDisable()
    {
        meleeAction.action.Disable();
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();

        swingTime = GetClipLength("MeleeSwing");
    }

    public float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
            {
                return clip.length;
            }
        }

        Debug.LogWarning("Animation clip " + clipName + " not found.");
        return 0f;
    }

    void Update()
    {
        if(meleeAction.action.WasPressedThisFrame() && isAttacking == false)
        {
            isAttacking = true;
            animator.Play("MeleeSwing");
        }

        if (isAttacking)
        {
            meleeTimer += Time.deltaTime;
        }

        if(meleeTimer >= swingTime)
        {
            isAttacking = false;
            meleeTimer = 0f;
        }
    }
}
