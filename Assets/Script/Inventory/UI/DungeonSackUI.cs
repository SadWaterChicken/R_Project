using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMP_Text = TMPro.TextMeshProUGUI;

public class DungeonSackUI : MonoBehaviour
{
    [Header("References")]
    public GameObject itemSlotPrefab;
    public Transform contentParent;
    public GameObject emptyStateObj;
    public TMP_Text itemCountText;
    public Button closeButton;

    [Header("Inspector Panel")]
    public GameObject detailPanel;
    public Image detailIcon;
    public TMP_Text detailName;
    public TMP_Text detailDesc;
    public TMP_Text detailPrice;
    public TMP_Text detailQty;
    public TMP_Text detailStats;
    public Slider detailMasteryBar;
    public TMP_Text detailMasteryText;

    [Tooltip("Disabled in Dungeon — items must be extracted to main Inventory before use/equip")]
    public Button useButton;
    public Button closeDetailButton;
    public float toggleDebounce = 0.15f;

    private readonly List<GameObject> spawned = new List<GameObject>();
    private bool visible = false;
    private bool _openedViaToggle = false;
    private ItemData _lastSelectedItem;
    private float _nextToggleAllowedTime;
    private static int s_lastToggleFrame = -1;

    public bool IsOpen => visible && gameObject.activeSelf;

    private void Awake()
    {
        if (!_openedViaToggle)
        {
            gameObject.SetActive(false);
            visible = false;
        }
        if (detailPanel != null) detailPanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseSack);
        }
    }

    private void OnEnable()
    {
        if (DungeonSack.Instance != null)
            DungeonSack.Instance.OnSackChanged += Refresh;

        CursorManager.OnCloseAllUI += CloseSack;
    }

    private void OnDisable()
    {
        if (DungeonSack.Instance != null)
            DungeonSack.Instance.OnSackChanged -= Refresh;

        CursorManager.OnCloseAllUI -= CloseSack;
    }

    private void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseSack();
        }
    }

    public void CloseSack()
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
        CloseSack();
    }

    public void Toggle()
    {
        if (s_lastToggleFrame == Time.frameCount) return;
        if (Time.unscaledTime < _nextToggleAllowedTime) return;

        s_lastToggleFrame = Time.frameCount;
        _nextToggleAllowedTime = Time.unscaledTime + toggleDebounce;

        bool opening = !IsOpen;
        if (opening)
        {
            if (Inventory.Instance != null && Inventory.Instance.inventoryUIReference != null)
                Inventory.Instance.inventoryUIReference.ForceClose();

            var shopMgr = FindAnyObjectByType<ShopManager>();
            if (shopMgr != null && shopMgr.IsShopOpen)
                shopMgr.CloseShop();

            var forgeUi = FindAnyObjectByType<ForgeUI>();
            if (forgeUi != null && forgeUi.IsOpen)
                forgeUi.ForceClose();

            _openedViaToggle = true;
        }

        visible = opening;
        gameObject.SetActive(visible);
        if (visible) Refresh();

        if (CursorManager.Instance != null)
            CursorManager.Instance.SetUIOpen(visible);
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

        if (DungeonSack.Instance == null || itemSlotPrefab == null || contentParent == null)
        {
            UpdateCountHeader(0, 0);
            if (emptyStateObj != null) emptyStateObj.SetActive(true);
            if (detailPanel != null) detailPanel.SetActive(false);
            return;
        }

        var items = DungeonSack.Instance.sackedItems;
        int totalUnits = 0;

        foreach (var item in items)
        {
            if (item == null) continue;
            totalUnits += Mathf.Max(1, item.stack);

            GameObject slotGO = Instantiate(itemSlotPrefab, contentParent);
            slotGO.SetActive(true);
            spawned.Add(slotGO);

            var shopSlot = slotGO.GetComponent<ShopItemSlotUI>();
            if (shopSlot != null)
            {
                shopSlot.Init(item, ShowDetail);
                continue;
            }

            var invSlot = slotGO.GetComponent<ItemSlotUI>();
            if (invSlot != null)
            {
                invSlot.SetItem(item, item.stack);
                var btn = invSlot.button != null ? invSlot.button : slotGO.GetComponent<Button>();
                if (btn != null)
                {
                    ItemData capturedItem = item;
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => ShowDetail(capturedItem));
                }
            }
        }

        UpdateCountHeader(items.Count, totalUnits);
        if (emptyStateObj != null) emptyStateObj.SetActive(items.Count == 0);

        if (items.Count > 0)
        {
            ItemData itemToSelect = (_lastSelectedItem != null && items.Contains(_lastSelectedItem))
                ? _lastSelectedItem
                : items[0];
            ShowDetail(itemToSelect);
        }
        else
        {
            _lastSelectedItem = null;
            if (detailPanel != null) detailPanel.SetActive(false);
        }
    }

    private void UpdateCountHeader(int slotCount, int totalUnits)
    {
        if (itemCountText != null)
            itemCountText.text = totalUnits == slotCount ? $"{slotCount} Loot Items" : $"{slotCount} Slots ({totalUnits} Total)";
    }

    public void ShowDetail(ItemData item)
    {
        if (item == null) return;
        _lastSelectedItem = item;
        UpdateSlotHighlights();

        if (detailPanel != null) detailPanel.SetActive(true);

        if (detailIcon != null)
        {
            Sprite sprite = null;
            if (!string.IsNullOrEmpty(item.iconPath))
            {
                sprite = Resources.Load<Sprite>(item.iconPath);
                if (sprite == null)
                {
                    var tex = Resources.Load<Texture2D>(item.iconPath);
                    if (tex != null) sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                }
            }
            detailIcon.sprite = sprite;
            detailIcon.color = sprite != null ? Color.white : new Color(1, 1, 1, 0);
            detailIcon.preserveAspect = true;
        }

        if (detailName != null) detailName.text = item.itemName;
        string descriptionText = ItemDescriptionFormatter.BuildDescription(item);
        if (string.IsNullOrEmpty(descriptionText))
        {
            descriptionText = !string.IsNullOrEmpty(item.weaponClassName)
                ? $"Class: {item.weaponClassName}  •  Tier {item.itemTier}"
                : $"Tier {item.itemTier} Extraction Loot";
        }
        if (detailDesc != null) detailDesc.text = descriptionText;
        if (detailPrice != null) detailPrice.text = $"{item.price:N0} Gold";
        if (detailQty != null) detailQty.text = $"x{item.stack}";

        UpdateDetailMastery(item);

        var statsText = ItemDescriptionFormatter.BuildStatsText(item);
        if (string.IsNullOrEmpty(statsText))
            statsText = "<color=#ADA28C>No bonus stat modifiers on this item.</color>";
        if (detailStats != null) detailStats.text = statsText;
        else if (detailDesc != null && !string.IsNullOrEmpty(statsText))
            detailDesc.text = descriptionText + "\n" + statsText;

        if (useButton != null)
        {
            useButton.interactable = false;
            var label = useButton.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = "SACKED — EXTRACT TO EQUIP";
        }

        if (closeDetailButton != null)
        {
            closeDetailButton.onClick.RemoveAllListeners();
            closeDetailButton.onClick.AddListener(() =>
            {
                _lastSelectedItem = null;
                UpdateSlotHighlights();
                if (detailPanel != null) detailPanel.SetActive(false);
            });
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
            detailMasteryText.text = $"Mastery: {currentMastery:F1} / {targetMastery:F0}";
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
}
