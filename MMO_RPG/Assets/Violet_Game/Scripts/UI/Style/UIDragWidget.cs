using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class UIDragWidget : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Image _imgDrag;
    public Transform _defaltParent;
    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private Vector2 _anchorMin, _anchorMax, _sizeDelta;
    private Vector3 _localPosition;
    private KnapsackSlotWidget _slot;

    public DragType _dragType;

    private void Start()
    {
        _rectTransform = transform as RectTransform;
        _imgDrag = GetComponent<Image>();
        _defaltParent = transform.parent;
        _canvas = GetComponentInParent<Canvas>().rootCanvas;
        _canvasGroup = GetComponent<CanvasGroup>();
        _slot = GetComponentInParent<KnapsackSlotWidget>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = false;
        _anchorMin = _rectTransform.anchorMin;
        _anchorMax = _rectTransform.anchorMax;
        _sizeDelta = _rectTransform.sizeDelta;
        _localPosition = transform.localPosition;
        Vector2 size = _rectTransform.rect.size;
        Vector3 position = transform.position;
        transform.SetParent(_canvas.transform, true);
        _rectTransform.anchorMin = _rectTransform.anchorMax = Vector2.one * 0.5f;
        _rectTransform.sizeDelta = size;
        transform.position = position;
        transform.SetAsLastSibling();
        _slot?.SetDragging(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransform canvasRect = (RectTransform)_canvas.transform;
        Camera camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, camera, out Vector2 current) &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position - eventData.delta, camera, out Vector2 previous))
            _rectTransform.anchoredPosition += current - previous;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
        if (transform.parent == _canvas.transform)
        {
            transform.SetParent(_defaltParent, false);
            _rectTransform.anchorMin = _anchorMin;
            _rectTransform.anchorMax = _anchorMax;
            _rectTransform.sizeDelta = _sizeDelta;
            transform.localPosition = _localPosition;
            transform.SetAsFirstSibling();
        }
        _slot?.SetDragging(false);
    }
}
