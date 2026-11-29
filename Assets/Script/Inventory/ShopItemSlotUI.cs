using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemSlotUI : MonoBehaviour
{
    public Image icon;
    public TMP_Text priceText;
    public TMP_Text nameText;
    public GameObject equippedBadge;
    public GameObject ownedBadge;
    public TMP_Text ownedCountText;
    public GameObject selectedHighlight;
    public GameObject emptyIconFallback;
    public Button button;

    private ItemData boundItem;
    private Action<ItemData> onSelect;

    public ItemData BoundItem => boundItem;

    public void Init(ItemData item, Action<ItemData> onBuyCallback)
    {
        Init(item, onBuyCallback, false, 0);
    }

    public void Init(ItemData item, Action<ItemData> onSelectCallback, bool isSellMode, int ownedCount)
    {
        boundItem = item;
        onSelect = onSelectCallback;

        if (icon == null)
        {
            Image[] imgs = GetComponentsInChildren<Image>(true);
            foreach (var img in imgs)
            {
                if (img.gameObject != this.gameObject && img.gameObject.name.ToLower().Contains("icon"))
                {
                    icon = img;
                    break;
                }
            }
        }

        if (icon != null)
        {
            icon.sprite = (item == null || string.IsNullOrEmpty(item.iconPath)) ? null : Resources.Load<Sprite>(item.iconPath);
            icon.color = icon.sprite == null ? new Color(1, 1, 1, 0) : Color.white;
            icon.preserveAspect = true;
        }

        if (emptyIconFallback != null)
            emptyIconFallback.SetActive(item != null && (icon == null || icon.sprite == null));

        if (nameText != null)
            nameText.text = item != null ? item.itemName : "";

        if (priceText != null && item != null)
        {
            int displayPrice = isSellMode ? Mathf.RoundToInt(item.price * 0.5f) : item.price;
            priceText.text = isSellMode ? $"+{displayPrice:N0} G" : $"{displayPrice:N0} G";
        }

        if (equippedBadge != null)
            equippedBadge.SetActive(isSellMode && item != null && item.equipped);

        bool showOwned = isSellMode ? (item != null && item.stack > 1) : (ownedCount > 0);
        if (ownedBadge != null)
            ownedBadge.SetActive(showOwned);
        if (ownedCountText != null && showOwned)
            ownedCountText.text = isSellMode ? $"x{item.stack}" : $"x{ownedCount}";

        SetSelected(false);

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onSelect?.Invoke(boundItem));
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectedHighlight != null)
            selectedHighlight.SetActive(selected);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveAllListeners();
    }
}
