using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public ShopUI shopUI;
    public PlayerStat playerStat;

    private ShopDataJson currentShop;

    public bool IsShopOpen => shopUI != null && shopUI.gameObject.activeSelf;
    public ShopDataJson CurrentShop => currentShop;

    private void Awake()
    {
        if (shopUI == null) Debug.LogWarning("[ShopManager] shopUI not assigned.");
        if (playerStat == null) playerStat = PlayerStat.Instance;
        if (playerStat == null) Debug.LogWarning("[ShopManager] playerStat not assigned and PlayerStat.Instance is null.");
    }

    private void OnEnable()
    {
        CursorManager.OnCloseAllUI += CloseShop;
    }

    private void OnDisable()
    {
        CursorManager.OnCloseAllUI -= CloseShop;
        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged -= HandleInventoryChanged;
    }

    public void OpenShopFromJsonTextAsset(TextAsset textAsset)
    {
        if (textAsset == null) { Debug.LogWarning("Shop JSON is null"); return; }
        currentShop = JsonUtility.FromJson<ShopDataJson>(textAsset.text);
        OpenShop(currentShop);
    }

    public void OpenShop(ShopDataJson shop)
    {
        currentShop = shop;
        if (shopUI == null) { Debug.LogWarning("ShopUI not assigned."); return; }

        if (playerStat == null)
            playerStat = PlayerStat.Instance;

        if (playerStat == null)
        {
            Debug.LogError("[ShopManager] PlayerStat not found!");
            return;
        }

        // Prevent Shop, Inventory, and Forge modals overlapping or desyncing CursorManager
        if (Inventory.Instance != null && Inventory.Instance.inventoryUIReference != null)
        {
            Inventory.Instance.inventoryUIReference.ForceClose();
        }

        var forgeUi = FindAnyObjectByType<ForgeUI>();
        if (forgeUi != null && forgeUi.IsOpen)
        {
            forgeUi.ForceClose();
        }

        var sackUi = FindAnyObjectByType<DungeonSackUI>();
        if (sackUi != null && sackUi.IsOpen)
        {
            sackUi.ForceClose();
        }

        bool wasAlreadyOpen = shopUI.gameObject.activeSelf;

        shopUI.Init(this, playerStat);
        shopUI.PopulateShop(shop);
        shopUI.gameObject.SetActive(true);

        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= HandleInventoryChanged;
            Inventory.Instance.OnInventoryChanged += HandleInventoryChanged;
        }

        if (!wasAlreadyOpen && CursorManager.Instance != null)
        {
            CursorManager.Instance.SetUIOpen(true);
        }
    }

    public void CloseShop()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged -= HandleInventoryChanged;

        if (shopUI != null && shopUI.gameObject.activeSelf)
        {
            shopUI.gameObject.SetActive(false);
            if (CursorManager.Instance != null)
            {
                CursorManager.Instance.SetUIOpen(false);
            }
        }
    }

    private void HandleInventoryChanged()
    {
        if (IsShopOpen)
        {
            shopUI.Refresh();
            shopUI.RefreshSelectedItemState();
        }
    }

    public void BuyItem(ItemData item)
    {
        if (item == null) return;
        if (playerStat == null) { Debug.LogError("PlayerStat is null in ShopManager"); return; }

        if (!playerStat.SpendGold(item.price))
        {
            shopUI?.ShowFeedback("Not enough Gold!", false);
            return;
        }

        Inventory.Instance?.AddItem(item.Clone(1));

        if (shopUI != null)
        {
            shopUI.UpdateGoldText(playerStat.GetGold());
            shopUI.Refresh();
            shopUI.RefreshSelectedItemState();
            shopUI.ShowFeedback($"Purchased {item.itemName} (-{item.price:N0} G)", true);
        }
    }

    public void SellItem(ItemData item, bool exactInstanceOnly = false)
    {
        if (item == null) return;
        if (playerStat == null) { Debug.LogError("PlayerStat is null in ShopManager"); return; }
        if (Inventory.Instance == null) { Debug.LogError("Inventory is null"); return; }

        ItemData inventoryItem = null;
        if (exactInstanceOnly || Inventory.Instance.ownedItems.Contains(item))
        {
            if (Inventory.Instance.ownedItems.Contains(item))
                inventoryItem = item;
        }
        else
        {
            // Never sell an equipped item when selling by catalog template; prefer unequipped spares first
            inventoryItem = Inventory.Instance.ownedItems.Find(x => x.itemID == item.itemID && !x.equipped);
        }

        if (inventoryItem == null)
        {
            bool hasEquippedOnly = Inventory.Instance.ownedItems.Exists(x => x.itemID == item.itemID && x.equipped);
            shopUI?.ShowFeedback(hasEquippedOnly ? "Unequip item before selling!" : "No spare item to sell!", false);
            return;
        }

        if (inventoryItem.equipped)
        {
            shopUI?.ShowFeedback("Unequip item before selling!", false);
            return;
        }

        int sellPrice = Mathf.RoundToInt(inventoryItem.price * 0.5f);
        if (!Inventory.Instance.RemoveItem(inventoryItem, 1))
        {
            shopUI?.ShowFeedback("Could not sell item.", false);
            return;
        }

        playerStat.AddRawGold(sellPrice);

        if (shopUI != null)
        {
            shopUI.UpdateGoldText(playerStat.GetGold());
            shopUI.Refresh();
            shopUI.RefreshSelectedItemState();
            shopUI.ShowFeedback($"Sold {inventoryItem.itemName} (+{sellPrice:N0} G)", true);
        }
    }
}
