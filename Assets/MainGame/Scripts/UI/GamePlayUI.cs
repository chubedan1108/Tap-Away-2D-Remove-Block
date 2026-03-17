
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayUI : MonoBehaviour
{
    public static event Action<int> OnAddMove;
    [SerializeField] private Button settingBtn;
    [SerializeField] private Button replayBtn;
    [SerializeField] private Button addMoveBtn;
    
    [SerializeField] private TMP_Text coinCountText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text moveCountText;


    private void Start()
    {
        Init();
    }

    private void Init()
    {
        LevelSession.OnMoveCountChange += UpdateMoveCountDisplay;
        LevelManager.Instance.OnLevelChange += UpdateLevelDisplay;
        UpdateLevelDisplay(LevelManager.Instance.CurrentLevelIndex);

        settingBtn.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySFX(SoundType.Button);
        });
        replayBtn.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySFX(SoundType.Button);

            LevelManager.Instance.DestroyLevelSession();
            LevelManager.Instance.SpawnCurrentLevel();
        });

        addMoveBtn.onClick.AddListener(() => { 
            OnAddMove?.Invoke(10);
        });
    }

    private void OnDisable()
    {
        LevelSession.OnMoveCountChange -= UpdateMoveCountDisplay;
        LevelManager.Instance.OnLevelChange -= UpdateLevelDisplay;
    }
    public void UpdateMoveCountDisplay (int moveCount)
    {
        moveCountText.text = moveCount.ToString() + " moves";
    }

    public void UpdateLevelDisplay(int levelIndex)
    {
        levelText.text = "Level " + (levelIndex + 1).ToString();
       
    }
    public void SetCointCountText(int cointCount)
    {
        coinCountText.text = cointCount.ToString();
    }

   
}
