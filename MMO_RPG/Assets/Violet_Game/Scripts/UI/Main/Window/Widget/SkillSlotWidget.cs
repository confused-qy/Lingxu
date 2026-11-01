using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SkillSlotWidget : MonoBehaviour
{
    [SerializeField, Header("技能图标")] private Image _icon;
    [SerializeField, Header("技能按键")] private TMP_Text _texKey;
    [SerializeField, Header("技能冷却遮罩")] private Image _imgMask;
    [SerializeField, Header("技能冷却文本")] private TMP_Text _texCD;


    public void RefreshUI(string key)
    {
        _texKey.SetText(key);
        _imgMask.gameObject.Show(false);
    }
}
