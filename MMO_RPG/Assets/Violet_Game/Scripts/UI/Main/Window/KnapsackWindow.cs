using UnityEngine;
using TMPro;
using YooAsset;
using UnityEngine.EventSystems;

public class KnapsackWindow : WindowBase, IDragHandler
{
    [SerializeField, Header("背包slot复组件")] private Transform _content;
    [SerializeField, Header("金币")] private TMP_Text _texGold;
    [SerializeField, Header("灵石")] private TMP_Text _texLS;

    private RectTransform _rectTransform;

    string[] _spriteNames = {"Item_2001", "Item_2002", "item_2003", "item_2005", "Item_2201", "Item_2202", "Item_2001", "Item_2301", "Item_2401", "Item_2501", "Item_2601"};
        
    private void Start()
    {
        _rectTransform = transform as RectTransform;
        AddItemSlot();
    }
    public override void RefreshUI(object obj)
    {

    }

    private void AddItemSlot()
    {
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/KnapsackSlotWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                for (int i = 0; i < 100; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        Debug.LogError("背包slot预制体实例化失败");
                        return;
                    }
                    go.SetParent(_content);
                    KnapsackSlotWidget widget = go.GetComponent<KnapsackSlotWidget>();

                    if (widget != null)
                    {
                        // 模拟10个slot的刷新
                        if (i < 10)
                        {
                            widget.RefreshUI(i + 1, _spriteNames[i]);
                        }
                        else
                        {
                            widget.RefreshUI(0, "");
                        }
                    }
                    go.SetActive(true);
                }
            };
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // 拖拽窗口
        _rectTransform.anchoredPosition += eventData.delta;
    }
}
