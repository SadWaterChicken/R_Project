using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// UI for the Forging / Blacksmith NPC (Dark Fantasy Radial Tree + Mastery Overview + Workbench + Recipe Book)
/// </summary>
public class ForgeUI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject forgePanel;
    public TMP_Text npcNameText;
    public TMP_Text headerGoldText;
    public Button closeButton;

    [Header("Weapon Detail / Workbench Panel")]
    public GameObject detailPanel;
    public GameObject panelContent;
    public Image weaponIcon;
    public TMP_Text weaponNameText;
    public TMP_Text weaponDescText;
    public TMP_Text weaponClassText;
    public Slider masteryProgressBar;
    public TMP_Text masteryPercentText;
    public TMP_Text forgeeLevelText;

    [Header("Base -> Result Preview")]
    public GameObject resultPreviewGroup;
    public Image baseWeaponIcon;
    public GameObject baseEmptyFallback;
    public TMP_Text baseWeaponNameText;
    public Image resultWeaponIcon;
    public GameObject resultEmptyFallback;
    public TMP_Text resultWeaponNameText;

    [Header("Recipe Book Popup")]
    public GameObject recipeBookPanel;
    public Button openRecipeBookButton;
    public Button closeRecipeBookButton;
    public Transform recipeBookContentParent;
    public GameObject recipeBookSlotPrefab;

    [Header("Stats Display")]
    public TMP_Text statsText;

    [Header("Forging Requirements")]
    public Transform materialsListParent;
    public GameObject materialSlotPrefab;
    private readonly List<GameObject> spawnedMaterialSlots = new List<GameObject>();

    public TMP_Text goldRequiredText;
    public TMP_Text weaponsNeededText;
    public TMP_Text statusFeedbackText;
    public Button forgeButton;

    [Header("Radial Tree Options")]
    public Transform radialTreeObj;
    public Transform classNodesContainer;
    public Transform weaponTreesContainer;
    public Button radialBackButton;
    public Button detailsBackButton;
    public Slider radialMasteryBar;
    public TMP_Text radialMasteryText;
    public TMP_Text treeClassTitleText;

    [Header("Mastery Overview Options")]
    public Transform masteryOverviewContainer;
    public GameObject masteryOverviewRowPrefab;

    private ItemData selectedWeapon;
    private ForgingRecipe currentRecipe;
    private string selectedClassName;
    private string currentResultItemID;
    private bool _openedViaInit = false;
    private float _feedbackClearTime = -1f;

    public bool IsOpen => (forgePanel != null ? forgePanel.activeSelf : gameObject.activeSelf);

    private static readonly Color ColReady = new Color(0.45f, 0.88f, 0.50f, 1f);
    private static readonly Color ColBlocked = new Color(0.95f, 0.42f, 0.40f, 1f);
    private static readonly Color ColGold = new Color(0.847f, 0.737f, 0.463f, 1f);

    private void Awake()
    {
        if (forgePanel == null) forgePanel = gameObject;
        if (!_openedViaInit)
        {
            forgePanel.SetActive(false);
        }
        if (detailPanel != null) detailPanel.SetActive(false);
        if (recipeBookPanel != null) recipeBookPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (ForgingSystem.Instance != null)
            ForgingSystem.Instance.OnMaterialInventoryChanged += RefreshMaterialRequirements;

        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged += HandleInventoryChanged;
            Inventory.Instance.OnClassMasteryChanged += HandleClassMasteryChanged;
        }

        PlayerStat.OnGoldChanged += UpdateHeaderGold;
        CursorManager.OnCloseAllUI += CloseForgeUI;
    }

    private void OnDisable()
    {
        if (ForgingSystem.Instance != null)
            ForgingSystem.Instance.OnMaterialInventoryChanged -= RefreshMaterialRequirements;

        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnInventoryChanged -= HandleInventoryChanged;
            Inventory.Instance.OnClassMasteryChanged -= HandleClassMasteryChanged;
        }

        PlayerStat.OnGoldChanged -= UpdateHeaderGold;
        CursorManager.OnCloseAllUI -= CloseForgeUI;
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (recipeBookPanel != null && recipeBookPanel.activeSelf)
                recipeBookPanel.SetActive(false);
            else if (detailPanel != null && detailPanel.activeSelf)
                OnDetailsBackClicked();
            else if (weaponTreesContainer != null && weaponTreesContainer.gameObject.activeSelf)
                OnRadialBackClicked();
            else
                CloseForgeUI();
        }

        if (_feedbackClearTime > 0f && Time.unscaledTime >= _feedbackClearTime)
        {
            _feedbackClearTime = -1f;
            if (detailPanel != null && detailPanel.activeSelf)
                UpdateForgeButtonState();
        }
    }

    public void Init(string npcName)
    {
        if (forgePanel == null) forgePanel = gameObject;

        // Close competing modals cleanly so CursorManager counts never desync
        if (Inventory.Instance != null && Inventory.Instance.inventoryUIReference != null)
            Inventory.Instance.inventoryUIReference.ForceClose();

        var shopMgr = FindAnyObjectByType<ShopManager>();
        if (shopMgr != null && shopMgr.IsShopOpen)
            shopMgr.CloseShop();

        var sackUi = FindAnyObjectByType<DungeonSackUI>();
        if (sackUi != null && sackUi.IsOpen)
            sackUi.ForceClose();

        bool wasAlreadyOpen = forgePanel.activeSelf;
        _openedViaInit = true;

        if (npcNameText != null)
            npcNameText.text = string.IsNullOrEmpty(npcName) ? "BLACKSMITH FORGE" : npcName.ToUpperInvariant();

        UpdateHeaderGold(PlayerStat.Instance != null ? PlayerStat.Instance.GetGold() : 0);

        if (weaponNameText != null) weaponNameText.text = string.Empty;
        if (resultWeaponNameText != null) resultWeaponNameText.text = string.Empty;
        if (baseWeaponNameText != null) baseWeaponNameText.text = string.Empty;
        if (weaponDescText != null) weaponDescText.text = string.Empty;
        if (statsText != null) statsText.text = string.Empty;
        if (statusFeedbackText != null) statusFeedbackText.text = string.Empty;
        if (resultPreviewGroup != null) resultPreviewGroup.SetActive(false);
        if (detailPanel != null) detailPanel.SetActive(false);
        if (recipeBookPanel != null) recipeBookPanel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseForgeUI);
        }

        if (forgeButton != null)
        {
            forgeButton.onClick.RemoveAllListeners();
            forgeButton.onClick.AddListener(OnForgeButtonClicked);
        }

        if (openRecipeBookButton != null)
        {
            openRecipeBookButton.onClick.RemoveAllListeners();
            openRecipeBookButton.onClick.AddListener(OpenRecipeBook);
        }

        if (closeRecipeBookButton != null)
        {
            closeRecipeBookButton.onClick.RemoveAllListeners();
            closeRecipeBookButton.onClick.AddListener(() => { if (recipeBookPanel != null) recipeBookPanel.SetActive(false); });
        }

        forgePanel.SetActive(true);
        if (!wasAlreadyOpen && CursorManager.Instance != null)
            CursorManager.Instance.SetUIOpen(true);

        InitRadialTree();
    }

    private void UpdateHeaderGold(int gold)
    {
        if (headerGoldText != null)
            headerGoldText.text = $"{gold:N0} Gold";

        if (IsOpen && detailPanel != null && detailPanel.activeSelf && currentRecipe != null)
            RefreshGoldCostText();
    }

    private void HandleInventoryChanged()
    {
        if (!IsOpen) return;

        if (masteryOverviewContainer != null && masteryOverviewContainer.gameObject.activeSelf)
            PopulateMasteryOverview();

        if (detailPanel != null && detailPanel.activeSelf && currentRecipe != null)
            RefreshMaterialRequirements();
    }

    private void HandleClassMasteryChanged(string className, float _)
    {
        if (!IsOpen) return;

        if (masteryOverviewContainer != null && masteryOverviewContainer.gameObject.activeSelf)
            PopulateMasteryOverview();

        if (!string.IsNullOrEmpty(selectedClassName) &&
            string.Equals(selectedClassName, className, System.StringComparison.OrdinalIgnoreCase))
        {
            if (weaponTreesContainer != null && weaponTreesContainer.gameObject.activeSelf)
                OnRadialClassClicked(selectedClassName);

            if (detailPanel != null && detailPanel.activeSelf)
            {
                UpdateMasteryDisplay(selectedWeapon, selectedClassName);
                UpdateForgeButtonState();
            }
        }
    }

    private void InitRadialTree()
    {
        if (forgePanel == null) return;
        if (radialTreeObj == null)
            radialTreeObj = forgePanel.transform.Find("Panel_Window/RadialForgeTree") ?? forgePanel.transform.Find("RadialForgeTree");
        if (radialTreeObj == null) return;

        if (classNodesContainer == null) classNodesContainer = radialTreeObj.Find("ClassNodes");
        if (weaponTreesContainer == null) weaponTreesContainer = radialTreeObj.Find("WeaponTrees");

        if (radialBackButton == null)
        {
            var backBtnObj = radialTreeObj.Find("TreeTopBar/BackButton") ?? radialTreeObj.Find("BackButton");
            if (backBtnObj != null) radialBackButton = backBtnObj.GetComponent<Button>();
        }

        if (radialBackButton != null)
        {
            radialBackButton.onClick.RemoveAllListeners();
            radialBackButton.onClick.AddListener(OnRadialBackClicked);
        }

        if (detailsBackButton != null)
        {
            detailsBackButton.onClick.RemoveAllListeners();
            detailsBackButton.onClick.AddListener(OnDetailsBackClicked);
        }

        var contentObj = GetPanelContentTransform();
        if (contentObj != null) contentObj.gameObject.SetActive(false);

        if (classNodesContainer != null)
        {
            var classNodes = classNodesContainer.GetComponentsInChildren<ForgeClassNode>(true);
            foreach (var node in classNodes)
            {
                if (node.nodeButton != null && !string.IsNullOrEmpty(node.className))
                {
                    node.nodeButton.onClick.RemoveAllListeners();
                    var assetName = node.className;
                    node.nodeButton.onClick.AddListener(() => OnRadialClassClicked(assetName));
                }
            }
        }

        if (weaponTreesContainer != null)
        {
            var weaponNodes = weaponTreesContainer.GetComponentsInChildren<ForgeWeaponNode>(true);
            foreach (var node in weaponNodes)
            {
                if (node.nodeButton != null && node.weaponData != null && !string.IsNullOrEmpty(node.weaponData.itemID))
                {
                    node.nodeButton.onClick.RemoveAllListeners();
                    var wID = node.weaponData.itemID;
                    node.nodeButton.onClick.AddListener(() => OnRadialWeaponClicked(wID));
                }
            }
        }

        OnRadialBackClicked();
    }

    private Transform GetPanelContentTransform()
    {
        if (panelContent != null) return panelContent.transform;
        if (forgePanel == null) return null;
        return forgePanel.transform.Find("Panel_Window/BodyArea/Panel_Content")
            ?? forgePanel.transform.Find("Panel_Window/Panel_Content")
            ?? forgePanel.transform.Find("Panel_Content");
    }

    private void OnRadialBackClicked()
    {
        selectedClassName = null;
        currentResultItemID = null;

        if (radialTreeObj != null) radialTreeObj.gameObject.SetActive(true);
        if (classNodesContainer != null) classNodesContainer.gameObject.SetActive(true);
        if (weaponTreesContainer != null) weaponTreesContainer.gameObject.SetActive(false);
        if (radialBackButton != null) radialBackButton.gameObject.SetActive(false);

        if (radialMasteryBar != null) radialMasteryBar.gameObject.SetActive(false);
        if (radialMasteryText != null) radialMasteryText.gameObject.SetActive(false);
        if (treeClassTitleText != null) treeClassTitleText.gameObject.SetActive(false);

        if (detailPanel != null) detailPanel.SetActive(false);

        var contentTf = GetPanelContentTransform();
        if (contentTf != null) contentTf.gameObject.SetActive(false);

        if (masteryOverviewContainer != null)
        {
            masteryOverviewContainer.gameObject.SetActive(true);
            PopulateMasteryOverview();
        }
    }

    private void PopulateMasteryOverview()
    {
        if (masteryOverviewContainer == null || masteryOverviewRowPrefab == null || ForgeManager.Instance == null) return;

        Transform rowParent = masteryOverviewRowPrefab.transform.parent != null
            ? masteryOverviewRowPrefab.transform.parent
            : masteryOverviewContainer;

        for (int i = rowParent.childCount - 1; i >= 0; i--)
        {
            var child = rowParent.GetChild(i);
            if (child.gameObject != masteryOverviewRowPrefab && child.name != "TitleText" && child.name != "OverviewHeader")
            {
                child.SetParent(null, false);
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        foreach (string className in weaponClasses)
        {
            GameObject row = Instantiate(masteryOverviewRowPrefab, rowParent);
            row.SetActive(true);
            row.name = "MasteryRow_" + className;

            float currentMastery = Inventory.Instance != null ? Inventory.Instance.GetClassMastery(className) : 0f;
            float targetMastery = ForgeManager.Instance.GetMasteryMilestone(className, currentMastery);

            TMP_Text nameText = row.transform.Find("ClassNameText")?.GetComponent<TMP_Text>();
            Slider slider = row.GetComponentInChildren<Slider>();
            TMP_Text valueText = row.transform.Find("ValueText")?.GetComponent<TMP_Text>();

            if (nameText != null) nameText.text = className;
            if (slider != null)
            {
                slider.minValue = 0f;
                slider.maxValue = Mathf.Max(1f, targetMastery);
                slider.value = Mathf.Clamp(currentMastery, 0f, slider.maxValue);
            }
            if (valueText != null) valueText.text = $"{currentMastery:F1} / {targetMastery:F0}";
        }
    }

    private void OnDetailsBackClicked()
    {
        if (detailPanel != null) detailPanel.SetActive(false);

        var contentTf = GetPanelContentTransform();
        if (contentTf != null) contentTf.gameObject.SetActive(false);

        if (radialTreeObj != null) radialTreeObj.gameObject.SetActive(true);

        if (!string.IsNullOrEmpty(selectedClassName))
            OnRadialClassClicked(selectedClassName);
        else
            OnRadialBackClicked();
    }

    private void OnRadialClassClicked(string className)
    {
        selectedClassName = className;

        if (radialTreeObj != null) radialTreeObj.gameObject.SetActive(true);
        if (classNodesContainer != null) classNodesContainer.gameObject.SetActive(false);
        if (weaponTreesContainer != null) weaponTreesContainer.gameObject.SetActive(true);
        if (radialBackButton != null) radialBackButton.gameObject.SetActive(true);

        if (treeClassTitleText != null)
        {
            treeClassTitleText.text = $"{className.ToUpperInvariant()} PROGRESSION";
            treeClassTitleText.gameObject.SetActive(true);
        }

        float playerMastery = Inventory.Instance != null ? Inventory.Instance.GetClassMastery(className) : 0f;
        float maxMastery = ForgeManager.Instance != null ? ForgeManager.Instance.GetMasteryMilestone(className, playerMastery) : 100f;

        if (radialMasteryBar != null)
        {
            radialMasteryBar.minValue = 0f;
            radialMasteryBar.maxValue = Mathf.Max(1f, maxMastery);
            radialMasteryBar.value = Mathf.Clamp(playerMastery, 0f, radialMasteryBar.maxValue);
            radialMasteryBar.gameObject.SetActive(true);
        }
        if (radialMasteryText != null)
        {
            radialMasteryText.text = $"Mastery: {playerMastery:F1} / {maxMastery:F0}";
            radialMasteryText.gameObject.SetActive(true);
        }

        if (weaponTreesContainer != null)
        {
            foreach (Transform child in weaponTreesContainer)
            {
                bool isCurrentClass = child.name == "Tree_" + className;
                child.gameObject.SetActive(isCurrentClass);
                if (!isCurrentClass) continue;

                var nodes = child.GetComponentsInChildren<ForgeWeaponNode>(true);
                foreach (var node in nodes)
                {
                    if (node.weaponData == null) continue;
                    node.gameObject.SetActive(true);

                    float reqMastery = (node.weaponData.isForgeable && node.weaponData.forgingRecipe != null)
                        ? node.weaponData.forgingRecipe.requiredMastery
                        : 0f;

                    bool hasMastery = node.weaponData.itemTier <= 1 || playerMastery >= reqMastery;

                    // Keep all nodes inspectable while visually indicating Mastery lock
                    if (node.nodeButton != null) node.nodeButton.interactable = true;
                    if (node.iconImage != null && node.iconImage.sprite != null)
                        node.iconImage.color = hasMastery ? Color.white : new Color(0.45f, 0.45f, 0.50f, 0.85f);

                    var lockBadge = node.transform.Find("LockBadge");
                    if (lockBadge != null) lockBadge.gameObject.SetActive(!hasMastery);

                    var reqText = node.transform.Find("ReqText")?.GetComponent<TMP_Text>();
                    if (reqText != null)
                    {
                        if (node.weaponData.itemTier <= 1)
                        {
                            reqText.text = "Base Weapon";
                            reqText.color = ColGold;
                        }
                        else if (hasMastery)
                        {
                            int gCost = node.weaponData.forgingRecipe != null ? node.weaponData.forgingRecipe.goldCost : 0;
                            reqText.text = $"Ready • {gCost:N0} G";
                            reqText.color = ColReady;
                        }
                        else
                        {
                            reqText.text = $"Req: {reqMastery:F0} Mastery";
                            reqText.color = ColBlocked;
                        }
                    }
                }
            }
        }

        if (detailPanel != null) detailPanel.SetActive(false);
        var contentTf = GetPanelContentTransform();
        if (contentTf != null) contentTf.gameObject.SetActive(false);
        if (masteryOverviewContainer != null) masteryOverviewContainer.gameObject.SetActive(false);
    }

    private void OnRadialWeaponClicked(string itemID)
    {
        var forgeManager = ForgeManager.Instance;
        if (forgeManager == null) return;

        ItemData weaponData = forgeManager.GetWeaponTemplate(itemID);
        if (weaponData == null) return;

        currentResultItemID = itemID;
        ItemData resultWeapon = weaponData;

        var forgingSystem = ForgingSystem.Instance;
        ForgingRecipe recipe = null;
        if (forgingSystem != null)
        {
            recipe = forgingSystem.recipes.FirstOrDefault(r => r.resultItem != null && r.resultItem.itemID == itemID);
            if (recipe == null)
                recipe = forgingSystem.recipes.FirstOrDefault(r => r.resultItemID == itemID);
        }

        currentRecipe = recipe;

        ItemData baseWeapon = resultWeapon;
        if (recipe != null && recipe.requiredWeapons != null && recipe.requiredWeapons.Count > 0)
        {
            var reqW = recipe.requiredWeapons[0];
            if (reqW != null && reqW.weapon != null)
            {
                var baseTemplate = forgeManager.GetWeaponTemplate(reqW.weapon.itemID);
                if (baseTemplate != null) baseWeapon = baseTemplate;
            }
        }

        selectedWeapon = baseWeapon;

        if (detailPanel != null) detailPanel.SetActive(true);
        var contentTf = GetPanelContentTransform();
        if (contentTf != null) contentTf.gameObject.SetActive(true);
        if (radialTreeObj != null) radialTreeObj.gameObject.SetActive(false);
        if (masteryOverviewContainer != null) masteryOverviewContainer.gameObject.SetActive(false);

        if (resultPreviewGroup != null) resultPreviewGroup.SetActive(true);

        Sprite baseSp = LoadItemSprite(baseWeapon.iconPath);
        if (baseWeaponIcon != null)
        {
            baseWeaponIcon.sprite = baseSp;
            baseWeaponIcon.color = baseSp != null ? Color.white : new Color(1, 1, 1, 0);
            baseWeaponIcon.preserveAspect = true;
        }
        if (baseEmptyFallback != null) baseEmptyFallback.SetActive(baseSp == null);
        if (baseWeaponNameText != null) baseWeaponNameText.text = baseWeapon.itemName;

        Sprite resSp = LoadItemSprite(resultWeapon.iconPath);
        if (resultWeaponIcon != null)
        {
            resultWeaponIcon.sprite = resSp;
            resultWeaponIcon.color = resSp != null ? Color.white : new Color(1, 1, 1, 0);
            resultWeaponIcon.preserveAspect = true;
        }
        if (resultEmptyFallback != null) resultEmptyFallback.SetActive(resSp == null);
        if (resultWeaponNameText != null) resultWeaponNameText.text = resultWeapon.itemName;

        if (weaponNameText != null) weaponNameText.text = resultWeapon.itemName;
        if (weaponClassText != null) weaponClassText.text = $"Class: {resultWeapon.weaponClassName}  •  Tier {resultWeapon.itemTier}";
        if (weaponDescText != null) weaponDescText.text = string.IsNullOrEmpty(resultWeapon.description) ? "Masterwork forged armament." : resultWeapon.description;

        UpdateMasteryDisplay(resultWeapon, null);
        UpdateStatsDisplay(baseWeapon, currentRecipe != null ? resultWeapon : null);

        if (currentRecipe != null)
        {
            if (forgeeLevelText != null)
                forgeeLevelText.text = $"Forge Level: {weaponData.forgeLevel} / {forgeManager.GetMaxForgeLevel()}";
            RefreshMaterialRequirements();
        }
        else
        {
            ClearMaterialSlots();
            if (forgeeLevelText != null)
                forgeeLevelText.text = "Tier 1 Foundation";
            if (goldRequiredText != null)
            {
                goldRequiredText.text = "Base Weapon (Purchase at Merchant)";
                goldRequiredText.color = ColGold;
            }
            if (statusFeedbackText != null)
            {
                statusFeedbackText.text = "Used as foundation for Tier 2+ upgrades.";
                statusFeedbackText.color = ColGold;
            }
            if (forgeButton != null)
            {
                forgeButton.interactable = false;
                SetForgeButtonLabel("BASE WEAPON");
            }
        }
    }

    private static Sprite LoadItemSprite(string iconPath)
    {
        if (string.IsNullOrEmpty(iconPath)) return null;
        var sp = Resources.Load<Sprite>(iconPath);
        if (sp == null)
        {
            var tex = Resources.Load<Texture2D>(iconPath);
            if (tex != null) sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }
        return sp;
    }

    private readonly string[] weaponClasses = new string[] {
        "DualBlades", "Staff", "Bow", "Orb", "Greatsaxe", "Greatsword", "Katana", "Warhammer", "Spear"
    };

    private void UpdateMasteryDisplay(ItemData weapon, string overrideClassName = null)
    {
        float currentMastery = 0f;
        string className = !string.IsNullOrEmpty(overrideClassName) ? overrideClassName : (weapon != null ? weapon.weaponClassName : "");

        if (Inventory.Instance != null && !string.IsNullOrEmpty(className))
            currentMastery = Inventory.Instance.GetClassMastery(className);

        float targetMastery = (currentRecipe != null && currentRecipe.requiredMastery > 0f)
            ? currentRecipe.requiredMastery
            : (ForgeManager.Instance != null ? ForgeManager.Instance.GetMasteryMilestone(className, currentMastery) : 100f);

        if (masteryProgressBar != null)
        {
            masteryProgressBar.minValue = 0f;
            masteryProgressBar.maxValue = Mathf.Max(1f, targetMastery);
            masteryProgressBar.value = Mathf.Clamp(currentMastery, 0f, masteryProgressBar.maxValue);
        }

        if (masteryPercentText != null)
            masteryPercentText.text = $"Mastery: {currentMastery:F1} / {targetMastery:F0}";
    }

    private void UpdateStatsDisplay(ItemData weapon, ItemData resultWeapon = null)
    {
        if (statsText == null || weapon == null) return;

        var sb = new System.Text.StringBuilder();
        if (weapon.modifiers != null && weapon.modifiers.Count > 0)
        {
            foreach (var mod in weapon.modifiers)
            {
                if (!mod.isMainStat) continue;

                var sign = mod.value >= 0 ? "+" : "";
                var val = mod.percent ? $"{sign}{mod.value}%" : $"{sign}{mod.value}";

                if (resultWeapon != null && resultWeapon.modifiers != null)
                {
                    var resultMod = resultWeapon.modifiers.FirstOrDefault(m => m.stat == mod.stat && m.isMainStat);
                    if (resultMod != null)
                    {
                        float diff = resultMod.value - mod.value;
                        if (diff > 0)
                        {
                            var diffVal = resultMod.percent ? $"+{diff}%" : $"+{diff}";
                            var newVal = resultMod.percent ? $"{resultMod.value}%" : $"{resultMod.value}";
                            sb.AppendLine($"<color=#FFB300><b>{mod.stat}: {mod.value} ➔ <color=#4CAF50>{newVal} ({diffVal})</color></b></color>");
                            continue;
                        }
                    }
                }
                sb.AppendLine($"<color=#FFB300><b>{mod.stat}: {val}</b></color>");
            }

            foreach (var mod in weapon.modifiers)
            {
                if (mod.isMainStat) continue;

                var sign = mod.value >= 0 ? "+" : "";
                var val = mod.percent ? $"{sign}{mod.percentValue.ToString("0.##")}%" : $"{sign}{mod.value}";

                if (resultWeapon != null && resultWeapon.modifiers != null)
                {
                    var resultMod = resultWeapon.modifiers.FirstOrDefault(m => m.stat == mod.stat && !m.isMainStat);
                    if (resultMod != null)
                    {
                        float diff = resultMod.percentValue > 0 ? (resultMod.percentValue - mod.percentValue) : (resultMod.value - mod.value);
                        if (diff > 0)
                        {
                            var diffVal = mod.percent ? $"+{diff.ToString("0.##")}%" : $"+{diff}";
                            var newVal = mod.percent ? $"{resultMod.percentValue.ToString("0.##")}%" : $"{resultMod.value}";
                            sb.AppendLine($"  <color=#DDDDDD>• {mod.stat}: {val} ➔ <color=#4CAF50>{newVal} ({diffVal})</color></color>");
                            continue;
                        }
                    }
                }
                sb.AppendLine($"  <color=#DDDDDD>• {mod.stat}: {val}</color>");
            }
        }

        if (resultWeapon != null && resultWeapon.modifiers != null)
        {
            foreach (var rMod in resultWeapon.modifiers)
            {
                bool alreadyShown = weapon.modifiers != null && weapon.modifiers.Any(m => m.stat == rMod.stat && m.isMainStat == rMod.isMainStat);
                if (alreadyShown) continue;
                var sign = rMod.value >= 0 ? "+" : "";
                var val = rMod.percent ? $"{sign}{(rMod.percentValue > 0 ? rMod.percentValue : rMod.value):0.##}%" : $"{sign}{rMod.value}";
                sb.AppendLine($"<color=#4CAF50>+ New {(rMod.isMainStat ? "" : "• ")}{rMod.stat}: {val}</color>");
            }
        }

        ItemData skillSource = resultWeapon ?? weapon;
        if (skillSource.hasSkill && !string.IsNullOrEmpty(skillSource.weaponSkill.skillName))
        {
            if (sb.Length > 0) sb.AppendLine();
            sb.AppendLine($"<color=#D8BC76><b>Weapon Skill: {skillSource.weaponSkill.skillName}</b></color>");
            if (!string.IsNullOrEmpty(skillSource.weaponSkill.description))
                sb.AppendLine($"<color=#ADA28C>{skillSource.weaponSkill.description}</color>");
        }

        if (sb.Length == 0)
            sb.Append("<color=#ADA28C>Blueprint forged with base item attributes.</color>");

        statsText.text = sb.ToString().TrimEnd();
    }

    private void ClearMaterialSlots()
    {
        if (materialsListParent != null)
        {
            for (int i = materialsListParent.childCount - 1; i >= 0; i--)
            {
                var child = materialsListParent.GetChild(i);
                child.SetParent(null, false);
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }
        spawnedMaterialSlots.Clear();
    }

    private void RefreshMaterialRequirements()
    {
        if (currentRecipe == null) return;
        if (materialsListParent == null)
        {
            Debug.LogError("[ForgeUI] materialsListParent is missing!");
            return;
        }

        ClearMaterialSlots();

        var forgingSystem = ForgingSystem.Instance;
        if (materialSlotPrefab != null && forgingSystem != null && currentRecipe.requiredMaterials != null)
        {
            foreach (var req in currentRecipe.requiredMaterials)
            {
                if (req == null) continue;
                GameObject slot = Instantiate(materialSlotPrefab, materialsListParent);
                spawnedMaterialSlots.Add(slot);

                var materialUI = slot.GetComponent<MaterialSlotUI>();
                if (materialUI != null && req.material != null)
                {
                    int playerHas = forgingSystem.GetMaterialQuantity(req.material.materialID);
                    materialUI.SetMaterial(req.material, req.quantity, playerHas);
                }
            }
        }

        RefreshGoldCostText();
        if (weaponsNeededText != null) weaponsNeededText.gameObject.SetActive(false);
        UpdateForgeButtonState();
    }

    private void RefreshGoldCostText()
    {
        if (goldRequiredText == null || currentRecipe == null) return;
        bool hasGold = PlayerStat.Instance != null && PlayerStat.Instance.CanSpendGold(currentRecipe.goldCost);
        goldRequiredText.text = $"Forge Fee: {currentRecipe.goldCost:N0} Gold";
        goldRequiredText.color = hasGold ? ColGold : ColBlocked;
    }

    private void UpdateForgeButtonState()
    {
        if (forgeButton == null || currentRecipe == null || selectedWeapon == null) return;

        var forgingSystem = ForgingSystem.Instance;
        var playerStat = PlayerStat.Instance;

        if (forgingSystem == null || playerStat == null || Inventory.Instance == null)
        {
            forgeButton.interactable = false;
            return;
        }

        string blockReason = null;
        string targetClass = currentRecipe.resultItem != null ? currentRecipe.resultItem.weaponClassName : selectedWeapon.weaponClassName;
        float currentMastery = Inventory.Instance.GetClassMastery(targetClass);

        if (currentMastery < currentRecipe.requiredMastery)
            blockReason = $"Requires {currentRecipe.requiredMastery:F0} {targetClass} Mastery ({currentMastery:F1}/{currentRecipe.requiredMastery:F0})";
        else if (!forgingSystem.HasMaterials(currentRecipe.requiredMaterials))
            blockReason = "Missing required forging materials";
        else if (!playerStat.CanSpendGold(currentRecipe.goldCost))
            blockReason = $"Need {currentRecipe.goldCost:N0} Gold";
        else
        {
            int targetTier = currentRecipe.resultItem != null ? currentRecipe.resultItem.itemTier : 1;
            foreach (var req in currentRecipe.requiredMaterials)
            {
                if (req.material != null && req.material.rarity < targetTier - 1)
                {
                    blockReason = $"Material '{req.material.materialName}' rarity too low for Tier {targetTier}";
                    break;
                }
            }
        }

        bool canForge = string.IsNullOrEmpty(blockReason);
        forgeButton.interactable = canForge;
        SetForgeButtonLabel(canForge ? $"FORGE — {currentRecipe.goldCost:N0} G" : "LOCKED");

        if (statusFeedbackText != null && _feedbackClearTime < 0f)
        {
            statusFeedbackText.text = canForge ? "All requirements met — ready to forge!" : blockReason;
            statusFeedbackText.color = canForge ? ColReady : ColBlocked;
        }
    }

    private void SetForgeButtonLabel(string text)
    {
        var label = forgeButton != null ? forgeButton.GetComponentInChildren<TMP_Text>() : null;
        if (label != null) label.text = text;
    }

    private void OnForgeButtonClicked()
    {
        if (selectedWeapon == null || currentRecipe == null || ForgeManager.Instance == null) return;

        var materials = currentRecipe.requiredMaterials
            .Where(req => req != null && req.material != null)
            .Select(req => req.material)
            .ToList();

        ItemData forgedWeapon = ForgeManager.Instance.AttemptForge(currentRecipe, materials);
        if (forgedWeapon != null)
        {
            if (statusFeedbackText != null)
            {
                statusFeedbackText.text = $"Forged {forgedWeapon.itemName}!";
                statusFeedbackText.color = ColReady;
                _feedbackClearTime = Time.unscaledTime + 3f;
            }
            UpdateHeaderGold(PlayerStat.Instance != null ? PlayerStat.Instance.GetGold() : 0);
            RefreshMaterialRequirements();
            UpdateMasteryDisplay(forgedWeapon);
        }
        else if (statusFeedbackText != null)
        {
            statusFeedbackText.text = "Forging failed — check requirements!";
            statusFeedbackText.color = ColBlocked;
            _feedbackClearTime = Time.unscaledTime + 2.5f;
        }
    }

    public void CloseForgeUI()
    {
        if (forgePanel != null && forgePanel.activeSelf)
        {
            forgePanel.SetActive(false);
            if (detailPanel != null) detailPanel.SetActive(false);
            if (recipeBookPanel != null) recipeBookPanel.SetActive(false);

            if (Time.timeScale == 0f)
                Time.timeScale = 1f;

            if (CursorManager.Instance != null) CursorManager.Instance.SetUIOpen(false);
        }
    }

    public void ForceClose()
    {
        CloseForgeUI();
    }

    private readonly List<GameObject> spawnedRecipeSlots = new List<GameObject>();

    public void OpenRecipeBook()
    {
        if (recipeBookPanel == null) return;
        recipeBookPanel.SetActive(true);

        foreach (var slot in spawnedRecipeSlots)
        {
            if (slot == null) continue;
            slot.transform.SetParent(null, false);
            slot.SetActive(false);
            Destroy(slot);
        }
        spawnedRecipeSlots.Clear();

        if (recipeBookContentParent == null || recipeBookSlotPrefab == null) return;

        var forgingSystem = ForgingSystem.Instance;
        var forgeManager = ForgeManager.Instance;
        if (forgingSystem == null || forgeManager == null) return;

        var recipesByClass = forgingSystem.recipes
            .Select(r => new { Recipe = r, ResultItem = r.resultItem != null ? new ItemData(r.resultItem.itemID) : forgeManager.GetWeaponTemplate(r.resultItemID) })
            .Where(x => x.ResultItem != null)
            .GroupBy(x => x.ResultItem.weaponClassName)
            .OrderBy(g => g.Key);

        foreach (var group in recipesByClass)
        {
            foreach (var item in group)
            {
                GameObject slot = Instantiate(recipeBookSlotPrefab, recipeBookContentParent);
                slot.SetActive(true);
                spawnedRecipeSlots.Add(slot);

                var slotUI = slot.GetComponent<RecipeBookSlotUI>();
                if (slotUI != null)
                {
                    slotUI.SetRecipe(item.Recipe, item.ResultItem);
                }
            }
        }
    }
}
