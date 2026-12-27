using System;
using UnityEngine;
using Protocol;
using Google.Protobuf;

public class MainCityMgr : MonoBehaviour
{
    public static MainCityMgr Instance { get; private set; }

    private MainRoleInfo _mrInfo;

    void Awake()
    {
        Instance = this;
        _mrInfo = Global.Instance.MRInfo;
    }
   
    void Start()
    {
        // 1. 创建主角
        CreateRole(RoleType.MainRole, _mrInfo.BaseInfo, "Role/Role_JX");

        // 2. 向服务端发送，主角进入主城
        EnterWorldReq enterWorldReq = new EnterWorldReq()
        {
            RoleId = _mrInfo.BaseInfo.RoleId,
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_EnterWorldCode, enterWorldReq.ToByteString());

    }

    private void CreateRole(RoleType mainRole, RoleBaseInfo baseInfo, string prefabPath)
    {
        ResourceMgr.Instance.LoadPrefabAsync(prefabPath, (GameObject role) =>
        {
            if (role == null)
            {
                return;
            }

            role.transform.localPosition = new Vector3(60.9000015f, 12.2200003f, 87.0999985f);
            // 预制体已挂载 MainRoleCtrl，复用它，避免两个控制器同时移动角色。
            RoleCtrlBase roleCtrl = role.GetComponent<RoleCtrlBase>();

            if (roleCtrl != null)
            {
                roleCtrl.InitCtrl(mainRole, baseInfo);
            }
        });
    }
}
