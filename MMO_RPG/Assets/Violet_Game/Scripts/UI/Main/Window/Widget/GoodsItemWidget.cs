using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GoodsItemWidget : MonoBehaviour
{
    [SerializeField, Header("商品图标")] private Image _imgIcon;
    [SerializeField, Header("商品名称")] private TMP_Text _texName;
    [SerializeField, Header("商品价格")] private TMP_Text _texPrice;

    public void RefreshUI(string goodsName, int price, string spriteName)
    {
        _texName.SetText(goodsName);
        _texPrice.SetText(price.ToString());
        ResourceMgr.Instance.LoadSpriteAsync($"Icon/Item/{spriteName}", sprite =>
        {
            _imgIcon.sprite = sprite;
        });
    }
    public void OnBuyBtnClicked()
    {
        TipsMgr.Instance.ShowBuyGoodsDialog();
    }
}
