using UnityEngine;
using UnityEngine.UI;
using TMPro;
using YooAsset;

/**
 * 角色当前信息窗口，包括角色的属性、装备、状态等信息
 */

public class RoleCurrentInfoWindow : WindowBase
{
    [SerializeField, Header("角色头像")] private Image _imgHead;
    [SerializeField, Header("角色名称")] private TMP_Text _texNickname;
    [SerializeField, Header("角色等级")] private TMP_Text _texJobLevel;
    [SerializeField, Header("角色血量")] private Slider _sliderHp;
    [SerializeField, Header("角色法力值")] private Slider _sliderMp;

    [SerializeField, Header("技能槽父节点")] private Transform _skillSlotParent;

    private string[] _skillKey = {"Q", "E", "R", "F", "1", "2", "3", "4", "5", "6"};

    public override void InitWindow()
    {
        // 加载技能槽预制体
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/SkillSlotWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                for (int i = 0; i < _skillKey.Length; i++)
                {
                    // 实例化技能槽预制体并设置父节点
                    GameObject go = handle.InstantiateSync();
                    go.SetParent(_skillSlotParent);
                    go.Show();
                    SkillSlotWidget widget = go.GetComponent<SkillSlotWidget>();
                    if (widget != null)
                    {
                        widget.RefreshUI(_skillKey[i]);
                    }
                }

            };
    }

    public override void RefreshUI(object obj)
    {
        // 刷新角色当前信息
    }
}
