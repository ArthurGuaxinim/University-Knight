
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Timer")]
    [SerializeField] private float timeRemaining = 60f;
    [SerializeField] private TMP_Text timerText;

    [Header("Pontuação")]
    [SerializeField] private TMP_Text scoreText;

    private int score = 0;

    [Header("Painéis de Resultado")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject formouPanel;

    [Header("Textos do FORMOU")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text recordText;

    private bool gameEnded = false;

    private const string HighScoreKey = "HighScore";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
        formouPanel.SetActive(false);

        UpdateScoreUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndGame(false);
        }

        UpdateTimerUI();
    }

    public void AddPoints(int amount)
    {
        if (gameEnded)
            return;

        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Pontos: " + score;
    }

    private void UpdateTimerUI()
    {
        timerText.text = "Tempo: " +
            Mathf.CeilToInt(timeRemaining);
    }

    // Chamado pela linha de chegada
    public void FinishLevel()
    {
        if (gameEnded)
            return;

        EndGame(true);
    }

    private void EndGame(bool victory)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        // Bônus de 10 pontos por segundo restante
        if (victory)
        {
            score += Mathf.CeilToInt(timeRemaining) * 10;
        }

        UpdateScoreUI();
        UpdateTimerUI();

        // Atualiza o recorde
        int record = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (score > record)
        {
            record = score;

            PlayerPrefs.SetInt(HighScoreKey, record);
            PlayerPrefs.Save();
        }

        // Exibe somente o painel correspondente
        gameOverPanel.SetActive(!victory);
        formouPanel.SetActive(victory);

        // Preenche os textos da tela de vitória
        if (victory)
        {
            resultTitleText.text = "VOCÊ VENCEU!";
            finalScoreText.text = "Pontuação final: " + score;
            recordText.text = "Recorde: " + record;
        }

        Time.timeScale = 0f;
    }

    // Volta ao menu para escolher personagem
    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }
}