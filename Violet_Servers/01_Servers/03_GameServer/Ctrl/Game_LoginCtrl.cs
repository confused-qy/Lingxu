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
            case NetDefine.CMD_StartGameCode:
                // 处理进入游戏响应
                OnStartGameResultHandle(session, basePackage);
                break;
            default:
                // 处理其他响应
                break;
        }
    }

    private void OnStartGameResultHandle(Session session, BasePackage basePackage)
    {
        // 处理进入游戏响应的具体逻辑
        StartGameRet startGameRet = StartGameRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnStartGameResultHandle: " + startGameRet.ToString());

        // 把数据发送给网关服务器
        if (session != null)
        {
            session.SendData(basePackage);
        }
    }

    private void OnCreateRoleResultHandle(Session session, BasePackage basePackage)
    {
        // 处理创建角色响应的具体逻辑
        CreateRoleRet createRoleRet = CreateRoleRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnCreateRoleResultHandle: " + createRoleRet.ToString());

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
        LogMsg.Info("OnLoginGameServerResultHandle: " + loginGameServerRet.ToString());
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
            case NetDefine.CMD_StartGameCode:
                // 处理进入游戏命令
                OnStartGameHandle(serverBase, basePackage);
                break;
            default:
                // 处理其他命令
                break;
        }
    }

    private void OnStartGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理进入游戏命令的具体逻辑
        StartGameReq startGameReq = StartGameReq.Parser.ParseFrom(basePackage.Data);
        serverBase._client.SendData(basePackage); // 作为客户端，向中心服务器发送进入游戏请求

        LogMsg.Info($"Received start game request: role_id={startGameReq.RoleId}");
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