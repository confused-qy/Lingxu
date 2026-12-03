using Protocol;
using Google.Protobuf;

// 中心服务器与登录服务器的控制器
public class Center_LoginCtrl : IContainer
{
    private LoginModel _loginModel;

    public Center_LoginCtrl(LoginModel loginModel)
    {
        _loginModel = loginModel;
    }

    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理来自登录服务器的命令
    }

    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理与登录服务器的连接
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RegistCode:
                // 处理注册命令
                OnRegistHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_LoginCode:
                // 处理登录命令
                OnLoginHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_GetServerListCode:
                // 处理获取服务器列表命令
                OnGetServerListHandle(serverBase, basePackage);
                break;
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

    public void OnInit()
    {
        // 初始化与登录服务器的连接
    }

    private void OnStartGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        StartGameReq startGameReq = StartGameReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received start game request: " + startGameReq.ToString());
        StartGameRet startGameRet = _loginModel.StartGame(startGameReq);
        LogMsg.Info($"Start game result: " + startGameRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, startGameRet.ToByteString());
    }
    
    private void OnRegistHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理注册命令的具体逻辑
        RegistReq registReq = RegistReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received registration request: " + registReq.ToString());
        RegistRet registRet = _loginModel.RegistAccount(registReq);
        LogMsg.Info($"Registration result: " + registRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, registRet.ToByteString());
    }

    private void OnLoginHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理登录命令的具体逻辑
        LoginReq loginReq = LoginReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received login request: " + loginReq.ToString());
        LoginRet loginRet = _loginModel.LoginAccount(loginReq);
        LogMsg.Info($"Login result: " + loginRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, loginRet.ToByteString());
    }

    private void OnGetServerListHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理获取服务器列表命令的具体逻辑
        GateServerListReq getServerListReq = GateServerListReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received get server list request: " + getServerListReq.ToString());
        GateServerListRet getServerListRet = _loginModel.GetServerList(getServerListReq);
        LogMsg.Info($"Get server list result: " + getServerListRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, getServerListRet.ToByteString());
    }
    
    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理登录游戏服务器命令的具体逻辑
        LoginGameServerReq loginGameServerReq = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received login game server request: " + loginGameServerReq.ToString());
        LoginGameServerRet loginGameServerRet = _loginModel.LoginGameServer(loginGameServerReq);
        LogMsg.Info($"Login game server result: " + loginGameServerRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, loginGameServerRet.ToByteString());
    }
    
    private void OnCreateRoleHandle(ServerBase serverBase, BasePackage basePackage)
    {
        // 处理创建角色命令的具体逻辑
        CreateRoleReq createRoleReq = CreateRoleReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info($"Received create role request: " + createRoleReq.ToString());
        CreateRoleRet createRoleRet = _loginModel.CreateRole(createRoleReq);
        LogMsg.Info($"Create role result: " + createRoleRet.ToString());
        serverBase.SendData(basePackage, basePackage.ProtoCode, createRoleRet.ToByteString());
    }
}