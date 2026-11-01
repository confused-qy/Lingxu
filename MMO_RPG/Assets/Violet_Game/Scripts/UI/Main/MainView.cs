using UnityEngine;

/**
 * 主城场景相关view，包括角色信息，聊天窗口，小地图，背包信息，技能信息，NPC等等
 */

public class MainView : UIBase
{
    [SerializeField, Header("角色当前信息窗口")] private RoleCurrentInfoWindow _roleCurrentInfoWindow;
    public override void InitView()
    {
        base.InitView();
        windowDic[WindowType.RoleCurrentInfoWindow] = _roleCurrentInfoWindow;

        _roleCurrentInfoWindow.InitWindow();
    }
}
