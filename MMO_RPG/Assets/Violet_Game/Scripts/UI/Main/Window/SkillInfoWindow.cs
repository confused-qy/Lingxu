using UnityEngine;
using TMPro;
using YooAsset;

public class SkillInfoWindow : WindowBase
{
    [SerializeField, Header("父组件")]private Transform _content;

    [SerializeField, Header("职业")] private TMP_Text _texJob;
    [SerializeField, Header("点数")] private TMP_Text _texPoint;

    private void Start()
    {
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/SkillItemWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                for (int i = 0; i < 10; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        Debug.LogError("技能项预制体实例化失败");
                        return;
                    }
                    go.SetParent(_content);
                    SkillItemWidget widget = go.GetComponent<SkillItemWidget>();

                    if (widget != null)
                    {
                        widget.RefreshUI();
                    }
                }
            };
    }

    public override void RefreshUI(object obj)
    {
        // todo: 这里需要根据obj来刷新UI
    }
}
