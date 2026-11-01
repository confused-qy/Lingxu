using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static TMPro.TMP_Dropdown;
using YooAsset;
public class ChatWindow : WindowBase
{
    [SerializeField, Header("消息展示框")] private Transform _content;
    [SerializeField, Header("聊天频道下拉框")] private TMP_Dropdown _dropdown;
    [SerializeField, Header("聊天输入框")] private TMP_InputField _iptChat;

    private void Start()
    {
        _iptChat.onSelect.AddListener((string value) =>
        {
            // 当消息输入框被选中时，禁用其他操作
            PlayerInputCtrl.Instance.OnDisable();
        });
        _iptChat.onDeselect.AddListener((string value) =>
        {
            // 当消息输入框被取消选中时，恢复其他操作
            PlayerInputCtrl.Instance.OnEnable();
        });
    }
    public void OnSendBtnClicked()
    {
        // 1. 判断内容是否为空
        if (string.IsNullOrEmpty(_iptChat.text))
        {
            TipsMgr.Instance.ShowSystemTips("请输入聊天内容...");
            return;
        }
        // 2. 获取聊天频道
        OptionData optionData = _dropdown.options[_dropdown.value];
        if (optionData == null)
        {
            TipsMgr.Instance.ShowSystemTips("请选择聊天频道...");
            return;
        }

        // 3. 发送聊天消息 todo

        // 模拟聊天场景
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/ChatItemWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                GameObject go = handle.InstantiateSync();
                if (go == null) { return; }
                go.SetParent(_content);
                ChatItemWidget widget = go.GetComponent<ChatItemWidget>();
                if (widget != null)
                {
                    widget.RefreshUI(optionData.text, "昵称:", _iptChat.text);
                }
                _iptChat.text = "";
            };
        
    }
}
