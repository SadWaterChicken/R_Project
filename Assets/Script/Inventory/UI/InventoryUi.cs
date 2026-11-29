using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMP_Text = TMPro.TextMeshProUGUI;

public class InventoryUI : MonoBehaviour
{
    private enum BagFilter { All = 0, Weapons = 1, Gear = 2 }

    [Header("References")]
    public GameObject itemSlotPrefab;
    public Transform contentParent;
    public GameObject detailPanel;
    public GameObject playerStatusPanel;
    public Image detailIcon;
    public TMP_Text detailName;
    public TMP_Text detailDesc;
    public TMP_Text detailPrice;
    public TMP_Text detailQty;
    public TMP_Text detailStats;
    public TMP_Text headerGoldText;

    [Header("Mastery UI")]
    public Slider detailMasteryBar;
    public TMP_Text detailMasteryText;

    [Header("Buttons & Filters")]
    public Button useButton;
    public Button closeDetailButton;
    public Button closeInventoryButton;
    public Button filterAllButton;
    public Button filterWeaponsButton;
    public Button filterGearButton;
    public Button sortButton;
    public float toggleDebounce = 0.15f;

    private readonly List<GameObject> spawned = new List<GameObject>();
    private bool visible = false;
    public bool IsVisible => visible;

    private ItemData _lastSelectedItem;
    public ItemData SelectedItem => _lastSelectedItem;
    private BagFilter currentFilter = BagFilter.All;
    private bool _openedViaToggle = false;
    private float _nextToggleAllowedTime;
    private static int s_lastToggleFrame = -1;

    private static readonly Color ColTabActive = new Color(0.55f, 0.43f, 0.21f, 1f);
    private static readonly Color ColTabIdle = new Color(0.15f, 0.135f, 0.18f, 1f);

    private void Awake()
    {
        if (closeInventoryButton != null)
        {
            closeInventoryButton.onClick.RemoveAllListeners();
            closeInventoryButton.onClick.AddListener(CloseInventory);
        }
        WireFilterButtons();
        if (!_openedViaToggle)
        {
            gameObject.SetActive(false);
            visible = false;
        }
        if (detailPanel != null) detailPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged += Refresh;
            Inventory.Instance.OnItemEquipChanged += HandleEquipChanged;
            Inventory.Instance.OnClassMasteryChanged += HandleClassMasteryChanged;
        }
        PlayerStat.OnGoldChanged += UpdateHeaderGold;
        CursorManager.OnCloseAllUI += CloseInventory;

