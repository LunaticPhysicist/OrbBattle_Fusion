using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text player0ScoreText;
    [SerializeField] private TMP_Text player1ScoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    private void Update()
    {
        if (ScoreManager.Instance == null)
            return;

        player0ScoreText.text = $"P1: {ScoreManager.Instance.Player0Score}";
        player1ScoreText.text = $"P2: {ScoreManager.Instance.Player1Score}";

        if (ScoreManager.Instance.GameOver)
        {
            if (gameOverPanel != null && !gameOverPanel.activeSelf)
                gameOverPanel.SetActive(true);

            if (gameOverText != null)
            {
                string winnerName = ScoreManager.Instance.WinnerIndex == 0 ? "Player 1" : "Player 2";
                gameOverText.text = $"Winner: {winnerName}";
            }
        }
        else
        {
            if (gameOverPanel != null && gameOverPanel.activeSelf)
                gameOverPanel.SetActive(false);
        }
    }
}
