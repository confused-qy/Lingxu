using cfg;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using YooAsset;

public class SkillItemWidget : MonoBehaviour
{
    [SerializeField, Header("图标")] private Image _imgIcon;
    [SerializeField, Header("遮罩")] private Image _imgMask;

    [SerializeField, Header("技能名称")] private TMP_Text _texSkillName;
    [SerializeField, Header("技能等级")] private TMP_Text _texSkillLevel;
    [SerializeField, Header("技能描述")] private TMP_Text _texSkillDsc;


    public void RefreshUI(RoleSkillInfo roleSkillInfo)
    {
        if (roleSkillInfo != null)
        {
            _imgMask.gameObject.Show(roleSkillInfo.Level == 0);
            _texSkillLevel.SetText($"技能等级: {roleSkillInfo.Level}");
            SkillInfo skillInfo = LubanMgr.Instance.GetSkillInfoById(roleSkillInfo.SkillId);

            if (skillInfo != null)
            {
                ResourceMgr.Instance.LoadSpriteAsync(skillInfo.Icon, (Sprite sprite) =>
                {
                    if (sprite == null)
                    {
                        Debug.LogError($"技能图标加载失败: {skillInfo.Icon}");
                        return;
                    }
                    _imgIcon.sprite = sprite;
                });

                _texSkillName.SetText(skillInfo.Name);
                _texSkillDsc.SetText(skillInfo.Desc);
            }
        }
    }
}
