using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingUI : MonoBehaviour
{
    [SerializeField] private Button resumeButton;

    private void Start()
    {
        resumeButton.onClick.AddListener(() =>
        {
            
        });
    }
}
