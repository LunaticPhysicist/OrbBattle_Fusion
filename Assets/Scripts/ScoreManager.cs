using Fusion;
using UnityEngine;

public class ScoreManager : NetworkBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Networked] public int Player0Score { get; set; }
    [Networked] public int Player1Score { get; set; }

    [Networked] public NetworkBool GameOver { get; set; }
    [Networked] public int WinnerIndex { get; set; }

    [SerializeField] private int scoreToWin = 50;

    public override void Spawned()
    {
        if (Instance == null)
            Instance = this;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (Instance == this)
            Instance = null;
    }

   
    public void AddOrb(int playerIndex, int amount)
    {
        if (!Object.HasStateAuthority)
            return;

        if (GameOver)
            return;

        if (playerIndex == 0)
            Player0Score += amount;
        else if (playerIndex == 1)
            Player1Score += amount;

        if (Player0Score >= scoreToWin)
        {
            GameOver = true;
            WinnerIndex = 0;
        }
        else if (Player1Score >= scoreToWin)
        {
            GameOver = true;
            WinnerIndex = 1;
        }
    }

    
    public bool TrySpendOrb(int playerIndex, int amount)
    {
        if (!Object.HasStateAuthority)
            return false;

        if (GameOver)
            return false;

        if (playerIndex == 0)
        {
            if (Player0Score < amount)
                return false;

            Player0Score -= amount;
            return true;
        }
        else if (playerIndex == 1)
        {
            if (Player1Score < amount)
                return false;

            Player1Score -= amount;
            return true;
        }

        return false;
    }
}
