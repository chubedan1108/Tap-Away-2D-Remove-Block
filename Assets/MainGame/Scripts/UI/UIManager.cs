using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{ //Resources UI Manager

    // Luu tru UI active trong canvas
    [SerializeField] private Dictionary<UIName, GameObject> activeUIs = new();
    [SerializeField] private Transform uiRoot;

   public GameObject ShowUI (UIName ui)
    {
        // 1. Da mo roi thi tra ve luon
        if (activeUIs.ContainsKey(ui))
        {
            return activeUIs[ui];
        }

        // 2. Load prefab tu thu muc Resources/UI
        string uiName = ui.ToString();
        GameObject prefab = Resources.Load<GameObject>($"UI/{uiName}");

        if(prefab == null)
        {
            Debug.Log($"Khong tim thay UI prefab : UI/{uiName}");
            return null;
        }

        // 3. Tao Instance va lam con cua uiRoot(Canvas)
        GameObject uiInstance = Instantiate(prefab, uiRoot);
        uiInstance.SetActive(true);
        activeUIs[ui] = uiInstance;

        return uiInstance;
    }

    public void HideUI(UIName ui)
    {
        if(activeUIs.TryGetValue(ui, out GameObject uiInstance)){
            Destroy(uiInstance);
            activeUIs.Remove(ui);
        }
    }

    // 4. Lay component cua UI dang mo de goi ham ben trong no
    public T GetActiveUI<T>(UIName ui) where T : Component
    {
        if(activeUIs.TryGetValue(ui, out GameObject uiInstance))
        {
            return uiInstance.GetComponent<T>();
        }
        return null;
    }

    public void HideAllUI()
    {
        foreach(var ui in activeUIs.Values)
        {
            Destroy(ui);
        }
        activeUIs.Clear();
    }

}
