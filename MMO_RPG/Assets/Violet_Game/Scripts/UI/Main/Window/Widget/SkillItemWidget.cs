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


    public void RefreshUI()
    {
        
    }
}
