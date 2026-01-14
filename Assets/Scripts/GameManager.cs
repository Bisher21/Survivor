using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public float gameTime;
    private bool gameActive;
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
    private void Start()
    {
        gameActive = true;
    }
    private void Update()
    {
        if (gameActive)
        {
            gameTime += Time.deltaTime;
            UIController.instance.UpdateTimerText(gameTime);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Pause();
            }
        }
    }
    public void GameOver()
    {
        gameActive = false;
        StartCoroutine(ShowGameOverScreen());
    }
    IEnumerator ShowGameOverScreen()
    {
        yield return new WaitForSeconds(1.5f);
        UIController.instance.gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene("SurGame");
    }

    public void Pause()
    {
        if (UIController.instance.PausePanel.activeSelf == false
            && UIController.instance.gameOverPanel.activeSelf==false)
        {
            UIController.instance.PausePanel.SetActive(true);
            Time.timeScale = 0f;
            AudioManager.Instance.playSound(AudioManager.Instance.pause);
        }
        else
        {
            UIController.instance.PausePanel.SetActive(false);
            Time.timeScale = 1f;
            AudioManager.Instance.playSound(AudioManager.Instance.unPause);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void goToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;    
    }
}
