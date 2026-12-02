using UnityEngine;

/**
 * 主城场景相关view，包括角色信息，聊天窗口，小地图，背包信息，技能信息，NPC等等
 */

public class MainView : UIBase
{
    [SerializeField, Header("角色当前信息窗口")] private RoleCurrentInfoWindow _roleCurrentInfoWindow;
    [SerializeField, Header("技能信息窗口")] private SkillInfoWindow _skillInfoWindow;
    [SerializeField, Header("背包窗口")] private KnapsackWindow _knapsackWindow;
    [SerializeField, Header("聊天窗口")] private TalkWindow _talkWindow;
    [SerializeField, Header("商店窗口")] private ShopWindow _shopWindow;
    [SerializeField, Header("角色属性窗口")] private RoleAttributeWindow _roleAttributeWindow;

    public override void InitView()
    {
        base.InitView();
        windowDic[WindowType.RoleCurrentInfoWindow] = _roleCurrentInfoWindow;
        windowDic[WindowType.SkillInfoWindow] = _skillInfoWindow;
        windowDic[WindowType.KnapsackWindow] = _knapsackWindow;
        windowDic[WindowType.TalkWindow] = _talkWindow;
        windowDic[WindowType.ShopWindow] = _shopWindow;
        windowDic[WindowType.RoleAttributeWindow] = _roleAttributeWindow;

        _roleCurrentInfoWindow.InitWindow();
        _skillInfoWindow.InitWindow();
    }
}
