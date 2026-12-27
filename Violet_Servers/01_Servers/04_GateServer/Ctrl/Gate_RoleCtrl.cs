using System.Net.Http.Headers;
using Protocol;

internal class Gate_RoleCtrl : IContainer
{
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);

        // 游戏服务器作为客户端，收到中心服务器的响应
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RoleSkillInfoCode:
                // 处理角色技能信息响应
                OnRoleSkillInfoResultHandle(session, basePackage);
                break;
            default:
                // 处理其他响应
                break;
        }
    }

    private void OnRoleSkillInfoResultHandle(Session session, BasePackage basePackage)
    {
        // 处理角色技能信息响应的具体逻辑
        RoleSkillInfoRet roleSkillInfoRet = RoleSkillInfoRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleSkillInfoResultHandle: " + roleSkillInfoRet.ToString());
        if (roleSkillInfoRet.CmdCode != CmdCode.Succeed)
        {
            session.SendError(basePackage, roleSkillInfoRet.CmdCode);
            return;
        }
        // 把数据发送给客户端
        if (session != null)
        {
            session.SendData(basePackage);
        }
    }

    public void OnInit()
    {

    }

    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_EnterWorldCode:
                // 处理进入世界命令
                OnEnterWorldHandle(serverBase, basePackage);
                break;
            default:
                // 处理其他命令
                break;
        }
    }

    private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理进入世界命令的具体逻辑
        EnterWorldReq startGameReq = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
        serverBase._client.SendData(basePackage); // 作为客户端，向游戏逻辑服务器发送进入游戏请求

        LogMsg.Info($"Received enter world request: " + startGameReq.ToString());
    }
}