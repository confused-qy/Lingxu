using UnityEngine;

public class ShopWindow : WindowBase
{
    [SerializeField] private Transform _content;

    private void Start()
    {
        AddGoodsItem();
    }

    private void AddGoodsItem()
    {
        string[] names =
        {
            "金创药（小）", "金创药（中）", "金创药（大）", "回灵丹",
            "聚气丹", "凝神丹", "培元丹", "筑基丹",
            "青锋剑", "玄铁剑", "流云袍", "玄武甲",
            "疾风靴", "白玉冠", "碧玉佩", "乾坤袋",
            "初级灵石", "中级灵石", "传送符", "回城符"
        };
        string[] icons =
        {
            "Item_2001", "Item_2002", "item_2003", "item_2005",
            "Item_2201", "Item_2202", "Item_2301", "Item_2401",
            "Item_2501", "Item_2601", "Item_2701", "Item_2801",
            "Item_2901", "Item_3001", "Item_3101", "Item_3201"
        };

        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/GoodsItemWidget")
            .Completed += handle =>
            {
                if (handle.Status != YooAsset.EOperationStatus.Succeed)
                {
                    Debug.LogError($"商品项预制体加载失败：{handle.LastError}");
                    return;
                }
                for (int i = 0; i < names.Length; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        Debug.LogError("商品项预制体实例化失败");
                        return;
                    }
                    go.SetParent(_content);
                    GoodsItemWidget widget = go.GetComponent<GoodsItemWidget>();
                    if (widget != null)
                    {
                        widget.RefreshUI(names[i], (i + 1) * 100, icons[i % icons.Length]);
                    }
                    go.SetActive(true);
                }
            };
    }
}
