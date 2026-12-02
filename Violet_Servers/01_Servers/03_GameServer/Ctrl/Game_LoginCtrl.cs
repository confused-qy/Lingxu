using Protocol;

internal class Game_LoginCtrl : IContainer
{
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);

        // 游戏服务器作为客户端，收到中心服务器的响应
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_LoginGameServerCode:
                // 处理登录游戏服务器响应
                OnLoginGameServerResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                // 处理创建角色响应
                OnCreateRoleResultHandle(session, basePackage);
                break;
            default:
                // 处理其他响应
                break;
        }
    }

    private void OnCreateRoleResultHandle(Session session, BasePackage basePackage)
    {
        // 处理创建角色响应的具体逻辑
        CreateRoleRet createRoleRet = CreateRoleRet.Parser.ParseFrom(basePackage.Data);

        // 把数据发送给网关服务器
        if (session != null)
        {
            session.SendData(basePackage);
        }
    }

    private void OnLoginGameServerResultHandle(Session session, BasePackage basePackage)
    {
        // 处理登录游戏服务器响应的具体逻辑
        LoginGameServerRet loginGameServerRet = LoginGameServerRet.Parser.ParseFrom(basePackage.Data);
        // 把数据发送给网关服务器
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
            case NetDefine.CMD_LoginGameServerCode:
                // 处理登录游戏服务器命令
                OnLoginGameServerHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                // 处理创建角色命令
                OnCreateRoleHandle(serverBase, basePackage);
                break;
            default:
                // 处理其他命令
                break;
        }
    }

    private void OnCreateRoleHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理创建角色命令的具体逻辑
        CreateRoleReq createRoleReq = CreateRoleReq.Parser.ParseFrom(basePackage.Data);
        serverBase._client.SendData(basePackage); // 作为客户端，向中心服务器发送创建角色请求

        LogMsg.Info($"Received create role request: account_id={createRoleReq.AccountId}, nickname={createRoleReq.Nickname}, job_id={createRoleReq.JobId}");
    }

    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理登录游戏服务器命令的具体逻辑
        LoginGameServerReq loginGameServerReq = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);
        serverBase._client.SendData(basePackage); // 作为客户端，向中心服务器发送登录游戏服务器请求

        LogMsg.Info($"Received login game server request: account_id={loginGameServerReq.AccountId}, game_server_id={loginGameServerReq.GameServerId}");
    }
}