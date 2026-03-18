using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelSession : MonoBehaviour
{   
    public static event EventHandler OnWinLevel; // clear
    public static event EventHandler OnLoseGame; // clear
    public static Action<int> OnMoveCountChange;

    private LevelSO levelSO;
    private List<Block> remainBlockList = new();
    private int currentMoveCount = 0;
    private void Start()
    {

        Init();

        Block.OnDestroyBlock += Block_OnDestroyBlock;
        Block.OnTapBlock += Block_OnTapBlock;
        GamePlayUI.OnAddMove += GamePlayUI_OnAddMove;
    }

    private void GamePlayUI_OnAddMove(int obj)
    {
        currentMoveCount += obj;
        OnMoveCountChange(currentMoveCount);
    }

    private void OnDisable()
    {
        Block.OnTapBlock -= Block_OnTapBlock;
        Block.OnDestroyBlock -= Block_OnDestroyBlock;
        GamePlayUI.OnAddMove -= GamePlayUI_OnAddMove;
    }

    private void Init()
    {
        Transform levelPrefab = Instantiate(levelSO.levelPrefab);
        levelPrefab.parent = transform;
        remainBlockList = new List<Block>(levelPrefab.GetComponentsInChildren<Block>());

        Camera.main.GetComponent<CameraFit>().FitToLevel(levelPrefab);

        currentMoveCount = levelSO.moveCount;
        OnMoveCountChange?.Invoke(currentMoveCount);
    }
    private void Block_OnTapBlock(object sender, System.EventArgs e)
    {
        currentMoveCount--;
        OnMoveCountChange?.Invoke(currentMoveCount);
        CheckState();
    }

    private void Block_OnDestroyBlock(object sender, System.EventArgs e)
    {
        remainBlockList.Remove(sender as Block);
        CheckState();
    }
    private bool HasAnyBlockValid()
    {
        if (remainBlockList.Count == 0) return true;
        foreach (var block in remainBlockList)
        {
            if (block.HasPath())
                {
                    Debug.Log("Van di chuyen duoc");
                    return true;
                }
            
        }
       //Khong con block nao di chuyen duoc
        return false;
    }
    public void SetLevelSO(LevelSO level)
    {
        this.levelSO = level;
    }

    private void CheckState()
    {
       
        if(currentMoveCount == 0 && remainBlockList.Count == 1)
        {
            Debug.Log("Bug tiem nang");
            OnWinLevel?.Invoke(this, EventArgs.Empty);
            return;
        }
        if (remainBlockList.Count == 0)
        {
            //Het block trong session
            OnWinLevel?.Invoke(this, EventArgs.Empty);
            return;

        }
        if (!HasAnyBlockValid() || currentMoveCount <= 0)
        {
            //Khong con duong di hoac khong con moves 
            OnLoseGame?.Invoke(this, EventArgs.Empty);
            return;
        } 
    }
}
