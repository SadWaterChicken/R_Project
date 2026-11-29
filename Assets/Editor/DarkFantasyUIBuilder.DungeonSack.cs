using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RProject.EditorTools
{
    public static partial class DarkFantasyUIBuilder
    {
        #region Dungeon Sack Prefab

        private static void RebuildDungeonSackPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(DungeonSackPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + DungeonSackPrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                StretchFull(root, 0, 0, 0, 0);

                var bgVignette = EnsureComponent<Image>(root);
                bgVignette.sprite = null;
                bgVignette.color = ColVignette;
                bgVignette.raycastTarget = true;

                var window = CreateUIObject("Panel_Window", root.transform);
                var winRt = window.GetComponent<RectTransform>();
                winRt.anchorMin = new Vector2(0.5f, 0.5f);
                winRt.anchorMax = new Vector2(0.5f, 0.5f);
                winRt.pivot = new Vector2(0.5f, 0.5f);
                winRt.anchoredPosition = Vector2.zero;
                winRt.sizeDelta = new Vector2(1460, 840);
                var winImg = window.AddComponent<Image>();
                winImg.sprite = theme.WindowFrame;
                winImg.type = Image.Type.Sliced;
                winImg.color = ColObsidian;

                // Header
                var header = CreateUIObject("Header", window.transform);
                var headRt = header.GetComponent<RectTransform>();
                headRt.anchorMin = new Vector2(0, 1);
                headRt.anchorMax = new Vector2(1, 1);
                headRt.pivot = new Vector2(0.5f, 1);
                headRt.anchoredPosition = new Vector2(0, -16);
                headRt.sizeDelta = new Vector2(-36, 68);
                var headImg = header.AddComponent<Image>();
                headImg.sprite = theme.HeaderBanner;
                headImg.type = Image.Type.Sliced;

                var titleGo = CreateUIObject("HeaderText", header.transform);
                var titleRt = titleGo.GetComponent<RectTransform>();
                titleRt.anchorMin = new Vector2(0, 0);
                titleRt.anchorMax = new Vector2(0.62f, 1);
                titleRt.offsetMin = new Vector2(28, 4);
                titleRt.offsetMax = new Vector2(0, -4);
                AddTMP(titleGo, theme.Font, "DUNGEON EXTRACTION SACK [U]", 26, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var countPill = CreateUIObject("ItemCountBadge", header.transform);
                var countRt = countPill.GetComponent<RectTransform>();
                countRt.anchorMin = new Vector2(1, 0.5f);
                countRt.anchorMax = new Vector2(1, 0.5f);
                countRt.pivot = new Vector2(1, 0.5f);
                countRt.anchoredPosition = new Vector2(-72, 0);
                countRt.sizeDelta = new Vector2(210, 40);
                var countImg = countPill.AddComponent<Image>();
                countImg.sprite = theme.SubPanel;
                countImg.type = Image.Type.Sliced;
                countImg.color = new Color(0.08f, 0.065f, 0.045f, 0.96f);
                var countTxtGo = CreateUIObject("CountText", countPill.transform);
                StretchFull(countTxtGo, 12, 12, 4, 4);
                var itemCountTmp = AddTMP(countTxtGo, theme.Font, "0 Loot Items", 17, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var closeBtn = CreateStyledButton("CloseButton", header.transform, theme, "X", ColBtnDanger, 20, ColIvory);
                var closeRt = closeBtn.GetComponent<RectTransform>();
                closeRt.anchorMin = new Vector2(1, 0.5f);
                closeRt.anchorMax = new Vector2(1, 0.5f);
                closeRt.pivot = new Vector2(1, 0.5f);
                closeRt.anchoredPosition = new Vector2(-14, 0);
                closeRt.sizeDelta = new Vector2(44, 44);

                // Extraction Rule Banner
                var banner = CreateUIObject("ExtractionBanner", window.transform);
                var banRt = banner.GetComponent<RectTransform>();
                banRt.anchorMin = new Vector2(0, 1);
                banRt.anchorMax = new Vector2(1, 1);
                banRt.pivot = new Vector2(0.5f, 1);
                banRt.anchoredPosition = new Vector2(0, -94);
                banRt.sizeDelta = new Vector2(-48, 38);
                var banImg = banner.AddComponent<Image>();
                banImg.sprite = theme.SubPanel;
                banImg.type = Image.Type.Sliced;
                banImg.color = new Color(0.18f, 0.09f, 0.10f, 0.90f);
                var banTxtGo = CreateUIObject("BannerText", banner.transform);
                StretchFull(banTxtGo, 18, 18, 4, 4);
                AddTMP(banTxtGo, theme.Font,
                    "EXTRACTION RULES: Escape the dungeon alive to bank loot into Inventory. Dying inside forfeits all sacked items.",
                    15, new Color(0.95f, 0.78f, 0.56f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);

                // Body (Left Grid 54%, Right Inspector 46%)
                var body = CreateUIObject("Body", window.transform);
                var bodyRt = body.GetComponent<RectTransform>();
                bodyRt.anchorMin = Vector2.zero;
                bodyRt.anchorMax = Vector2.one;
                bodyRt.offsetMin = new Vector2(24, 24);
                bodyRt.offsetMax = new Vector2(-24, -142);

                var leftCol = CreateUIObject("LeftColumn", body.transform);
                var leftRt = leftCol.GetComponent<RectTransform>();
                leftRt.anchorMin = new Vector2(0, 0);
                leftRt.anchorMax = new Vector2(0.54f, 1);
                leftRt.offsetMin = Vector2.zero;
                leftRt.offsetMax = new Vector2(-10, 0);
                var leftImg = leftCol.AddComponent<Image>();
                leftImg.sprite = theme.SubPanel;
                leftImg.type = Image.Type.Sliced;
                leftImg.color = ColSubPanel;

                var listTitle = CreateSectionTitle("LootTitle", leftCol.transform, theme, "CAPTURED LOOT");
                AnchorTopStretch(listTitle, -10, 38);

                var scroll = CreateGridScrollView("DungeonScroll", leftCol.transform, theme, new Vector2(124, 124), new Vector2(12, 12), new RectOffset(14, 14, 10, 14));
                var scrollRt = scroll.ScrollRect.GetComponent<RectTransform>();
                scrollRt.anchorMin = Vector2.zero;
                scrollRt.anchorMax = Vector2.one;
                scrollRt.offsetMin = new Vector2(12, 14);
                scrollRt.offsetMax = new Vector2(-12, -56);

                var emptyGo = CreateUIObject("EmptyState", scroll.ScrollRect.viewport);
                StretchFull(emptyGo, 36, 36, 36, 36);
                var emptyTmp = AddTMP(emptyGo, theme.Font,
                    "Dungeon Sack is empty.\n\nDefeat dungeon enemies or open chests inside dungeons to store extracted loot here.",
                    18, ColMuted, TextAlignmentOptions.Center, FontStyles.Italic);
                emptyTmp.textWrappingMode = TextWrappingModes.Normal;

                var rightCol = CreateUIObject("RightColumn", body.transform);
                var rightRt = rightCol.GetComponent<RectTransform>();
                rightRt.anchorMin = new Vector2(0.54f, 0);
                rightRt.anchorMax = new Vector2(1, 1);
                rightRt.offsetMin = new Vector2(10, 0);
                rightRt.offsetMax = Vector2.zero;
                var rightImg = rightCol.AddComponent<Image>();
                rightImg.sprite = theme.SubPanel;
                rightImg.type = Image.Type.Sliced;
                rightImg.color = ColSubPanel;

                var detailPanel = BuildInventoryDetailSubPanel(
                    rightCol.transform, theme,
                    out var detailIcon, out var detailName, out var detailDesc,
                    out var detailPrice, out var detailQty, out var detailStats,
                    out var detailMasteryBar, out var detailMasteryText,
                    out var useButton, out var closeDetailButton);

                var detHeader = detailPanel.transform.Find("DetailHeader")?.GetComponentInChildren<TMP_Text>();
                if (detHeader != null) detHeader.text = "LOOT INSPECTOR";

                if (useButton != null)
                {
                    useButton.interactable = false;
                    var useImg = useButton.GetComponent<Image>();
                    if (useImg != null) useImg.color = ColBtnNeutral;
                    var useLbl = useButton.GetComponentInChildren<TMP_Text>();
                    if (useLbl != null) useLbl.text = "SACKED — EXTRACT TO EQUIP";
                }

                var sackUI = EnsureComponent<DungeonSackUI>(root);
                sackUI.itemSlotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ItemSlotPrefabPath);
                sackUI.contentParent = scroll.Content;
                sackUI.emptyStateObj = emptyGo;
                sackUI.itemCountText = itemCountTmp;
                sackUI.closeButton = closeBtn;

                sackUI.detailPanel = detailPanel;
                sackUI.detailIcon = detailIcon;
                sackUI.detailName = detailName;
                sackUI.detailDesc = detailDesc;
                sackUI.detailPrice = detailPrice;
                sackUI.detailQty = detailQty;
                sackUI.detailStats = detailStats;
                sackUI.detailMasteryBar = detailMasteryBar;
                sackUI.detailMasteryText = detailMasteryText;
                sackUI.useButton = useButton;
                sackUI.closeDetailButton = closeDetailButton;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, DungeonSackPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        #endregion
    }
}
