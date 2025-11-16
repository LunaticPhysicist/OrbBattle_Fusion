using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private NetworkGameManager gameManager;
    [SerializeField] private GameObject rootPanel;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<NetworkGameManager>();

        if (rootPanel == null)
            rootPanel = gameObject;
    }

    public void OnClickHost()
    {
        if (gameManager != null)
            gameManager.StartHostGame();

        if (rootPanel != null)
            rootPanel.SetActive(false);
    }

    public void OnClickJoin()
    {
        if (gameManager != null)
            gameManager.StartClientGame();

        if (rootPanel != null)
            rootPanel.SetActive(false);
    }
}
