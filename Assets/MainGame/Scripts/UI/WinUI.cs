using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinUI : MonoBehaviour
{
    public static Action OnGetCoinClicked;
    [SerializeField] private Button getCoinBtn;
    [SerializeField] private TMP_Text textWin;

    private void Start()
    {
        SoundManager.Instance.PlaySFX(SoundType.Win);
        getCoinBtn.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySFX(SoundType.GetCoin);
            OnGetCoinClicked?.Invoke();
            UIManager.Instance.HideUI(UIName.WinUI);
        });

        LevelManager.Instance.OnWinGame += SetText;
        
    }

    public void SetText()
    {
        textWin.text = "CHUC MUNG BAN DA CHIEN THANG";
    }

}
