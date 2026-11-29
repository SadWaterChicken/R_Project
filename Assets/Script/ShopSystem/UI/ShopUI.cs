using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    private enum ShopTab { BuyWares = 0, SellInventory = 1 }
    private enum CategoryFilter { All = 0, Weapons = 1, Gear = 2 }

    [Header("Refs")]
    public TMP_Text shopTitle;
    public TMP_Text goldText;
    public Transform contentParent;
    public GameObject shopItemSlotPrefab;
    public GameObject detailPanel;
    public Image detailIcon;
    public TMP_Text detailName;
    public TMP_Text detailDesc;
    public TMP_Text detailPrice;
    public Button buyButton;
    public Button sellButton;
    public Button closeButton;
    public Button closeDetailButton;
    public TMP_Text detailStats;

    [Header("Pro Tabs, Filters & Feedback")]
    public Button buyTabButton;
    public Button sellTabButton;
    public Button filterAllButton;
    public Button filterWeaponsButton;
    public Button filterArmorButton;
    public TMP_Text statusFeedbackText;
    public TMP_Text emptyHintText;
    public TMP_Text waresTitleText;

    private ShopManager manager;
    private PlayerStat playerStat;
    private List<ItemData> currentItems;
    private readonly List<GameObject> spawned = new List<GameObject>();
    private ItemData selectedItem;
    private ShopTab currentTab = ShopTab.BuyWares;
    private CategoryFilter currentFilter = CategoryFilter.All;
    private float feedbackClearTime = -1f;

    private static readonly Color ColTabActive = new Color(0.55f, 0.43f, 0.21f, 1f);
    private static readonly Color ColTabIdle = new Color(0.15f, 0.135f, 0.18f, 1f);

    private void Awake()
    {
        if (manager == null)
        {
            gameObject.SetActive(false);
            if (detailPanel != null) detailPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        PlayerStat.OnGoldChanged += UpdateGoldText;
    }

    private void OnDisable()
    {
        PlayerStat.OnGoldChanged -= UpdateGoldText;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            manager?.CloseShop();
        }

        if (feedbackClearTime > 0f && Time.unscaledTime >= feedbackClearTime)
        {
            feedbackClearTime = -1f;
            if (statusFeedbackText != null) statusFeedbackText.text = string.Empty;
        }
    }

    public void Init(ShopManager mgr, PlayerStat ps)
    {
        manager = mgr;
        playerStat = ps;

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() => manager.CloseShop());
        }

        if (closeDetailButton != null)
        {
            closeDetailButton.onClick.RemoveAllListeners();
            closeDetailButton.onClick.AddListener(HideDetail);
        }

        WireModeAndFilterButtons();
    }

    private void WireModeAndFilterButtons()
    {
        if (buyTabButton != null)
        {
            buyTabButton.onClick.RemoveAllListeners();
            buyTabButton.onClick.AddListener(() => SetTab(ShopTab.BuyWares));
        }

        if (sellTabButton != null)
        {
            sellTabButton.onClick.RemoveAllListeners();
            sellTabButton.onClick.AddListener(() => SetTab(ShopTab.SellInventory));
        }

        if (filterAllButton != null)
        {
            filterAllButton.onClick.RemoveAllListeners();
            filterAllButton.onClick.AddListener(() => SetFilter(CategoryFilter.All));
        }

        if (filterWeaponsButton != null)
        {
            filterWeaponsButton.onClick.RemoveAllListeners();
            filterWeaponsButton.onClick.AddListener(() => SetFilter(CategoryFilter.Weapons));
        }

        if (filterArmorButton != null)
        {
            filterArmorButton.onClick.RemoveAllListeners();
            filterArmorButton.onClick.AddListener(() => SetFilter(CategoryFilter.Gear));
        }
    }

    private void SetTab(ShopTab tab)
    {
        if (currentTab == tab) return;
        currentTab = tab;
        selectedItem = null;
        HideDetail();
        Refresh();
    }

    private void SetFilter(CategoryFilter filter)
    {
        if (currentFilter == filter) return;
        currentFilter = filter;
        Refresh();
    }

    public void PopulateShop(ShopDataJson shop)
    {
        if (shop == null) return;
        if (shopTitle != null) shopTitle.text = shop.shopName;
        currentItems = shop.items;
        currentTab = ShopTab.BuyWares;
        currentFilter = CategoryFilter.All;
        selectedItem = null;
        if (statusFeedbackText != null) statusFeedbackText.text = string.Empty;

        Refresh();

        int currentGold = playerStat != null ? playerStat.GetGold() : 0;
        UpdateGoldText(currentGold);
        HideDetail();
    }

    public void Refresh()
    {
        foreach (var g in spawned)
        {
            if (g == null) continue;
            g.transform.SetParent(null, false);
            g.SetActive(false);
            Destroy(g);
        }
        spawned.Clear();

        UpdateTabVisuals();

        bool isSellMode = currentTab == ShopTab.SellInventory;
        List<ItemData> source = isSellMode
            ? (Inventory.Instance != null ? Inventory.Instance.ownedItems : null)
            : currentItems;

        if (waresTitleText != null)
            waresTitleText.text = isSellMode ? "YOUR INVENTORY" : "MERCHANT CATALOG";

        if (emptyHintText != null)
        {
            emptyHintText.text = isSellMode
                ? "SELECT AN ITEM FROM YOUR BAG\nTO SELL IT FOR GOLD"
                : "SELECT AN ITEM\nTO INSPECT ITS\nATTRIBUTES & VALUE";
        }

        if (source == null || shopItemSlotPrefab == null || contentParent == null) return;

        foreach (var item in source)
        {
            if (!MatchesFilter(item)) continue;

            GameObject slot = Instantiate(shopItemSlotPrefab, contentParent);
            spawned.Add(slot);
            var slotUI = slot.GetComponent<ShopItemSlotUI>();
            if (slotUI != null)
            {
                int ownedCount = CountOwned(item.itemID);
                slotUI.Init(item, ShowDetail, isSellMode, ownedCount);
                slotUI.SetSelected(selectedItem != null && ReferenceEquals(item, selectedItem));
            }
        }
    }

    private bool MatchesFilter(ItemData item)
    {
        if (item == null) return false;
        switch (currentFilter)
        {
            case CategoryFilter.Weapons:
                return item.equipmentType == EquipmentType.Weapon;
            case CategoryFilter.Gear:
                return item.equipmentType != EquipmentType.Weapon;
            default:
                return true;
        }
    }

    private static int CountOwned(string itemID)
    {
        if (Inventory.Instance == null || string.IsNullOrEmpty(itemID)) return 0;
        int total = 0;
        foreach (var owned in Inventory.Instance.ownedItems)
        {
            if (owned.itemID == itemID) total += Mathf.Max(1, owned.stack);
        }
        return total;
    }

    private void UpdateTabVisuals()
    {
        SetButtonTint(buyTabButton, currentTab == ShopTab.BuyWares ? ColTabActive : ColTabIdle);
        SetButtonTint(sellTabButton, currentTab == ShopTab.SellInventory ? ColTabActive : ColTabIdle);
        SetButtonTint(filterAllButton, currentFilter == CategoryFilter.All ? ColTabActive : ColTabIdle);
        SetButtonTint(filterWeaponsButton, currentFilter == CategoryFilter.Weapons ? ColTabActive : ColTabIdle);
        SetButtonTint(filterArmorButton, currentFilter == CategoryFilter.Gear ? ColTabActive : ColTabIdle);
    }

    private static void SetButtonTint(Button btn, Color color)
    {
        if (btn != null && btn.targetGraphic != null)
            btn.targetGraphic.color = color;
    }

    public void ShowDetail(ItemData item)
    {
        if (item == null) return;
        selectedItem = item;
        UpdateSlotHighlights();

        if (detailPanel != null) detailPanel.SetActive(true);
        if (detailIcon != null)
        {
            detailIcon.sprite = string.IsNullOrEmpty(item.iconPath) ? null : Resources.Load<Sprite>(item.iconPath);
            detailIcon.color = detailIcon.sprite == null ? new Color(1, 1, 1, 0) : Color.white;
            detailIcon.preserveAspect = true;
        }
        if (detailName != null) detailName.text = item.itemName;
        string descriptionText = ItemDescriptionFormatter.BuildDescription(item);
        if (detailDesc != null) detailDesc.text = descriptionText;

        bool isSellMode = currentTab == ShopTab.SellInventory;
        int sellValue = Mathf.RoundToInt(item.price * 0.5f);
        if (detailPrice != null)
        {
            detailPrice.text = isSellMode
                ? $"Sell Value: +{sellValue:N0} Gold"
                : $"{item.price:N0} Gold";
        }

        var statsText = ItemDescriptionFormatter.BuildStatsText(item);
        if (detailStats != null)
        {
            detailStats.text = statsText;
        }
        else if (!string.IsNullOrEmpty(statsText) && detailDesc != null)
        {
            detailDesc.text = descriptionText + "\n" + statsText;
        }

        int currentGold = playerStat != null ? playerStat.GetGold() : 0;

        if (buyButton != null)
        {
            buyButton.gameObject.SetActive(!isSellMode);
            if (!isSellMode)
            {
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => manager.BuyItem(item));
                bool canAfford = currentGold >= item.price;
                buyButton.interactable = canAfford;
                SetButtonLabel(buyButton, canAfford ? $"BUY — {item.price:N0} G" : "NEED GOLD");
            }
        }

        if (sellButton != null)
        {
            var sellRt = sellButton.GetComponent<RectTransform>();
            if (sellRt != null)
            {
                sellRt.anchorMin = new Vector2(isSellMode ? 0.20f : 0.52f, 0f);
                sellRt.anchorMax = new Vector2(isSellMode ? 0.80f : 0.94f, 0f);
            }

            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(() => manager.SellItem(item, isSellMode));

            if (isSellMode)
            {
                bool isStillOwned = Inventory.Instance != null && Inventory.Instance.ownedItems.Contains(item);
                bool canSell = isStillOwned && !item.equipped;
                sellButton.interactable = canSell;
                SetButtonLabel(sellButton, item.equipped ? "UNEQUIP FIRST" : $"SELL — +{sellValue:N0} G");
            }
            else
            {
                bool hasSpare = Inventory.Instance != null &&
                                Inventory.Instance.ownedItems.Exists(x => x.itemID == item.itemID && !x.equipped);
                bool hasEquippedOnly = !hasSpare && Inventory.Instance != null &&
                                       Inventory.Instance.ownedItems.Exists(x => x.itemID == item.itemID && x.equipped);
                sellButton.interactable = hasSpare;
                SetButtonLabel(sellButton, hasEquippedOnly ? "EQUIPPED" : $"SELL — +{sellValue:N0} G");
            }
        }
    }

    private void HideDetail()
    {
        selectedItem = null;
        UpdateSlotHighlights();
        if (detailPanel != null) detailPanel.SetActive(false);
    }

    private void UpdateSlotHighlights()
    {
        foreach (var go in spawned)
        {
            if (go == null) continue;
            var slotUI = go.GetComponent<ShopItemSlotUI>();
            if (slotUI != null)
                slotUI.SetSelected(selectedItem != null && ReferenceEquals(slotUI.BoundItem, selectedItem));
        }
    }

    private static void SetButtonLabel(Button btn, string text)
    {
        var label = btn != null ? btn.GetComponentInChildren<TMP_Text>() : null;
        if (label != null) label.text = text;
    }

    public void UpdateGoldText(int gold)
    {
        if (goldText != null) goldText.text = $"{gold:N0} Gold";
    }

    public void ShowFeedback(string message, bool positive)
    {
        if (statusFeedbackText == null) return;
        statusFeedbackText.text = message;
        statusFeedbackText.color = positive
            ? new Color(0.56f, 0.88f, 0.56f, 1f)
            : new Color(0.95f, 0.45f, 0.42f, 1f);
        feedbackClearTime = Time.unscaledTime + 2.8f;
    }

    public void RefreshSelectedItemState()
    {
        if (selectedItem == null || detailPanel == null || !detailPanel.activeSelf) return;

        if (currentTab == ShopTab.SellInventory)
        {
            if (Inventory.Instance == null || !Inventory.Instance.ownedItems.Contains(selectedItem))
            {
                HideDetail();
                return;
            }
        }

        ShowDetail(selectedItem);
    }
}