        if (PlayerStat.Instance != null)
            UpdateHeaderGold(PlayerStat.Instance.GetGold());
    }

    private void OnDisable()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= Refresh;
            Inventory.Instance.OnItemEquipChanged -= HandleEquipChanged;
            Inventory.Instance.OnClassMasteryChanged -= HandleClassMasteryChanged;
        }
        PlayerStat.OnGoldChanged -= UpdateHeaderGold;
        CursorManager.OnCloseAllUI -= CloseInventory;
    }

    private void Update()
    {
        if (visible && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInventory();
        }
    }

    private void WireFilterButtons()
    {
        if (filterAllButton != null)
        {
            filterAllButton.onClick.RemoveAllListeners();
            filterAllButton.onClick.AddListener(() => SetFilter(BagFilter.All));
        }
        if (filterWeaponsButton != null)
        {
            filterWeaponsButton.onClick.RemoveAllListeners();
            filterWeaponsButton.onClick.AddListener(() => SetFilter(BagFilter.Weapons));
        }
        if (filterGearButton != null)
        {
            filterGearButton.onClick.RemoveAllListeners();
            filterGearButton.onClick.AddListener(() => SetFilter(BagFilter.Gear));
        }
        if (sortButton != null)
        {
            sortButton.onClick.RemoveAllListeners();
            sortButton.onClick.AddListener(SortInventory);
        }
    }

    private void SetFilter(BagFilter filter)
    {
        if (currentFilter == filter) return;
        currentFilter = filter;
        Refresh();
    }

    private void SortInventory()
    {
        if (Inventory.Instance == null || Inventory.Instance.ownedItems == null) return;
        Inventory.Instance.ownedItems.Sort((a, b) =>
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;
            int eq = b.equipped.CompareTo(a.equipped);
            if (eq != 0) return eq;
            int tier = b.itemTier.CompareTo(a.itemTier);
            if (tier != 0) return tier;
            return string.Compare(a.itemName, b.itemName, System.StringComparison.OrdinalIgnoreCase);
        });
        Refresh();
    }

    private void HandleEquipChanged(ItemData item, bool isEquipped)
    {
        Refresh();
    }

    private void UpdateHeaderGold(int gold)
    {
        if (headerGoldText != null)
            headerGoldText.text = $"{gold:N0} Gold";
    }

    private void CloseInventory()
    {
        if (visible || gameObject.activeSelf)
        {
            visible = false;
            gameObject.SetActive(false);
            if (CursorManager.Instance != null) CursorManager.Instance.SetUIOpen(false);
        }
    }

    public void ForceClose()
    {
        CloseInventory();
    }

    public void Toggle()
    {
        if (s_lastToggleFrame == Time.frameCount) return;
        if (Time.unscaledTime < _nextToggleAllowedTime) return;

        s_lastToggleFrame = Time.frameCount;
        _nextToggleAllowedTime = Time.unscaledTime + toggleDebounce;

        bool opening = !visible;
        if (opening)
        {
            var shopMgr = FindAnyObjectByType<ShopManager>();
            if (shopMgr != null && shopMgr.IsShopOpen)
                shopMgr.CloseShop();

            var forgeUi = FindAnyObjectByType<ForgeUI>();
            if (forgeUi != null && forgeUi.IsOpen)
                forgeUi.ForceClose();

            var sackUi = FindAnyObjectByType<DungeonSackUI>();
            if (sackUi != null && sackUi.IsOpen)
                sackUi.ForceClose();
        }

        visible = opening;
        if (visible) _openedViaToggle = true;
        gameObject.SetActive(visible);
        if (visible) Refresh();

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetUIOpen(visible);
        }
    }

    public void Refresh()
    {
        foreach (var go in spawned)
        {
            if (go == null) continue;
            go.transform.SetParent(null, false);
            go.SetActive(false);
            Destroy(go);
        }
        spawned.Clear();

        UpdateFilterVisuals();

        if (PlayerStat.Instance != null)
            UpdateHeaderGold(PlayerStat.Instance.GetGold());

        if (Inventory.Instance == null || itemSlotPrefab == null || contentParent == null) return;

        var items = Inventory.Instance.ownedItems;
        foreach (var item in items)
        {
            if (!MatchesFilter(item)) continue;

            GameObject slotGO = Instantiate(itemSlotPrefab, contentParent);
            spawned.Add(slotGO);

            var shopSlot = slotGO.GetComponent<ShopItemSlotUI>();
            if (shopSlot != null)
            {
                shopSlot.Init(item, ShowDetail);
                shopSlot.SetSelected(_lastSelectedItem != null && ReferenceEquals(item, _lastSelectedItem));
                continue;
            }

            var invSlot = slotGO.GetComponent<ItemSlotUI>();
            if (invSlot != null)
            {
                invSlot.SetItem(item, item.stack);
                invSlot.SetSelected(_lastSelectedItem != null && ReferenceEquals(item, _lastSelectedItem));
                var btn = invSlot.button != null ? invSlot.button : slotGO.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => ShowDetail(item));
                }
                continue;
            }

            Debug.LogWarning("[InventoryUI] itemSlotPrefab has neither ShopItemSlotUI nor ItemSlotUI.", slotGO);
        }

        bool keepDetailOpen = false;
        if (detailPanel != null && detailPanel.activeSelf && _lastSelectedItem != null && items.Contains(_lastSelectedItem))
        {
            ShowDetail(_lastSelectedItem);
            keepDetailOpen = true;
        }

        if (!keepDetailOpen)
        {
            _lastSelectedItem = null;
            if (detailPanel != null) detailPanel.SetActive(false);
            if (playerStatusPanel != null) playerStatusPanel.SetActive(true);
        }
    }

    private bool MatchesFilter(ItemData item)
    {
        if (item == null) return false;
        switch (currentFilter)
        {
            case BagFilter.Weapons:
                return item.equipmentType == EquipmentType.Weapon;
            case BagFilter.Gear:
                return item.equipmentType != EquipmentType.Weapon;
            default:
                return true;
        }
    }

    private void UpdateFilterVisuals()
    {
        SetButtonTint(filterAllButton, currentFilter == BagFilter.All ? ColTabActive : ColTabIdle);
        SetButtonTint(filterWeaponsButton, currentFilter == BagFilter.Weapons ? ColTabActive : ColTabIdle);
        SetButtonTint(filterGearButton, currentFilter == BagFilter.Gear ? ColTabActive : ColTabIdle);
    }

    private static void SetButtonTint(Button btn, Color color)
    {
        if (btn != null && btn.targetGraphic != null)
            btn.targetGraphic.color = color;
    }

    public void ShowDetail(ItemData item)
    {
        if (item == null) return;
        _lastSelectedItem = item;
        UpdateSlotHighlights();

        if (detailPanel != null) detailPanel.SetActive(true);
        if (playerStatusPanel != null) playerStatusPanel.SetActive(false);

        if (detailIcon != null)
        {
            detailIcon.sprite = string.IsNullOrEmpty(item.iconPath) ? null : Resources.Load<Sprite>(item.iconPath);
            detailIcon.color = detailIcon.sprite == null ? new Color(1, 1, 1, 0) : Color.white;
            detailIcon.preserveAspect = true;
        }
        if (detailName != null) detailName.text = item.itemName;
        string descriptionText = ItemDescriptionFormatter.BuildDescription(item);
        if (detailDesc != null) detailDesc.text = descriptionText;
        if (detailPrice != null) detailPrice.text = $"{item.price:N0} Gold";
        if (detailQty != null) detailQty.text = $"x{item.stack}";

        UpdateDetailMastery(item);

        var statsText = ItemDescriptionFormatter.BuildStatsText(item);
        if (detailStats != null) detailStats.text = statsText;
        else if (detailDesc != null && !string.IsNullOrEmpty(statsText))
            detailDesc.text = descriptionText + "\n" + statsText;

        if (useButton != null)
        {
            useButton.onClick.RemoveAllListeners();
            useButton.onClick.AddListener(() => OnUseButtonClick(item));
            UpdateButtonText(item);
        }

        if (closeDetailButton != null)
        {
            closeDetailButton.onClick.RemoveAllListeners();
            closeDetailButton.onClick.AddListener(() =>
            {
                _lastSelectedItem = null;
                UpdateSlotHighlights();
                if (detailPanel != null) detailPanel.SetActive(false);
                if (playerStatusPanel != null) playerStatusPanel.SetActive(true);
            });
        }
    }

    private void HandleClassMasteryChanged(string className, float _)
    {
        if (detailPanel != null && detailPanel.activeSelf && _lastSelectedItem != null &&
            string.Equals(_lastSelectedItem.weaponClassName, className, System.StringComparison.OrdinalIgnoreCase))
        {
            UpdateDetailMastery(_lastSelectedItem);
        }
    }

    private void UpdateDetailMastery(ItemData item)
    {
        bool isWeapon = item != null && !string.IsNullOrEmpty(item.weaponClassName);
        if (detailMasteryBar != null) detailMasteryBar.gameObject.SetActive(isWeapon);
        if (detailMasteryText != null) detailMasteryText.gameObject.SetActive(isWeapon);
        if (!isWeapon) return;

        float currentMastery = Inventory.Instance != null ? Inventory.Instance.GetClassMastery(item.weaponClassName) : 0f;
        float targetMastery = ForgeManager.Instance != null
            ? ForgeManager.Instance.GetMasteryMilestone(item.weaponClassName, currentMastery)
            : 100f;

        if (detailMasteryBar != null)
        {
            detailMasteryBar.minValue = 0f;
            detailMasteryBar.maxValue = Mathf.Max(1f, targetMastery);
            detailMasteryBar.value = Mathf.Clamp(currentMastery, 0f, detailMasteryBar.maxValue);
        }

        if (detailMasteryText != null)
        {
            detailMasteryText.text = $"Mastery: {currentMastery:F1} / {targetMastery:F0}";
        }
    }

    private void UpdateSlotHighlights()
    {
        foreach (var go in spawned)
        {
            if (go == null) continue;
            var invSlot = go.GetComponent<ItemSlotUI>();
            if (invSlot != null)
            {
                invSlot.SetSelected(_lastSelectedItem != null && ReferenceEquals(invSlot.CurrentItem, _lastSelectedItem));
                continue;
            }
            var shopSlot = go.GetComponent<ShopItemSlotUI>();
            if (shopSlot != null)
                shopSlot.SetSelected(_lastSelectedItem != null && ReferenceEquals(shopSlot.BoundItem, _lastSelectedItem));
        }
    }

    private void OnUseButtonClick(ItemData item)
    {
        if (item == null || Inventory.Instance == null) return;
        Inventory.Instance.ToggleEquip(item);
        UpdateButtonText(item);
    }

    private void UpdateButtonText(ItemData item)
    {
        if (useButton == null || item == null) return;
        var label = useButton.GetComponentInChildren<TMP_Text>();
        if (label != null)
            label.text = item.equipped ? "UNEQUIP" : (item.equippable ? "EQUIP" : "USE");
    }
}
