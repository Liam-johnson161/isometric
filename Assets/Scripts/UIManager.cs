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
    public TextMeshProUGUI ammoText;

    private void Start()
    {
        healthSlider.maxValue = GameManager.instance.maxPlayerHealth;

        UpdateHealthSlider();
        UpdateScoreText();
        UpdateAmmoText();
    }

    public void UpdateHealthSlider()
    {
        /// This will update our slider value.
        healthSlider.value = GameManager.instance.playerHealth;
    }

    public void UpdateScoreText()
    {
        /// This will set the text of the ScoreText to be equal to whatever the GameManager says our score is. 
        /// It also converts the number to a string so we can display it.
        scoreText.text = GameManager.instance.score.ToString();
    }
    
    public void UpdateAmmoText()
    {
        /// This will set the text of the ammoText to be equal to whatever the GameManager says our ammo is. 
        /// It also converts the number to a string so we can display it.
        ammoText.text = GameManager.instance.ammo.ToString();
    }
}
