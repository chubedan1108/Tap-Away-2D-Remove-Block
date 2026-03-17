
using System;
using UnityEngine;
using UnityEngine.UI;

public class LoseUI : MonoBehaviour
{
    public static Action OnRetryGame;
    [SerializeField] private Button retryButton;
    private void Start()
    {
        SoundManager.Instance.PlaySFX(SoundType.Lose);
        retryButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySFX(SoundType.Button);
            OnRetryGame?.Invoke();
            UIManager.Instance.HideUI(UIName.LoseUI);
        });
    }
}
