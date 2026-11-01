using UnityEngine;

public class MainCtrl : CtrlBase
{
    private MainView _mainView;

    public MainCtrl(UIBase view) : base(view)
    {
        _mainView = view as MainView;
        _mainView.InitView();
    }
}
