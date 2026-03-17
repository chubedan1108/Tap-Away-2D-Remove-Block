using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private int coin = 0;
    public int Coin
    {
        get => coin;
        set => coin = value;
    }


    private void Start()
    {
        LevelSession.OnLoseGame += LevelSession_OnLoseGame;
        LevelSession.OnWinLevel += LevelSession_OnWinLevel;
        WinUI.OnGetCoinClicked += HandleGetCoin;
        LoseUI.OnRetryGame += HandleRetryGame;


        UIManager.Instance.ShowUI(UIName.GamePlayUI);
        LevelManager.Instance.SpawnCurrentLevel();
    }

    private void OnDisable()
    {
        LevelSession.OnWinLevel -= LevelSession_OnWinLevel;
        LevelSession.OnLoseGame -= LevelSession_OnLoseGame;
        WinUI.OnGetCoinClicked -= HandleGetCoin;
        LoseUI.OnRetryGame -= HandleRetryGame;

    }

    private void HandleRetryGame()
    {
        LevelManager.Instance.DestroyLevelSession();
        LevelManager.Instance.SpawnCurrentLevel();
    }

    private void HandleGetCoin()
    {
        coin += 10;
        GamePlayUI gamePlayUI = UIManager.Instance.GetActiveUI<GamePlayUI>(UIName.GamePlayUI);
        gamePlayUI.SetCointCountText(coin);
        LevelManager.Instance.SpawnNextLevel();
    }

    private void LevelSession_OnWinLevel(object sender, EventArgs e)
    {
        Debug.Log("Win level -- Next Level");
        UIManager.Instance.ShowUI(UIName.WinUI);
        LevelManager.Instance.DestroyLevelSession();
    }

    private void LevelSession_OnLoseGame(object sender, EventArgs e)
    {
        UIManager.Instance.ShowUI(UIName.LoseUI);
        LevelManager.Instance.DestroyLevelSession();
    }



}
