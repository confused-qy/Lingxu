using UnityEngine;
using System.Collections.Generic;

/**
 * TipsMgr.cs
 * DESCRIPTION: 提示管理器
 */


public class TipsMgr : Singleton<TipsMgr>
{
    public void ShowSystemTips(string msg)
    {
        ResourceMgr.Instance.LoadPrefabAsync("UIPrefabs/TipsDialog/SystemTips", (GameObject go) =>
        {
            // Handle the loaded prefab
            if (go == null)
            {
                Debug.LogError("Failed to load SystemTips prefab.");
                return;
            }
            go.transform.SetParent(GameObject.Find("Canvas").transform);
            go.transform.localPosition = new Vector2(0, 160);
            go.transform.localScale = Vector3.one;

            SystemTips tips = go.GetComponent<SystemTips>();
            if (tips != null)
            {
                tips.RefreshUI(msg);
            }
        });
    }

    public void ShowBuyGoodsDialog()
    {
        ResourceMgr.Instance.LoadPrefabAsync("UIPrefabs/TipsDialog/BuyDialog", (GameObject go) =>
        {
            // Handle the loaded prefab
            if (go == null)
            {
                Debug.LogError("Failed to load BuyDialog prefab.");
                return;
            }
            go.SetParent(GameObject.Find("Canvas").transform);
        });
    }

    private List<GameObject> _itemTipsList = new List<GameObject>();
    private int _itemTipsRequest;
    public void ShowItemTips(Vector3 mousePos)
    {
        CloseItemTips();
        int request = _itemTipsRequest;
        ResourceMgr.Instance.LoadPrefabAsync("UIPrefabs/TipsDialog/EquipItemTips", (GameObject go) =>
        {
            // Handle the loaded prefab
            if (go == null)
            {
                Debug.LogError("Failed to load EquipItemTips prefab.");
                return;
            }
            if (request != _itemTipsRequest)
            {
                Object.Destroy(go);
                return;
            }
            _itemTipsList.Add(go);
            go.SetParent(GameObject.Find("Canvas").transform);

            RectTransform rectTrans = go.transform as RectTransform;
            Canvas canvas = go.GetComponentInParent<Canvas>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)go.transform.parent, mousePos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out Vector2 uiPos);
            rectTrans.localPosition = uiPos + new Vector2(rectTrans.rect.width / 2f, -rectTrans.rect.height / 2f);
            CanvasGroup group = go.GetComponent<CanvasGroup>() ?? go.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            go.SetActive(true);
        });
    }

    public void CloseItemTips()
    {
        _itemTipsRequest++;
        if (_itemTipsList.Count > 0)
        {
            foreach (var item in _itemTipsList)
            {
                GameObject.Destroy(item);
            }
            _itemTipsList.Clear();
        }
    }
}
