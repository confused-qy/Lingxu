namespace GameServer;

class GameApp
{
    static void Main(string[] args)
    {
        NetClient client = new NetClient(NetDefine.IPHost, NetDefine.CenterServerPort, ClientType.GameServer);
        client.StartConnect();

        NetServer server = new NetServer(client);
        server.StartServer(NetDefine.IPHost, NetDefine.GameServerPort);

        Game_LoginCtrl loginCtrl = new Game_LoginCtrl();
        server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);

        server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);

        server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
        client.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);

        Game_RoleCtrl roleCtrl = new Game_RoleCtrl();
        server.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);
        client.RegistCommand(NetDefine.CMD_RoleSkillInfoCode, roleCtrl);


        while (true)
        {
            Thread.Sleep(1); // 防止 CPU 占用过高
        }
    }
}
