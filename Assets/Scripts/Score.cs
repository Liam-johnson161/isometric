using UnityEngine;

public class Score : MonoBehaviour
{
    /// CONTEXT:
    /// This script will, eventually, handle your score collectables.
    /// Although this will work slightly differently in some aspects, 
    /// a lot of the data will still be the same.
    /// Hint: Feel free to look back at how pickups work from your previous project.

    /// TASK:
    /// Create the variables that will store the score value.
    /// Would it be public? private? something else?
    /// What data type would it be?
    [SerializeField] int score;

    // This is the transform component that is attached to the player.
    [SerializeField] Transform playerTransform;
    /// TASK:
    /// Try to find out what [SerializeField] means in the above line.
    /// ANSWER:
    /// [SerializeField] allows a variable to be visible in the inspector (like a public variable),
    /// but does not allow other scripts to interact with it (like a private variable).
    /// This is considered best practice in this circimstance.

    [SerializeField] float magnetDistance;
    [SerializeField] float magnetStrength;

    void Start()
    {
        /// This line gets the player transform by:
        /// 1. Finding an object that contains the component Player Controller **FindAnyObjectByType<PlayerController>()**
        /// 2. Then getting the transfrom component attached to the PlayerController.
        playerTransform = FindAnyObjectByType<PlayerController>().gameObject.transform;
        /// When you press play on the game, you'll see that the "playerTransform" variable in
        /// the inspector gets filled with the Player (as long as there's one in the scene!).
    }
    private void Update()
    {
        /// This line checks the distance between this object and the player
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        /// This line compares to see if distance is less than "magnetDistance"
        if (distance < magnetDistance)
        {
            /// TASK:
            /// When the coin is within the specified distance, move the coin towards the player
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, magnetStrength * Time.deltaTime);
        }

        /// TASK
        /// If the player is within a distance of 0.1f, we need to Destroy this coin/
        /// We also need to add the score to the GameManager
        if(distance < 0.2f)
        {
            GameManager.instance.score += score;
            UIManager.instance.UpdateScoreText(); /// We have added this line to also update our score visual on the HUD
            Destroy(this.gameObject);
        }
    }
}