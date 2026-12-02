using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using YooAsset;

public class KnapsackSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField, Header("图标")] private Image _imgIcon;
    [SerializeField, Header("数量")] private TMP_Text _texCount;
    [SerializeField, Header("鼠标进入")] private Image _imgEnter;
    [SerializeField, Header("特效")] private Image _imgFX;
    private bool _isDragging;

    private int _count;
    private string _spriteName;

    public void OnDrop(PointerEventData eventData)
    {
        UIDragWidget dragWidget = eventData.pointerDrag?.GetComponent<UIDragWidget>();
        if (dragWidget != null)
        {
            if (dragWidget._dragType == DragType.KnapsackSlot)
            {
                int tempCount = _count;
                string tempSpriteName = _spriteName;
                KnapsackSlotWidget dragSlot = dragWidget._defaltParent.GetComponent<KnapsackSlotWidget>();
                dragWidget.OnEndDrag(eventData);
                RefreshUI(dragSlot._count, dragSlot._spriteName);
                dragSlot.RefreshUI(tempCount, tempSpriteName);
            }
        }
    }
    public void SetDragging(bool isDragging)
    {
        _isDragging = isDragging;
        _texCount.enabled = !isDragging;
        _imgEnter.gameObject.SetActive(false);
    }

    private void Awake()
    {
        if (!_imgIcon.TryGetComponent<UIDragWidget>(out _))
        {
            _imgIcon.gameObject.AddComponent<UIDragWidget>();
        }
        _texCount.raycastTarget = false;
    }

    public void RefreshUI(int count, string spriteName)
    {
        _count = count;
        _spriteName = spriteName;
        if (count > 0)
        {
            _imgIcon.gameObject.SetActive(true);
            _texCount.gameObject.SetActive(true);

            _texCount.SetText($"{count}");

            ResourceMgr.Instance.LoadSpriteAsync($"Icon/Item/{spriteName}", (Sprite sprite) =>
            {
                _imgIcon.sprite = sprite;
            });
        }
        else
        {
            _imgIcon.gameObject.SetActive(false);
            _texCount.gameObject.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _imgEnter.gameObject.SetActive(!_isDragging);
        if (_count > 0)
        {
            TipsMgr.Instance.ShowItemTips(eventData.position);
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        _imgEnter.gameObject.SetActive(false);
        if (_count > 0)
        {
            TipsMgr.Instance.CloseItemTips();
        }
    }
}
