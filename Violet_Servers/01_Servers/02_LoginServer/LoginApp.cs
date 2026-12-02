namespace LoginServer;
using System.Threading;
using Protocol;
using System;

class LoginApp
{
    static void Main(string[] args)
    {   
        NetClient client = new NetClient(NetDefine.IPHost, NetDefine.CenterServerPort, ClientType.LoginServer);
        client.StartConnect();

        NetServer server = new NetServer(client);
        server.StartServer(NetDefine.IPHost, NetDefine.LoginServerPort);

        LoginCtrl loginCtrl = new LoginCtrl();
        server.RegistCommand(NetDefine.CMD_RegistCode, loginCtrl);
        server.RegistCommand(NetDefine.CMD_LoginCode, loginCtrl);
        server.RegistCommand(NetDefine.CMD_GetServerListCode, loginCtrl);
        server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);

        client.RegistCommand(NetDefine.CMD_RegistCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_LoginCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_GetServerListCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);

        server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);

        // new Timer(_ =>
        // {
        //     BasePackage basePackage = new BasePackage()
        //     {
        //     };
        //     client.SendData(basePackage);
        // }, null, 5000, Timeout.Infinite);

        while (true)
        {
            Thread.Sleep(1); // 防止 CPU 占用过高
        }
    }
}
