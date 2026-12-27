using Google.Protobuf;
using Protocol;

internal class Center_RoleCtrl : IContainer
{
    private Center_RoleModel _roleModel;

    public Center_RoleCtrl(Center_RoleModel roleModel)
    {
        _roleModel = roleModel;
    }

    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        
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
        LogMsg.Info($"Received enter world request: " + startGameReq.ToString());

        // 1. 返回角色技能信息
        RoleSkillInfoRet ret = _roleModel.RoleSkillInfo(startGameReq);
        LogMsg.Info($"RoleSkillInfoRet: " + ret.ToString());
        serverBase.SendData(basePackage, NetDefine.CMD_RoleSkillInfoCode, ret.ToByteString());
    }
}

