using UnityEngine;
using TMPro;
public class ChatItemWidget : MonoBehaviour
{
    [SerializeField, Header("聊天频道")] private TMP_Text _texChannel;
    [SerializeField, Header("昵称")] private TMP_Text _texNickName;
    [SerializeField, Header("聊天内容")] private TMP_Text _texMsg;

    public void RefreshUI(string channel, string nickName, string msg)
    {
        _texChannel.SetText(channel);
        _texNickName.SetText(nickName);
        _texMsg.SetText(msg);
    }
}
