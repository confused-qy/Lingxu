using UnityEngine;
using UnityEngine.UI;
public class MiniMapWindow : WindowBase
{
    [SerializeField, Header("小地图背景图片")] private Image _imgMiniMap;
    [SerializeField, Header("小地图图标")] private Image _imgArrow;

    [SerializeField] private RoleCtrlBase _mainRole;

    private MiniMapHelper _mapHelper;

    private float _mapSize = 1024;

    private void Start()
    {
        _mapHelper = MiniMapHelper.Instance;
        _mainRole = Global.Instance.MRCtrl; // 获取主角控制器
    }

    private void Update()
    {
        if (_mapHelper != null && _mainRole != null && _imgArrow != null && _imgMiniMap != null)
        {
            _mapHelper.transform.position = _mainRole.transform.position;

            // 更新小地图位置和箭头方向
            Vector3 pos = _mapHelper.transform.localPosition;
            _imgMiniMap.rectTransform.anchoredPosition = new Vector2(-pos.x * _mapSize, -pos.z * _mapSize);
            _imgArrow.transform.eulerAngles = new Vector3(0, 0, 360 - _mainRole.transform.eulerAngles.y + 90);
        }
        else
        {
            _mainRole = Global.Instance.MRCtrl; // 尝试重新获取主角控制器
        }
    }

    public void OnPlusBtnClicked()
    {
        _mapSize = Mathf.Clamp(_mapSize * 1.1f, 512, 2048);
        _imgMiniMap.rectTransform.sizeDelta = new Vector2(_mapSize, _mapSize);
    }

    public void OnMinusBtnClicked()
    {
        _mapSize = Mathf.Clamp(_mapSize / 1.1f, 512, 2048);
        _imgMiniMap.rectTransform.sizeDelta = new Vector2(_mapSize, _mapSize);
    }

}