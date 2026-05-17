using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;
public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinCounterText;
    [SerializeField] private Character character;
    [SerializeField] private Image healthBar;

    bool start = true;

    private void Start()
    {
        this.StartCoroutine(this.FadeIn());
    }
    private void Update()
    {
        float percent = this.character.GetCurrentHealth() / this.character.GetMaxHealth();
        this.healthBar.fillAmount = percent;
        if (percent <= 0.0f && !this.isFadingInGameOver)
        {
            this.StartCoroutine(this.FadeInGameOver());
        }
    }

    public void Respawn() {
        start = false;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void Exit() { 
        Application.Quit();
    }

    private static UIManager instance = null;
    public static UIManager Instance => instance;
    private class PlayerStatistics
    {
        public int coinCounter = 0;

    }

    private PlayerStatistics statistics;
    private void Awake()
    {
        instance = this;
        this.statistics = new PlayerStatistics() { coinCounter = 0 };
    }
    public void CollectCoin()
    {
        this.statistics.coinCounter++;
        string coinText = $"Coins: {this.statistics.coinCounter} ";
        this.coinCounterText.text = coinText;
    }


    [SerializeField] private CanvasGroup hudCanvasGroup;
    [SerializeField] private CanvasGroup gameOverCanvaseGroup;
    [SerializeField] private float fadingTime = 2.0f;
    private bool isFadingInGameOver = false;
    private IEnumerator FadeInGameOver()
    {
        this.isFadingInGameOver = true;
        float timer = 0.0f;
        while (timer < this.fadingTime)
        {
        float percent = timer / this.fadingTime;
            this.hudCanvasGroup.alpha = 1.0f - percent;
            this.gameOverCanvaseGroup.alpha = percent;
            yield return null;
            timer += Time.deltaTime;
        }
        this.hudCanvasGroup.alpha = 0.0f;
        this.gameOverCanvaseGroup.alpha = 1.0f;
    }

    private IEnumerator FadeIn()
    {
        float timer = 0.0f;
        while (timer < this.fadingTime)
        {
            float percent = timer / this.fadingTime;
            this.hudCanvasGroup.alpha = percent;
            if (!start) this.gameOverCanvaseGroup.alpha = 1.0f - percent;
            yield return null;
            timer += Time.deltaTime;
        }
        this.hudCanvasGroup.alpha = 1.0f;
        this.gameOverCanvaseGroup.alpha = 0.0f;
    }

}