using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] int damageAmount = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.playerHealth -= damageAmount;
            UIManager.instance.UpdateHealthSlider();
        }
    }
}
