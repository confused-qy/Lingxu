using UnityEngine;
using Google.Protobuf;
using Protocol;
using System;

public class CreateRoleCtrl : CtrlBase
{
    private CreateRoleView _createRoleView;
    public CreateRoleCtrl(UIBase view) : base(view)
    {
        _createRoleView = view as CreateRoleView;
        _createRoleView.InitView();
        RegistCommand();
    }

    public void RegistCommand()
    {
        // 注册命令逻辑
        SocketDispatcher.Instance.AddEventHandler(NetDefine.CMD_CreateRoleCode, OnCreateRoleHandle);
        SocketDispatcher.Instance.AddEventHandler(NetDefine.CMD_StartGameCode, OnStartGameHandle);
        
        _createRoleView.RegistCreateRoleBtnClickAction(OnCreateRoleBtnClicked);
        _createRoleView.RegistStartGameBtnClickAction(OnStartGameBtnClicked);
    }

    private void OnStartGameHandle(ByteString data)
    {
        // 处理开始游戏的返回逻辑
        StartGameRet ret = StartGameRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("开始游戏成功:" + ret.ToString());
        }

        // 1.缓存主角信息
        Global.Instance.MRInfo = ret.MainRoleInfo;

        // 2.加载主城场景
        SceneMgr.Instance.LoadScene(SceneType.Scene_MainCity, () =>
        {
            // 场景加载完成后的回调逻辑
            Debug.Log("主城场景加载完成");

            // 3.隐藏创建角色和选择角色的UI
            UIRoot.Instance.CreateRoleViewCtrl.ShowView(false);

            // 4.初始化主城UI
            UIRoot.Instance.InitMainCtrl();
        });
    }

    private void OnStartGameBtnClicked(int obj)
    {
        // 处理开始游戏按钮点击逻辑
        StartGameReq req = new StartGameReq()
        {
            RoleId = obj,
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_StartGameCode, req.ToByteString());
    }

    private void OnCreateRoleHandle(ByteString data)
    {
        // 处理创建角色的返回逻辑
        CreateRoleRet ret = CreateRoleRet.Parser.ParseFrom(data);
        if (ret != null && ret.CmdCode == CmdCode.Succeed)
        {
            Debug.Log("创建角色成功:" + ret.ToString());
            TipsMgr.Instance.ShowSystemTips("创建角色成功！");
            ShowWindow(WindowType.SelectRoleWindow, ret);
        }
        else
        {
            Debug.LogWarning($"创建角色失败：{ret?.CmdCode}");
            TipsMgr.Instance.ShowSystemTips(ret?.CmdCode == CmdCode.NicknameExist
                ? "角色昵称已存在，请更换昵称或重新登录选择已有角色"
                : "创建角色失败，请检查服务器日志后重试");
        }
    }
    private void OnCreateRoleBtnClicked(string nickname)
    {
        CreateRoleReq req = new CreateRoleReq()
        {
            AccountId = Global.Instance.LoginInfo.AccountId,
            GameServerId = Global.Instance.LoginInfo.GameServer.ServerId,
            Nickname = nickname,
            JobId = 1 // 默认剑修
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_CreateRoleCode, req.ToByteString());
    }

    private void OnStartGameBtnClicked()
    {
        // TODO: 接入进入游戏的协议与场景切换。
        TipsMgr.Instance.ShowSystemTips("进入游戏功能暂未开放");
    }

}
