using UnityEngine;

public class NpcCtrl : RoleCtrlBase
{
    internal void OpenTalk(MainRoleCtrl mainRole)
    {
        if (Vector3.Distance(transform.position, mainRole.transform.position) > 10f)
        {
            TipsMgr.Instance.ShowSystemTips("距离过远，请靠近些...");
            return;
        }

        transform.LookAtTarget(mainRole.transform);
        // Implement the logic to open the talk interface with the NPC
        Debug.Log($"Opening talk interface with NPC: {this.name} for Main Role: {mainRole.name}");
        UIRoot.Instance.MainViewCtrl.ShowMainWindow(WindowType.TalkWindow);
    }
}
