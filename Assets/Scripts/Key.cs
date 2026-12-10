using UnityEngine;

public class Key : MonoBehaviour
{
    public int keyID;

    public void PickupKey()
    {
        GameManager.instance.keys.Add(keyID);
        Destroy(gameObject);
    }
}
