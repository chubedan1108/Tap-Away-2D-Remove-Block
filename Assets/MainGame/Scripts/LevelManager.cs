using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    public Action<int> OnLevelChange;
    public Action OnWinGame;
    [SerializeField] private List<LevelSO> levelSOList = new();
    [SerializeField] private int currentLevelIndex;
    public int CurrentLevelIndex => currentLevelIndex;
    private GameObject currentSession;

    public void SpawnCurrentLevel()
    {
        currentSession = new GameObject("LevelSession");
        LevelSession levelSession = currentSession.AddComponent<LevelSession>();
        currentSession.transform.parent = transform;
        currentSession.transform.localPosition = Vector3.zero;

        levelSession.SetLevelSO(levelSOList[currentLevelIndex]);
        OnLevelChange?.Invoke(currentLevelIndex);
    }

    public void DestroyLevelSession()
    {
        if (currentSession == null) return;
        Destroy(currentSession);
    }

    public void SpawnNextLevel()
    {
        DestroyLevelSession();
        currentLevelIndex++;
        OnLevelChange?.Invoke(currentLevelIndex);
        if (currentLevelIndex > levelSOList.Count)
        {
            OnWinGame?.Invoke();
            Debug.Log("---------HET GAME--------");
            return;
        }
        SpawnCurrentLevel();
    }
}


