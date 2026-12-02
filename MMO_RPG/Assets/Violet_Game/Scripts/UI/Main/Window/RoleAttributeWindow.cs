using UnityEngine;
using UnityEngine.EventSystems;

public class RoleAttributeWindow : WindowBase, IDragHandler
{
    [SerializeField, Header("装备区域")] private Transform _transEquips;

    public void OnDrag(PointerEventData eventData)
    {
        ((RectTransform)transform).anchoredPosition += eventData.delta;
    }

    private System.Collections.IEnumerator Start()
    {
        yield return new WaitUntil(() => Global.Instance != null && Global.Instance.YooPackage != null);
        AddWeraEquipSlot();
    }
    
    private void AddWeraEquipSlot()
    {
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/EquipSlotWidget")
            .Completed += handle =>
            {
                if (handle.Status != YooAsset.EOperationStatus.Succeed)
                {
                    Debug.LogError($"装备项预制体加载失败：{handle.LastError}");
                    return;
                }
                for (int i = 0; i < 10; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        Debug.LogError("装备项预制体实例化失败");
                        return;
                    }
                    go.SetParent(_transEquips);
                    go.SetActive(true);
                }
            };
    }
}
