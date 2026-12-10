using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    /// The code chunk below is related to making sure that there is only ever 1 GameManager in the scene,]
    /// and making it follow us through the scenes.
    public static GameManager instance;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this.gameObject);
            return;
        }

        DontDestroyOnLoad(this);
        
        instance = this;
    }

    /// We have added in a variable to store the max health. This is so that we can calculate a percentage for our HealthBar.
    public int maxPlayerHealth = 100;
    public int playerHealth = 100;

    public int ammo = 10;

    public int score;

    // This is the list that will contain our list of key IDs to try and open the doors with.
    public List<int> keys = new List<int>();

    public void DamagePlayer(int damageToPlayer)
    {
        /// CONTEXT
        /// This is where we are going to remove some health from our Player.
        /// playerHealth is a variable a few lines above this.
        /// damageToPlayer is a value being given to this function which tells us how much damage was recieved.

        /// TASK
        /// Here, you need to subtract damageToPlayer from playerHealth to reflect the correct value.
        playerHealth -= damageToPlayer;
        /// ANSWER EXPLANATION
        /// The -= symbol means that we are subtracting the right value from the left one.
        /// This line above is shorthand for writing:
        /// 
        /// playerHealth = playerHealth - damageToPlayer;
        /// 
        /// With both of these answers, you'd achieve the same result.


        /// TASK
        /// Assuming that we now have lower health, we need to double check to see if the Player's health is below OR equal to zero.
        /// If it is, you should run the "PlayerDeath()" function
        if(playerHealth <= 0)
        {
            PlayerDeath();
        }
        /// ANSWER EXPLANATION
        // < means that "if the value on the left is less than the right..."
        /// by adding the = symbol, we change the meaning to say "if the value on the left is less than OR EQUAL TO the right..."


        UIManager.instance.UpdateHealthSlider();
    }

    public void PlayerDeath()
    {
        /// CONTEXT
        /// This is the function we need to run when the player has died.
        /// It is currently very empty, however we will end up populating it with extra stuff.

        /// TASK
        /// For now, it would be a good idea to at least know if the Player is/should be dead.
        /// On the line below, create a debug log that prints out a message such as "The player has ceased" into the Unity console window.
        Debug.Log("The player has ceased");
    }
}
