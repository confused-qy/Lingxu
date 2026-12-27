using UnityEngine;
using UnityEngine.UI;
using TMPro;
using YooAsset;
using System;

/**
 * 角色当前信息窗口，包括角色的属性、装备、状态等信息
 */

public class RoleCurrentInfoWindow : WindowBase
{
    [SerializeField, Header("角色头像")] private Image _imgHead;
    [SerializeField, Header("角色名称")] private TMP_Text _texNickname;
    [SerializeField, Header("角色等级")] private TMP_Text _texJobLevel;
    [SerializeField, Header("角色血量")] private Slider _sliderHp;
    [SerializeField, Header("角色血量文本")] private TMP_Text _texHp;
    [SerializeField, Header("角色法力值")] private Slider _sliderMp;
    [SerializeField, Header("角色法力值文本")] private TMP_Text _texMp;

    [SerializeField, Header("技能槽父节点")] private Transform _skillSlotParent;

    private string[] _skillKey = {"Q", "E", "R", "F", "1", "2", "3", "4", "5", "6"};

    public override void InitWindow()
    {
        RefreshUI();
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

    public void RefreshUI()
    {
        // 刷新角色当前信息
        MainRoleInfo mrInfo = Global.Instance.MRInfo;
        if (mrInfo != null)
        {
            string headPath = "";
            string jobStr = "";
            if (mrInfo.JobId == 1)
            {
                headPath = "Icon/head_jianxiu";
                jobStr = "剑修";
            }
            ResourceMgr.instance.LoadSpriteAsync(headPath, (Sprite sprite) =>
            {
                if (_imgHead != null)
                    _imgHead.sprite = sprite;
            });

            _texNickname.SetText(mrInfo.BaseInfo.Nickname);
            _texJobLevel.SetText($" {jobStr}  Lv.{mrInfo.BaseInfo.Level}");

            float hpPercent = (float)mrInfo.BaseInfo.CurrHp / mrInfo.BaseInfo.MaxHp;
            _sliderHp.value = hpPercent;
            _texHp.SetText($"{mrInfo.BaseInfo.CurrHp}/{mrInfo.BaseInfo.MaxHp}  ({(int)(hpPercent * 100)}%)");

            float mpPercent = (float)mrInfo.BaseInfo.CurrMp / mrInfo.BaseInfo.MaxMp;
            _sliderMp.value = mpPercent;
            _texMp.SetText($"{mrInfo.BaseInfo.CurrMp}/{mrInfo.BaseInfo.MaxMp}  ({(int)(mpPercent * 100)}%)");
        }

    }
}
