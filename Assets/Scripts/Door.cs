using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] int keyID;

    // This is the function that we run when we try to interact.
    // We will pass in a list of keys that the player has.
    public void UnlockDoor()
    {
        // If one of the keys that the player has matches what the door expects, we'll open the door.
        if (GameManager.instance.keys.Contains(keyID))
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        // This is our function for opening the door. We can do whatever we want in here, but for now, we just destroy the door.
        Destroy(this.gameObject);
    }
}
