using UnityEngine;

public class TalkWindow : WindowBase
{
    public void OnShoppingBtnClicked()
    {
        UIRoot.Instance.MainViewCtrl.ShowMainWindow(WindowType.ShopWindow);
        CloseWindow();
    }
}
