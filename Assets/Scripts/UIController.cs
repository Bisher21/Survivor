using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField]
    private Slider playerHealthSlider;
    [SerializeField]
    private TMP_Text healthText;
    [SerializeField]
    private Slider playerExperienceSlider;
    [SerializeField]
    private TMP_Text ExperienceText;


    [SerializeField]
    private TMP_Text timerText;

    public GameObject gameOverPanel;
    public GameObject PausePanel;
    public GameObject levelUpPanel;

    public LevelUpButton[] levelUpButtons;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }

    }

    public void UpdateHealthSlider()
    {
        playerHealthSlider.maxValue = PlayerController.instance.maxHealth;

        playerHealthSlider.value = PlayerController.instance.currentHealth;

        healthText.text = playerHealthSlider.value + " / " + playerHealthSlider.maxValue;

}
    public void UpdateExperienceSlider()
    {
        playerExperienceSlider.maxValue = PlayerController.instance.playerLevels[PlayerController.instance.currentLevel-1];

        playerExperienceSlider.value = PlayerController.instance.experience;

        ExperienceText.text = playerExperienceSlider.value + " / " + playerExperienceSlider.maxValue;

    }

    public void UpdateTimerText(float time) {
        float min = Mathf.FloorToInt(time / 60f);

        float sec = Mathf.FloorToInt(time % 60f);

        timerText.text = min + ":" + sec.ToString("00");



    }
    public void LevelUpPanelOpen()
    {
        levelUpPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void LevelUpPanelClose()
    {
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
