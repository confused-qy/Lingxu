using UnityEngine;
using YooAsset;
using UniRx;
using System;

public class SceneMgr : Singleton<SceneMgr>
{
    public SceneType _sceneType;
    private LoadingView _loadingView;
    private IDisposable _dis;
    public void Init(LoadingView loadingView)
    {
        // 初始化场景管理器逻辑
        _loadingView = loadingView;
    }

    public void LoadScene(SceneType sceneType, Action callback)
    {
        _sceneType = sceneType;
        // 加载场景逻辑
        Debug.Log($"加载场景: {sceneType}");
        // 这里可以使用Unity的SceneManager来加载场景
        SceneOperationHandle handle = Global.Instance.YooPackage.LoadSceneAsync($"{ConstDefine.ScenePath}{sceneType}");

        if (handle != null && _loadingView != null)
        {
            _loadingView.transform.SetAsLastSibling(); // 确保加载界面在最上层
            _loadingView.Show();

            _dis = Observable.EveryUpdate().Subscribe(_ =>
            {
                _loadingView.RefreshUI(handle.Progress, $"正在加载场景: {(int)(handle.Progress * 100)} %");
                if (handle.Progress >= 1f)
                {
                    callback?.Invoke();
                    _loadingView.Show(false);
                    _dis?.Dispose();
                }
            });
        }

    }
}
