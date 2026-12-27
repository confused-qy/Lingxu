using System;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnityEngine;

public class MainCtrl : CtrlBase
{
    private MainView _mainView;

    public MainCtrl(UIBase view) : base(view)
    {
        _mainView = view as MainView;
        _mainView.InitView();

        RegistCommand();
    }

    private void RegistCommand()
    {
        SocketDispatcher.Instance.AddEventHandler(NetDefine.CMD_RoleSkillInfoCode, OnRoleSkillInfoHandle);
    }

    private void OnRoleSkillInfoHandle(ByteString data)
    {
        RoleSkillInfoRet ret = RoleSkillInfoRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log($"Received role skill info: {ret}");

            // 更新UI
            UIRoot.Instance.MainViewCtrl.RefreshWindow(WindowType.SkillInfoWindow, ret.RoleSkillInfoLst);

        }
    }
}
