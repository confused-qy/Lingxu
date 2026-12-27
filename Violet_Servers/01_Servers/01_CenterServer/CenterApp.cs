using SqlSugar;
using System;
using System.Threading;
using cfg;
namespace CenterServer;

class CenterApp
{
    static void Main(string[] args)
    {
        NetServer server = new NetServer(null);
        server.StartServer(NetDefine.IPHost, NetDefine.CenterServerPort);

        SqlSugarClient db = DBMgr.Instance.InitDB();
        LubanMgr.Instance.Init();
        Center_LoginCtrl centerLoginCtrl = new Center_LoginCtrl(new LoginModel(db));
        server.RegistCommand(NetDefine.CMD_RegistCode, centerLoginCtrl);
        server.RegistCommand(NetDefine.CMD_LoginCode, centerLoginCtrl);
        server.RegistCommand(NetDefine.CMD_GetServerListCode, centerLoginCtrl);
        server.RegistCommand(NetDefine.CMD_LoginGameServerCode, centerLoginCtrl);
        server.RegistCommand(NetDefine.CMD_CreateRoleCode, centerLoginCtrl);
        server.RegistCommand(NetDefine.CMD_StartGameCode, centerLoginCtrl);

        Center_RoleCtrl centerRoleCtrl = new Center_RoleCtrl(new Center_RoleModel(db));
        server.RegistCommand(NetDefine.CMD_EnterWorldCode, centerRoleCtrl);

        while (true)
        {
            Thread.Sleep(1); // 防止 CPU 占用过高
        }
    }
}
