using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Stats")]
    public int score = 0;
    public int kills = 0;

    [Header("UI Dependencies")]
    public TextMeshProUGUI killsText;
    public Image hpBarFill;
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;      // Chỉ hiện "GAME OVER!"
    public TextMeshProUGUI finalScoreText;    // Hiện "SCORE: ..."
    public TextMeshProUGUI highScoreText;     // Hiện "HIGHSCORE: ..."
    public Button playAgainBtn;
    public Image weaponIcon;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI scoreText;

    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 1f;
    }

    private void Start()
    {
        AutoAssignUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (playAgainBtn != null)
        {
            playAgainBtn.onClick.RemoveAllListeners();
            playAgainBtn.onClick.AddListener(RestartGame);
        }

        UpdateUI();
    }

    private void AutoAssignUI()
    {
        if (killsText == null)
        {
            GameObject txtObj = GameObject.Find("KillsText");
            if (txtObj != null) killsText = txtObj.GetComponent<TextMeshProUGUI>();
        }

        if (hpBarFill == null)
        {
            GameObject hpObj = GameObject.Find("HPBarFill");
            if (hpObj != null) hpBarFill = hpObj.GetComponent<Image>();
        }

        if (gameOverPanel == null)
        {
            gameOverPanel = GameObject.Find("GameOverPanel");
        }

        if (gameOverText == null)
        {
            GameObject goTxt = GameObject.Find("GameOverText");
            if (goTxt != null) gameOverText = goTxt.GetComponent<TextMeshProUGUI>();
        }

        if (finalScoreText == null)
        {
            GameObject scoreObj = GameObject.Find("FinalScoreText");
            if (scoreObj != null) finalScoreText = scoreObj.GetComponent<TextMeshProUGUI>();
        }

        if (highScoreText == null)
        {
            GameObject highObj = GameObject.Find("HighScoreText");
            if (highObj != null) highScoreText = highObj.GetComponent<TextMeshProUGUI>();
        }

        if (playAgainBtn == null)
        {
            GameObject btnObj = GameObject.Find("PlayAgainButton");
            if (btnObj != null) playAgainBtn = btnObj.GetComponent<Button>();
        }

        if (weaponIcon == null)
        {
            GameObject iconObj = GameObject.Find("WeaponIcon");
            if (iconObj != null) weaponIcon = iconObj.GetComponent<Image>();
        }

        if (hpText == null)
        {
            GameObject hpTxtObj = GameObject.Find("HPText");
            if (hpTxtObj != null) hpText = hpTxtObj.GetComponent<TextMeshProUGUI>();
        }

        if (scoreText == null)
        {
            GameObject scoreTxtObj = GameObject.Find("ScoreText");
            if (scoreTxtObj != null) scoreText = scoreTxtObj.GetComponent<TextMeshProUGUI>();
        }
    }

    public void AddKill()
    {
        if (isGameOver) return;

        kills++;
        score += 10;
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateUI();
    }

    public void UpdateHP(int currentHealth, int maxHealth)
    {
        float percent = Mathf.Clamp01((float)currentHealth / maxHealth);

        if (hpBarFill != null)
        {
            if (hpBarFill.type == Image.Type.Filled)
            {
                hpBarFill.fillAmount = percent;
            }
            else
            {
                RectTransform rect = hpBarFill.rectTransform;
                rect.localScale = new Vector3(percent, 1f, 1f);
            }
        }

        if (hpText != null)
        {
            hpText.text = currentHealth + "/" + maxHealth;
        }
    }

    public void UpdateWeaponUI(Sprite icon)
    {
        if (weaponIcon != null && icon != null)
        {
            weaponIcon.sprite = icon;
        }
    }

    private void UpdateUI()
    {
        if (killsText != null)
            killsText.text = "KILLS: " + kills;

        if (scoreText != null)
            scoreText.text = "SCORE: " + score;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        int highScore = PlayerPrefs.GetInt("HighScore", PlayerPrefs.GetInt("Highscore", 0));

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Chỉ hiện tiêu đề
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER!";
        }

        // Hiện điểm riêng
        if (finalScoreText != null)
        {
            finalScoreText.text = "SCORE: " + score;
        }

        // Hiện highscore riêng
        if (highScoreText != null)
        {
            highScoreText.text = "HIGHSCORE: " + highScore;
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}