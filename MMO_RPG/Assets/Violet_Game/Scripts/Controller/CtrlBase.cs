using System;
using UnityEngine;
using Protocol;
using Google.Protobuf.Collections;

/**
* 控制器基类
*/

public class CtrlBase : IDisposable
{
    protected UIBase _view; 
    public CtrlBase(UIBase view)
    {
        // 初始化
        _view = view;
    }

    public virtual void ShowView(bool isShow = true)
    {
        // 显示视图
        _view.Show(isShow);
    }

    public virtual void ShowWindow(WindowType windowType, object obj = null)
    {
        if (!_view.gameObject.activeSelf)
        {
            _view.Show(true);
        }
        _view.ShowWindow(windowType, obj);
    }

    public virtual void RefreshWindow(WindowType windowType, object obj = null)
    {
        _view.RefreshWindow(windowType, obj);
    }

    public virtual void ShowMainWindow(WindowType windowType, object obj = null)
    {
        // 显示窗口
        if (!_view.gameObject.activeSelf)
        {
            _view.Show(true);
        }
        _view.ShowMainWindow(windowType, obj);
    }


    public virtual void Dispose()
    {
        // 释放资源
    }

}
