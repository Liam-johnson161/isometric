using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    ///  CONTEXT:
    ///  This is very similar to what we have made for the Game Manager. 
    ///  This also uses a singleton design pattern.
    ///  The difference here, is that we are NOT making this "DontDestoryOnLoad".
    public static UIManager instance;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
    }

    public Slider healthSlider;
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        UpdateHealthSlider();
        UpdateScoreText();
    }

    void Update()
    {
        
    }

    public void UpdateHealthSlider()
    {
        if(GameManager.instance.playerHealth == 0)
        {
            return;
        }

        /// This will update our slider value.
        /// MaxHealth divided by PlayerHealth = health as a percentage between 0 and 1.
        healthSlider.value = (float)GameManager.instance.playerHealth / (float)GameManager.instance.maxPlayerHealth;
    }

    public void UpdateScoreText()
    {
        /// This will set the text of the ScoreText to be equal to whatever the GameManager says our score is. 
        /// It also converts the number to a string so we can display it.
        scoreText.text = GameManager.instance.score.ToString();
    }
}
