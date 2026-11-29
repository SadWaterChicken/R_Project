using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RProject.EditorTools
{
    public static partial class DarkFantasyUIBuilder
    {
        #region MaterialSlot & Panel_Forge Prefabs

        private static void RebuildMaterialSlotPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(MaterialSlotPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + MaterialSlotPrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                var rt = EnsureRectTransform(root);
                rt.sizeDelta = new Vector2(0, 68);
                var le = EnsureComponent<LayoutElement>(root);
                le.preferredHeight = 68;
                le.minHeight = 68;

                var bg = EnsureComponent<Image>(root);
                bg.sprite = theme.SubPanel;
                bg.type = Image.Type.Sliced;
                bg.color = new Color(0.085f, 0.078f, 0.110f, 0.96f);

                var frame = CreateUIObject("IconFrame", root.transform);
                var fRt = frame.GetComponent<RectTransform>();
                fRt.anchorMin = new Vector2(0, 0.5f);
                fRt.anchorMax = new Vector2(0, 0.5f);
                fRt.pivot = new Vector2(0, 0.5f);
                fRt.anchoredPosition = new Vector2(12, 0);
                fRt.sizeDelta = new Vector2(52, 52);
                var fImg = frame.AddComponent<Image>();
                fImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
                fImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;

                var sock = CreateUIObject("SocketBG", frame.transform);
                StretchFull(sock, 4, 4, 4, 4);
                var sImg = sock.AddComponent<Image>();
                sImg.sprite = theme.SubPanel;
                sImg.type = Image.Type.Sliced;
                sImg.color = ColSlotSocket;

                var emptyGo = CreateUIObject("EmptyIconFallback", frame.transform);
                StretchFull(emptyGo, 10, 10, 10, 10);
                var emptyImg = emptyGo.AddComponent<Image>();
                emptyImg.sprite = theme.EmptyRune;
                emptyImg.preserveAspect = true;
                emptyGo.SetActive(false);

                var iconGo = CreateUIObject("MaterialIcon", frame.transform);
                StretchFull(iconGo, 8, 8, 8, 8);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;

                var nameGo = CreateUIObject("MaterialNameText", root.transform);
                var nRt = nameGo.GetComponent<RectTransform>();
                nRt.anchorMin = new Vector2(0, 0);
                nRt.anchorMax = new Vector2(1, 1);
                nRt.offsetMin = new Vector2(78, 6);
                nRt.offsetMax = new Vector2(-120, -6);
                var nameTmp = AddTMP(nameGo, theme.Font, "Material Name", 17, ColIvory, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var qtyGo = CreateUIObject("QuantityText", root.transform);
                var qRt = qtyGo.GetComponent<RectTransform>();
                qRt.anchorMin = new Vector2(1, 0);
                qRt.anchorMax = new Vector2(1, 1);
                qRt.pivot = new Vector2(1, 0.5f);
                qRt.anchoredPosition = new Vector2(-16, 0);
                qRt.sizeDelta = new Vector2(100, 0);
                var qtyTmp = AddTMP(qtyGo, theme.Font, "0 / 1", 18, ColIvory, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

                var matSlot = EnsureComponent<MaterialSlotUI>(root);
                matSlot.materialIcon = iconImg;
                matSlot.emptyIconFallback = emptyGo;
                matSlot.materialNameText = nameTmp;
                matSlot.quantityText = qtyTmp;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, MaterialSlotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void RebuildPanelForgePrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(PanelForgePrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + PanelForgePrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                StretchFull(root, 0, 0, 0, 0);

                var backdrop = EnsureComponent<Image>(root);
                backdrop.sprite = null;
                backdrop.color = ColVignette;
                backdrop.raycastTarget = true;

                var window = CreateUIObject("Panel_Window", root.transform);
                var winRt = window.GetComponent<RectTransform>();
                winRt.anchorMin = new Vector2(0.5f, 0.5f);
                winRt.anchorMax = new Vector2(0.5f, 0.5f);
                winRt.pivot = new Vector2(0.5f, 0.5f);
                winRt.anchoredPosition = Vector2.zero;
                winRt.sizeDelta = new Vector2(1680, 900);
                var winImg = window.AddComponent<Image>();
                winImg.sprite = theme.WindowFrame;
                winImg.type = Image.Type.Sliced;
                winImg.color = ColObsidian;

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
                headImg.color = Color.white;

                var titleGo = CreateUIObject("Text_Title", header.transform);
                var titleRt = titleGo.GetComponent<RectTransform>();
                titleRt.anchorMin = new Vector2(0, 0);
                titleRt.anchorMax = new Vector2(0.45f, 1);
                titleRt.offsetMin = new Vector2(28, 4);
                titleRt.offsetMax = new Vector2(0, -4);
                var npcNameTmp = AddTMP(titleGo, theme.Font, "BLACKSMITH FORGE", 28, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var recipeBtn = CreateStyledButton("OpenRecipeBookButton", header.transform, theme, "RECIPE BOOK", ColBtnSell, 16, ColIvory);
                var recipeBtnRt = recipeBtn.GetComponent<RectTransform>();
                recipeBtnRt.anchorMin = new Vector2(1, 0.5f);
                recipeBtnRt.anchorMax = new Vector2(1, 0.5f);
                recipeBtnRt.pivot = new Vector2(1, 0.5f);
                recipeBtnRt.anchoredPosition = new Vector2(-310, 0);
                recipeBtnRt.sizeDelta = new Vector2(170, 42);

                var goldBadge = CreateUIObject("GoldBadge", header.transform);
                var goldRt = goldBadge.GetComponent<RectTransform>();
                goldRt.anchorMin = new Vector2(1, 0.5f);
                goldRt.anchorMax = new Vector2(1, 0.5f);
                goldRt.pivot = new Vector2(1, 0.5f);
                goldRt.anchoredPosition = new Vector2(-76, 0);
                goldRt.sizeDelta = new Vector2(220, 42);
                var goldBg = goldBadge.AddComponent<Image>();
                goldBg.sprite = theme.SubPanel;
                goldBg.type = Image.Type.Sliced;
                goldBg.color = new Color(0.16f, 0.13f, 0.09f, 0.98f);
                var goldTxtGo = CreateUIObject("HeaderGoldText", goldBadge.transform);
                StretchFull(goldTxtGo, 10, 10, 2, 2);
                var headerGoldTmp = AddTMP(goldTxtGo, theme.Font, "0 Gold", 20, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var closeBtn = CreateStyledButton("Button_Close", header.transform, theme, "X", ColBtnDanger, 20, ColIvory);
                var closeRt = closeBtn.GetComponent<RectTransform>();
                closeRt.anchorMin = new Vector2(1, 0.5f);
                closeRt.anchorMax = new Vector2(1, 0.5f);
                closeRt.pivot = new Vector2(1, 0.5f);
                closeRt.anchoredPosition = new Vector2(-16, 0);
                closeRt.sizeDelta = new Vector2(44, 42);

                var body = CreateUIObject("BodyArea", window.transform);
                var bodyRt = body.GetComponent<RectTransform>();
                bodyRt.anchorMin = Vector2.zero;
                bodyRt.anchorMax = Vector2.one;
                bodyRt.offsetMin = new Vector2(24, 22);
                bodyRt.offsetMax = new Vector2(-24, -96);

                var allWeaponAssets = Resources.LoadAll<BaseItemData>("ItemDatabase")
                    .Where(w => w != null && !string.IsNullOrEmpty(w.weaponClassName))
                    .GroupBy(w => w.itemID)
                    .Select(g => g.First())
                    .Where(w => w.itemID != "rusty_dual_blades")
                    .ToList();

                // === VIEW 1 & 2: RADIAL FORGE TREE ===
                var radialTree = CreateUIObject("RadialForgeTree", body.transform);
                StretchFull(radialTree, 0, 0, 0, 0);

                var classNodesGo = CreateUIObject("ClassNodes", radialTree.transform);
                var cnRt = classNodesGo.GetComponent<RectTransform>();
                cnRt.anchorMin = new Vector2(0, 0);
                cnRt.anchorMax = new Vector2(0.60f, 1);
                cnRt.offsetMin = Vector2.zero;
                cnRt.offsetMax = new Vector2(-8, 0);
                var cnBg = classNodesGo.AddComponent<Image>();
                cnBg.sprite = theme.SubPanel;
                cnBg.type = Image.Type.Sliced;
                cnBg.color = ColSubPanel;

                var cnTitle = CreateSectionTitle("DisciplineTitle", classNodesGo.transform, theme, "CHOOSE WEAPON DISCIPLINE");
                AnchorTopStretch(cnTitle, -10, 38);

                var hub = CreateUIObject("CenterCrest", classNodesGo.transform);
                var hubRt = hub.GetComponent<RectTransform>();
                hubRt.anchorMin = new Vector2(0.5f, 0.5f);
                hubRt.anchorMax = new Vector2(0.5f, 0.5f);
                hubRt.pivot = new Vector2(0.5f, 0.5f);
                hubRt.anchoredPosition = new Vector2(0, -18);
                hubRt.sizeDelta = new Vector2(180, 180);
                var hubImg = hub.AddComponent<Image>();
                hubImg.sprite = theme.SubPanel;
                hubImg.type = Image.Type.Sliced;
                hubImg.color = new Color(0.08f, 0.07f, 0.10f, 0.96f);
                var hubRune = CreateUIObject("Rune", hub.transform);
                StretchFull(hubRune, 22, 22, 22, 22);
                var hubRuneImg = hubRune.AddComponent<Image>();
                hubRuneImg.sprite = theme.EmptyRune;
                hubRuneImg.color = new Color(0.847f, 0.737f, 0.463f, 0.18f);
                hubRuneImg.preserveAspect = true;
                var hubTxtGo = CreateUIObject("HubLabel", hub.transform);
                StretchFull(hubTxtGo, 12, 12, 12, 12);
                AddTMP(hubTxtGo, theme.Font, "SELECT\nDISCIPLINE", 16, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var weaponTreesGo = CreateUIObject("WeaponTrees", radialTree.transform);
                StretchFull(weaponTreesGo, 0, 0, 0, 0);
                var wtBg = weaponTreesGo.AddComponent<Image>();
                wtBg.sprite = theme.SubPanel;
                wtBg.type = Image.Type.Sliced;
                wtBg.color = ColSubPanel;

                var treeTopBar = CreateUIObject("TreeTopBar", radialTree.transform);
                var ttbRt = treeTopBar.GetComponent<RectTransform>();
                ttbRt.anchorMin = new Vector2(0, 1);
                ttbRt.anchorMax = new Vector2(1, 1);
                ttbRt.pivot = new Vector2(0.5f, 1);
                ttbRt.anchoredPosition = new Vector2(0, -14);
                ttbRt.sizeDelta = new Vector2(-36, 48);

                var radialBackBtn = CreateStyledButton("BackButton", treeTopBar.transform, theme, "ALL CLASSES", ColBtnNeutral, 15, ColIvory);
                var rbRt = radialBackBtn.GetComponent<RectTransform>();
                rbRt.anchorMin = new Vector2(0, 0.5f);
                rbRt.anchorMax = new Vector2(0, 0.5f);
                rbRt.pivot = new Vector2(0, 0.5f);
                rbRt.anchoredPosition = Vector2.zero;
                rbRt.sizeDelta = new Vector2(170, 40);

                var treeTitleGo = CreateUIObject("TreeClassTitle", treeTopBar.transform);
                var ttRt = treeTitleGo.GetComponent<RectTransform>();
                ttRt.anchorMin = new Vector2(0.18f, 0);
                ttRt.anchorMax = new Vector2(0.62f, 1);
                ttRt.offsetMin = Vector2.zero;
                ttRt.offsetMax = Vector2.zero;
                var treeTitleTmp = AddTMP(treeTitleGo, theme.Font, "PROGRESSION", 22, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var radialMasteryBar = CreateStyledSlider("RadialMasteryBar", treeTopBar.transform, theme, ColBarMastery);
                var rmbRt = radialMasteryBar.GetComponent<RectTransform>();
                rmbRt.anchorMin = new Vector2(0.65f, 0.5f);
                rmbRt.anchorMax = new Vector2(0.86f, 0.5f);
                rmbRt.pivot = new Vector2(0.5f, 0.5f);
                rmbRt.anchoredPosition = Vector2.zero;
                rmbRt.sizeDelta = new Vector2(0, 20);

                var radialMasteryTxtGo = CreateUIObject("RadialMasteryText", treeTopBar.transform);
                var rmtRt = radialMasteryTxtGo.GetComponent<RectTransform>();
                rmtRt.anchorMin = new Vector2(0.87f, 0);
                rmtRt.anchorMax = new Vector2(1, 1);
                rmtRt.offsetMin = Vector2.zero;
                rmtRt.offsetMax = Vector2.zero;
                var radialMasteryTmp = AddTMP(radialMasteryTxtGo, theme.Font, "Mastery: 0 / 100", 15, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

                string[] classes = new[] { "Greatsword", "DualBlades", "Katana", "Warhammer", "Greatsaxe", "Spear", "Bow", "Staff", "Orb" };
                for (int i = 0; i < classes.Length; i++)
                {
                    string cls = classes[i];
                    var clsWeapons = allWeaponAssets.Where(w => w.weaponClassName == cls)
                        .OrderBy(w => w.itemTier)
                        .ThenBy(w => w.itemName)
                        .ToList();

                    var treeGo = CreateUIObject("Tree_" + cls, weaponTreesGo.transform);
                    StretchFull(treeGo, 20, 20, 20, 74);
                    BuildProgressionTree(treeGo.transform, theme, clsWeapons);
                    treeGo.SetActive(false);

                    float angle = (90f - i * (360f / classes.Length)) * Mathf.Deg2Rad;
                    Vector2 ringPos = new Vector2(Mathf.Cos(angle) * 320f, Mathf.Sin(angle) * 245f - 18f);

                    var repWeapon = clsWeapons.FirstOrDefault(w => w.itemTier == 1) ?? clsWeapons.FirstOrDefault();
                    Sprite repSprite = repWeapon != null ? LoadSpriteFromPath(repWeapon.iconPath) : null;

                    var clsNodeGo = CreateUIObject("Class_" + cls, classNodesGo.transform);
                    var clsRt = clsNodeGo.GetComponent<RectTransform>();
                    clsRt.anchorMin = new Vector2(0.5f, 0.5f);
                    clsRt.anchorMax = new Vector2(0.5f, 0.5f);
                    clsRt.pivot = new Vector2(0.5f, 0.5f);
                    clsRt.anchoredPosition = ringPos;
                    clsRt.sizeDelta = new Vector2(114, 128);

                    var socketBtn = CreateUIObject("Socket", clsNodeGo.transform);
                    var sbRt = socketBtn.GetComponent<RectTransform>();
                    sbRt.anchorMin = new Vector2(0.5f, 1f);
                    sbRt.anchorMax = new Vector2(0.5f, 1f);
                    sbRt.pivot = new Vector2(0.5f, 1f);
                    sbRt.anchoredPosition = Vector2.zero;
                    sbRt.sizeDelta = new Vector2(96, 96);
                    var frameImg = socketBtn.AddComponent<Image>();
                    frameImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
                    frameImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;

                    var innerBg = CreateUIObject("SocketBG", socketBtn.transform);
                    StretchFull(innerBg, 6, 6, 6, 6);
                    var innerImg = innerBg.AddComponent<Image>();
                    innerImg.sprite = theme.SubPanel;
                    innerImg.type = Image.Type.Sliced;
                    innerImg.color = ColSlotSocket;
                    innerImg.raycastTarget = false;

                    var iconGo = CreateUIObject("Icon", socketBtn.transform);
                    StretchFull(iconGo, 12, 12, 12, 12);
                    var iconImg = iconGo.AddComponent<Image>();
                    iconImg.sprite = repSprite != null ? repSprite : theme.EmptyRune;
                    iconImg.preserveAspect = true;
                    iconImg.raycastTarget = false;

                    var lblGo = CreateUIObject("Label", clsNodeGo.transform);
                    var lblRt = lblGo.GetComponent<RectTransform>();
                    lblRt.anchorMin = new Vector2(0, 0);
                    lblRt.anchorMax = new Vector2(1, 0);
                    lblRt.pivot = new Vector2(0.5f, 0);
                    lblRt.anchoredPosition = Vector2.zero;
                    lblRt.sizeDelta = new Vector2(24, 28);
                    AddTMP(lblGo, theme.Font, cls, 14, ColGold, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;

                    var btn = clsNodeGo.AddComponent<Button>();
                    btn.targetGraphic = frameImg;
                    ConfigureButtonColors(btn, Color.white, new Color(1.12f, 1.04f, 0.88f, 1f), new Color(0.75f, 0.72f, 0.65f, 1f));

                    var classNode = clsNodeGo.AddComponent<ForgeClassNode>();
                    classNode.className = cls;
                    classNode.nodeButton = btn;
                    classNode.weaponTreeContainer = treeGo;
                }

                weaponTreesGo.SetActive(false);
                radialBackBtn.gameObject.SetActive(false);

                var overviewPanel = CreateUIObject("MasteryOverviewPanel", radialTree.transform);
                var ovRt = overviewPanel.GetComponent<RectTransform>();
                ovRt.anchorMin = new Vector2(0.60f, 0);
                ovRt.anchorMax = new Vector2(1, 1);
                ovRt.offsetMin = new Vector2(8, 0);
                ovRt.offsetMax = Vector2.zero;
                var ovBg = overviewPanel.AddComponent<Image>();
                ovBg.sprite = theme.SubPanel;
                ovBg.type = Image.Type.Sliced;
                ovBg.color = ColSubPanel;

                var ovTitle = CreateSectionTitle("TitleText", overviewPanel.transform, theme, "WEAPON CLASS MASTERIES");
                AnchorTopStretch(ovTitle, -10, 38);

                var ovScroll = CreateVerticalScrollView("OverviewScroll", overviewPanel.transform, theme, 12, new RectOffset(18, 18, 12, 14));
                var ovScrollRt = ovScroll.ScrollRect.GetComponent<RectTransform>();
                ovScrollRt.anchorMin = Vector2.zero;
                ovScrollRt.anchorMax = Vector2.one;
                ovScrollRt.offsetMin = new Vector2(10, 14);
                ovScrollRt.offsetMax = new Vector2(-10, -54);

                var rowTemplate = CreateUIObject("MasteryRowPrefab", ovScroll.Content);
                rowTemplate.AddComponent<LayoutElement>().preferredHeight = 46;
                var rowBg = rowTemplate.AddComponent<Image>();
                rowBg.sprite = theme.BarTrack;
                rowBg.type = Image.Type.Sliced;
                rowBg.color = new Color(0.085f, 0.08f, 0.11f, 0.94f);

                var cNameGo = CreateUIObject("ClassNameText", rowTemplate.transform);
                var cNameRt = cNameGo.GetComponent<RectTransform>();
                cNameRt.anchorMin = new Vector2(0, 0);
                cNameRt.anchorMax = new Vector2(0.28f, 1);
                cNameRt.offsetMin = new Vector2(14, 2);
                cNameRt.offsetMax = new Vector2(0, -2);
                AddTMP(cNameGo, theme.Font, "Class", 15, ColIvory, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var mSlider = CreateStyledSlider("Slider", rowTemplate.transform, theme, ColBarMastery);
                var msRt = mSlider.GetComponent<RectTransform>();
                msRt.anchorMin = new Vector2(0.30f, 0.25f);
                msRt.anchorMax = new Vector2(0.76f, 0.75f);
                msRt.offsetMin = Vector2.zero;
                msRt.offsetMax = Vector2.zero;

                var mValGo = CreateUIObject("ValueText", rowTemplate.transform);
                var mvRt = mValGo.GetComponent<RectTransform>();
                mvRt.anchorMin = new Vector2(0.77f, 0);
                mvRt.anchorMax = new Vector2(1, 1);
                mvRt.offsetMin = Vector2.zero;
                mvRt.offsetMax = new Vector2(-14, 0);
                AddTMP(mValGo, theme.Font, "0.0 / 100", 14, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);
                rowTemplate.SetActive(false);

                // === VIEW 3: FORGING WORKBENCH (Panel_Content) ===
                var panelContent = CreateUIObject("Panel_Content", body.transform);
                StretchFull(panelContent, 0, 0, 0, 0);

                var wbTop = CreateUIObject("WorkbenchTopBar", panelContent.transform);
                var wbRt = wbTop.GetComponent<RectTransform>();
                wbRt.anchorMin = new Vector2(0, 1);
                wbRt.anchorMax = new Vector2(1, 1);
                wbRt.pivot = new Vector2(0.5f, 1);
                wbRt.anchoredPosition = Vector2.zero;
                wbRt.sizeDelta = new Vector2(0, 48);

                var detailsBackBtn = CreateStyledButton("DetailsBackButton", wbTop.transform, theme, "WEAPON TREE", ColBtnNeutral, 15, ColIvory);
                var dbRt = detailsBackBtn.GetComponent<RectTransform>();
                dbRt.anchorMin = new Vector2(0, 0.5f);
                dbRt.anchorMax = new Vector2(0, 0.5f);
                dbRt.pivot = new Vector2(0, 0.5f);
                dbRt.anchoredPosition = Vector2.zero;
                dbRt.sizeDelta = new Vector2(170, 40);

                var wbTitleGo = CreateUIObject("WorkbenchTitle", wbTop.transform);
                StretchFull(wbTitleGo, 190, 190, 0, 0);
                AddTMP(wbTitleGo, theme.Font, "FORGING WORKBENCH", 22, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var split = CreateUIObject("WorkbenchSplit", panelContent.transform);
                var splitRt = split.GetComponent<RectTransform>();
                splitRt.anchorMin = Vector2.zero;
                splitRt.anchorMax = Vector2.one;
                splitRt.offsetMin = Vector2.zero;
                splitRt.offsetMax = new Vector2(0, -56);
                var splitLayout = split.AddComponent<HorizontalLayoutGroup>();
                splitLayout.spacing = 18;
                splitLayout.childControlWidth = true;
                splitLayout.childControlHeight = true;
                splitLayout.childForceExpandWidth = true;
                splitLayout.childForceExpandHeight = true;

                var panelDetail = CreateUIObject("Panel_Detail", split.transform);
                var pdBg = panelDetail.AddComponent<Image>();
                pdBg.sprite = theme.SubPanel;
                pdBg.type = Image.Type.Sliced;
                pdBg.color = ColSubPanel;

                var pdHeader = CreateSectionTitle("DetailHeader", panelDetail.transform, theme, "BLUEPRINT & ATTRIBUTES");
                AnchorTopStretch(pdHeader, -10, 38);

                var previewGrp = CreateUIObject("ResultPreviewGroup", panelDetail.transform);
                var pgRt = previewGrp.GetComponent<RectTransform>();
                pgRt.anchorMin = new Vector2(0, 1);
                pgRt.anchorMax = new Vector2(1, 1);
                pgRt.pivot = new Vector2(0.5f, 1);
                pgRt.anchoredPosition = new Vector2(0, -56);
                pgRt.sizeDelta = new Vector2(-40, 152);

                CreateForgePreviewSocket("BaseSocket", previewGrp.transform, theme, new Vector2(-150, 12), 108, out Image baseIconImg, out GameObject baseEmptyObj);
                var baseLblGo = CreateUIObject("BaseWeaponName", previewGrp.transform);
                var baseLblRt = baseLblGo.GetComponent<RectTransform>();
                baseLblRt.anchorMin = new Vector2(0.5f, 0);
                baseLblRt.anchorMax = new Vector2(0.5f, 0);
                baseLblRt.pivot = new Vector2(0.5f, 0);
                baseLblRt.anchoredPosition = new Vector2(-150, 2);
                baseLblRt.sizeDelta = new Vector2(220, 28);
                var baseNameTmp = AddTMP(baseLblGo, theme.Font, "Base Weapon", 14, ColParchment, TextAlignmentOptions.Center, FontStyles.Bold);

                var arrowGo = CreateUIObject("Arrow", previewGrp.transform);
                var arrowRt = arrowGo.GetComponent<RectTransform>();
                arrowRt.anchorMin = new Vector2(0.5f, 0.5f);
                arrowRt.anchorMax = new Vector2(0.5f, 0.5f);
                arrowRt.anchoredPosition = new Vector2(0, 12);
                arrowRt.sizeDelta = new Vector2(60, 50);
                AddTMP(arrowGo, theme.Font, "=>", 30, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                CreateForgePreviewSocket("ResultSocket", previewGrp.transform, theme, new Vector2(150, 12), 116, out Image resIconImg, out GameObject resEmptyObj);
                var resLblGo = CreateUIObject("ResultWeaponName", previewGrp.transform);
                var resLblRt = resLblGo.GetComponent<RectTransform>();
                resLblRt.anchorMin = new Vector2(0.5f, 0);
                resLblRt.anchorMax = new Vector2(0.5f, 0);
                resLblRt.pivot = new Vector2(0.5f, 0);
                resLblRt.anchoredPosition = new Vector2(150, 2);
                resLblRt.sizeDelta = new Vector2(240, 28);
                var resNameTmp = AddTMP(resLblGo, theme.Font, "Result Weapon", 16, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var metaRow = CreateUIObject("MetaRow", panelDetail.transform);
                var mrRt = metaRow.GetComponent<RectTransform>();
                mrRt.anchorMin = new Vector2(0, 1);
                mrRt.anchorMax = new Vector2(1, 1);
                mrRt.pivot = new Vector2(0.5f, 1);
                mrRt.anchoredPosition = new Vector2(0, -214);
                mrRt.sizeDelta = new Vector2(-48, 28);
                var wClassGo = CreateUIObject("WeaponClassText", metaRow.transform);
                var wcRt = wClassGo.GetComponent<RectTransform>();
                wcRt.anchorMin = Vector2.zero;
                wcRt.anchorMax = new Vector2(0.55f, 1);
                wcRt.offsetMin = Vector2.zero;
                wcRt.offsetMax = Vector2.zero;
                var wClassTmp = AddTMP(wClassGo, theme.Font, "Class: Weapon", 15, ColParchment, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var fLvlGo = CreateUIObject("ForgeLevelText", metaRow.transform);
                var flRt = fLvlGo.GetComponent<RectTransform>();
                flRt.anchorMin = new Vector2(0.55f, 0);
                flRt.anchorMax = Vector2.one;
                flRt.offsetMin = Vector2.zero;
                flRt.offsetMax = Vector2.zero;
                var fLvlTmp = AddTMP(fLvlGo, theme.Font, "Forge Level: 0/10", 15, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

                var mBarRow = CreateUIObject("MasteryBarRow", panelDetail.transform);
                var mbRt = mBarRow.GetComponent<RectTransform>();
                mbRt.anchorMin = new Vector2(0, 1);
                mbRt.anchorMax = new Vector2(1, 1);
                mbRt.pivot = new Vector2(0.5f, 1);
                mbRt.anchoredPosition = new Vector2(0, -248);
                mbRt.sizeDelta = new Vector2(-48, 26);
                var mProgBar = CreateStyledSlider("Slider_Mastery", mBarRow.transform, theme, ColBarMastery);
                var mpRt = mProgBar.GetComponent<RectTransform>();
                mpRt.anchorMin = new Vector2(0, 0.1f);
                mpRt.anchorMax = new Vector2(0.66f, 0.9f);
                mpRt.offsetMin = Vector2.zero;
                mpRt.offsetMax = Vector2.zero;
                var mPctGo = CreateUIObject("MasteryPercentText", mBarRow.transform);
                var mpctRt = mPctGo.GetComponent<RectTransform>();
                mpctRt.anchorMin = new Vector2(0.68f, 0);
                mpctRt.anchorMax = Vector2.one;
                mpctRt.offsetMin = Vector2.zero;
                mpctRt.offsetMax = Vector2.zero;
                var mPctTmp = AddTMP(mPctGo, theme.Font, "Mastery: 0/100", 14, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

                var descGo = CreateUIObject("Text_Description", panelDetail.transform);
                var dRt = descGo.GetComponent<RectTransform>();
                dRt.anchorMin = new Vector2(0, 1);
                dRt.anchorMax = new Vector2(1, 1);
                dRt.pivot = new Vector2(0.5f, 1);
                dRt.anchoredPosition = new Vector2(0, -284);
                dRt.sizeDelta = new Vector2(-48, 72);
                var wDescTmp = AddTMP(descGo, theme.Font, "Description", 16, ColParchment, TextAlignmentOptions.TopLeft, FontStyles.Normal);
                wDescTmp.textWrappingMode = TextWrappingModes.Normal;
                wDescTmp.overflowMode = TextOverflowModes.Ellipsis;

                var statsBox = CreateUIObject("StatsBox", panelDetail.transform);
                var sbBoxRt = statsBox.GetComponent<RectTransform>();
                sbBoxRt.anchorMin = Vector2.zero;
                sbBoxRt.anchorMax = Vector2.one;
                sbBoxRt.offsetMin = new Vector2(24, 24);
                sbBoxRt.offsetMax = new Vector2(-24, -364);
                var sbBoxImg = statsBox.AddComponent<Image>();
                sbBoxImg.sprite = theme.SubPanel;
                sbBoxImg.type = Image.Type.Sliced;
                sbBoxImg.color = new Color(0.075f, 0.068f, 0.092f, 0.94f);
                var statsTxtGo = CreateUIObject("Text_Stats", statsBox.transform);
                StretchFull(statsTxtGo, 16, 16, 14, 14);
                var statsTmp = AddTMP(statsTxtGo, theme.Font, "", 17, ColIvory, TextAlignmentOptions.TopLeft, FontStyles.Normal);
                statsTmp.textWrappingMode = TextWrappingModes.Normal;

                var panelReq = CreateUIObject("Panel_Requirements", split.transform);
                var prBg = panelReq.AddComponent<Image>();
                prBg.sprite = theme.SubPanel;
                prBg.type = Image.Type.Sliced;
                prBg.color = ColSubPanel;

                var prHeader = CreateSectionTitle("Text_ReqTitle", panelReq.transform, theme, "MATERIALS & CRAFTING");
                AnchorTopStretch(prHeader, -10, 38);

                var matScroll = CreateVerticalScrollView("ScrollView_Materials", panelReq.transform, theme, 10, new RectOffset(14, 14, 10, 12));
                var matScrollRt = matScroll.ScrollRect.GetComponent<RectTransform>();
                matScrollRt.anchorMin = Vector2.zero;
                matScrollRt.anchorMax = Vector2.one;
                matScrollRt.offsetMin = new Vector2(14, 178);
                matScrollRt.offsetMax = new Vector2(-14, -56);

                var costCard = CreateUIObject("CostSummaryBox", panelReq.transform);
                var ccRt = costCard.GetComponent<RectTransform>();
                ccRt.anchorMin = new Vector2(0, 0);
                ccRt.anchorMax = new Vector2(1, 0);
                ccRt.pivot = new Vector2(0.5f, 0);
                ccRt.anchoredPosition = new Vector2(0, 92);
                ccRt.sizeDelta = new Vector2(-48, 72);
                var ccImg = costCard.AddComponent<Image>();
                ccImg.sprite = theme.SubPanel;
                ccImg.type = Image.Type.Sliced;
                ccImg.color = new Color(0.075f, 0.068f, 0.092f, 0.94f);

                var goldReqGo = CreateUIObject("Text_GoldRequired", costCard.transform);
                var grRt = goldReqGo.GetComponent<RectTransform>();
                grRt.anchorMin = new Vector2(0, 0.5f);
                grRt.anchorMax = new Vector2(1, 1);
                grRt.offsetMin = new Vector2(16, 0);
                grRt.offsetMax = new Vector2(-16, -6);
                var goldReqTmp = AddTMP(goldReqGo, theme.Font, "Forge Fee: 0 Gold", 19, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var fbGo = CreateUIObject("StatusFeedback", costCard.transform);
                var fbRt = fbGo.GetComponent<RectTransform>();
                fbRt.anchorMin = new Vector2(0, 0);
                fbRt.anchorMax = new Vector2(1, 0.5f);
                fbRt.offsetMin = new Vector2(16, 6);
                fbRt.offsetMax = new Vector2(-16, 0);
                var fbTmp = AddTMP(fbGo, theme.Font, "", 14, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);

                var forgeBtn = CreateStyledButton("Button_Forge", panelReq.transform, theme, "FORGE WEAPON", ColBtnPrimary, 20, ColIvory);
                var forgeBtnRt = forgeBtn.GetComponent<RectTransform>();
                forgeBtnRt.anchorMin = new Vector2(0.14f, 0);
                forgeBtnRt.anchorMax = new Vector2(0.86f, 0);
                forgeBtnRt.pivot = new Vector2(0.5f, 0);
                forgeBtnRt.anchoredPosition = new Vector2(0, 22);
                forgeBtnRt.sizeDelta = new Vector2(0, 56);

                panelContent.SetActive(false);

                // === POPUP: RECIPE BOOK MODAL ===
                var recipeOverlay = CreateUIObject("RecipeBookPanel", root.transform);
                StretchFull(recipeOverlay, 0, 0, 0, 0);
                recipeOverlay.AddComponent<Image>().color = new Color(0.02f, 0.015f, 0.03f, 0.85f);

                var rbWin = CreateUIObject("RecipeWindow", recipeOverlay.transform);
                var rbwRt = rbWin.GetComponent<RectTransform>();
                rbwRt.anchorMin = new Vector2(0.5f, 0.5f);
                rbwRt.anchorMax = new Vector2(0.5f, 0.5f);
                rbwRt.sizeDelta = new Vector2(1240, 760);
                var rbwImg = rbWin.AddComponent<Image>();
                rbwImg.sprite = theme.WindowFrame;
                rbwImg.type = Image.Type.Sliced;
                rbwImg.color = ColObsidian;

                var rbHeader = CreateUIObject("Header", rbWin.transform);
                var rbhRt = rbHeader.GetComponent<RectTransform>();
                rbhRt.anchorMin = new Vector2(0, 1);
                rbhRt.anchorMax = new Vector2(1, 1);
                rbhRt.pivot = new Vector2(0.5f, 1);
                rbhRt.anchoredPosition = new Vector2(0, -16);
                rbhRt.sizeDelta = new Vector2(-36, 62);
                var rbhImg = rbHeader.AddComponent<Image>();
                rbhImg.sprite = theme.HeaderBanner;
                rbhImg.type = Image.Type.Sliced;

                var rbTitleGo = CreateUIObject("Title", rbHeader.transform);
                StretchFull(rbTitleGo, 28, 70, 4, 4);
                AddTMP(rbTitleGo, theme.Font, "CODEX OF FORGING RECIPES", 25, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                var closeRbBtn = CreateStyledButton("CloseRecipeBookButton", rbHeader.transform, theme, "X", ColBtnDanger, 18, ColIvory);
                var crbRt = closeRbBtn.GetComponent<RectTransform>();
                crbRt.anchorMin = new Vector2(1, 0.5f);
                crbRt.anchorMax = new Vector2(1, 0.5f);
                crbRt.pivot = new Vector2(1, 0.5f);
                crbRt.anchoredPosition = new Vector2(-14, 0);
                crbRt.sizeDelta = new Vector2(40, 40);

                var rbScroll = CreateGridScrollView("RecipeScroll", rbWin.transform, theme, new Vector2(540, 120), new Vector2(16, 14), new RectOffset(16, 16, 12, 16));
                var rbsRt = rbScroll.ScrollRect.GetComponent<RectTransform>();
                rbsRt.anchorMin = Vector2.zero;
                rbsRt.anchorMax = Vector2.one;
                rbsRt.offsetMin = new Vector2(22, 22);
                rbsRt.offsetMax = new Vector2(-22, -90);

                var rbSlotTpl = CreateRecipeBookSlotTemplate(rbWin.transform, theme);
                recipeOverlay.SetActive(false);

                var matPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MaterialSlotPrefabPath);
                var forgeUI = EnsureComponent<ForgeUI>(root);
                forgeUI.forgePanel = root;
                forgeUI.npcNameText = npcNameTmp;
                forgeUI.headerGoldText = headerGoldTmp;
                forgeUI.closeButton = closeBtn;

                forgeUI.detailPanel = panelDetail;
                forgeUI.panelContent = panelContent;
                forgeUI.weaponClassText = wClassTmp;
                forgeUI.forgeeLevelText = fLvlTmp;
                forgeUI.weaponDescText = wDescTmp;
                forgeUI.masteryProgressBar = mProgBar;
                forgeUI.masteryPercentText = mPctTmp;

                forgeUI.resultPreviewGroup = previewGrp;
                forgeUI.baseWeaponIcon = baseIconImg;
                forgeUI.baseEmptyFallback = baseEmptyObj;
                forgeUI.baseWeaponNameText = baseNameTmp;
                forgeUI.resultWeaponIcon = resIconImg;
                forgeUI.resultEmptyFallback = resEmptyObj;
                forgeUI.resultWeaponNameText = resNameTmp;

                forgeUI.recipeBookPanel = recipeOverlay;
                forgeUI.openRecipeBookButton = recipeBtn;
                forgeUI.closeRecipeBookButton = closeRbBtn;
                forgeUI.recipeBookContentParent = rbScroll.Content;
                forgeUI.recipeBookSlotPrefab = rbSlotTpl;

                forgeUI.statsText = statsTmp;
                forgeUI.materialsListParent = matScroll.Content;
                forgeUI.materialSlotPrefab = matPrefab;
                forgeUI.goldRequiredText = goldReqTmp;
                forgeUI.statusFeedbackText = fbTmp;
                forgeUI.forgeButton = forgeBtn;

                forgeUI.radialTreeObj = radialTree.transform;
                forgeUI.classNodesContainer = classNodesGo.transform;
                forgeUI.weaponTreesContainer = weaponTreesGo.transform;
                forgeUI.radialBackButton = radialBackBtn;
                forgeUI.detailsBackButton = detailsBackBtn;
                forgeUI.radialMasteryBar = radialMasteryBar;
                forgeUI.radialMasteryText = radialMasteryTmp;
                forgeUI.treeClassTitleText = treeTitleTmp;

                forgeUI.masteryOverviewContainer = overviewPanel.transform;
                forgeUI.masteryOverviewRowPrefab = rowTemplate;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, PanelForgePrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void BuildProgressionTree(Transform treeParent, ThemeSprites theme, List<BaseItemData> weapons)
        {
            var t1 = weapons.Where(w => w.itemTier <= 1).ToList();
            var t2 = weapons.Where(w => w.itemTier == 2).ToList();
            var t3 = weapons.Where(w => w.itemTier >= 3).ToList();

            var nodePositions = new Dictionary<BaseItemData, Vector2>();

            void AssignLane(List<BaseItemData> tierList, float xPos)
            {
                for (int i = 0; i < tierList.Count; i++)
                {
                    float yOffset = tierList.Count == 1 ? 0f : (i - (tierList.Count - 1) * 0.5f) * -235f;
                    nodePositions[tierList[i]] = new Vector2(xPos, yOffset);
                }
            }

            AssignLane(t1, -430f);
            AssignLane(t2, 0f);
            AssignLane(t3, 430f);

            foreach (var w in t2)
            {
                Vector2 p2 = nodePositions[w];
                foreach (var w1 in t1)
                    CreateUILine(treeParent, nodePositions[w1], p2, ColGoldDim, 3f);
            }
            foreach (var w3 in t3)
            {
                Vector2 p3 = nodePositions[w3];
                foreach (var w2 in t2)
                    CreateUILine(treeParent, nodePositions[w2], p3, ColGoldDim, 3f);
            }

            foreach (var kvp in nodePositions)
            {
                CreateForgeWeaponCard(treeParent, theme, kvp.Key, kvp.Value);
            }
        }

        private static void CreateUILine(Transform parent, Vector2 start, Vector2 end, Color color, float thickness)
        {
            var line = CreateUIObject("ConnectorLine", parent);
            var rt = line.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            Vector2 dir = end - start;
            rt.anchoredPosition = (start + end) * 0.5f;
            rt.sizeDelta = new Vector2(dir.magnitude, thickness);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            var img = line.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
        }

        private static void CreateForgeWeaponCard(Transform parent, ThemeSprites theme, BaseItemData weapon, Vector2 pos)
        {
            var card = CreateUIObject("Wpn_" + weapon.itemID, parent);
            var cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.pivot = new Vector2(0.5f, 0.5f);
            cRt.anchoredPosition = pos;
            cRt.sizeDelta = new Vector2(246, 206);

            var cardImg = card.AddComponent<Image>();
            cardImg.sprite = theme.SubPanel;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = new Color(0.125f, 0.115f, 0.155f, 0.98f);

            var btn = card.AddComponent<Button>();
            btn.targetGraphic = cardImg;
            ConfigureButtonColors(btn, Color.white, new Color(1.16f, 1.08f, 0.92f, 1f), new Color(0.8f, 0.76f, 0.72f, 1f));

            var tierPill = CreateUIObject("TierPill", card.transform);
            var tpRt = tierPill.GetComponent<RectTransform>();
            tpRt.anchorMin = new Vector2(0.5f, 1);
            tpRt.anchorMax = new Vector2(0.5f, 1);
            tpRt.pivot = new Vector2(0.5f, 1);
            tpRt.anchoredPosition = new Vector2(0, -8);
            tpRt.sizeDelta = new Vector2(96, 20);
            var tpImg = tierPill.AddComponent<Image>();
            tpImg.sprite = theme.BarTrack;
            tpImg.type = Image.Type.Sliced;
            tpImg.color = new Color(0.18f, 0.15f, 0.22f, 0.95f);
            tpImg.raycastTarget = false;
            var tpTxt = CreateUIObject("Label", tierPill.transform);
            StretchFull(tpTxt, 4, 4, 0, 0);
            string roman = weapon.itemTier >= 3 ? "TIER III" : (weapon.itemTier == 2 ? "TIER II" : "TIER I");
            AddTMP(tpTxt, theme.Font, roman, 11, ColGold, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;

            var frame = CreateUIObject("IconFrame", card.transform);
            var fRt = frame.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0.5f, 1);
            fRt.anchorMax = new Vector2(0.5f, 1);
            fRt.pivot = new Vector2(0.5f, 1);
            fRt.anchoredPosition = new Vector2(0, -32);
            fRt.sizeDelta = new Vector2(96, 96);
            var fImg = frame.AddComponent<Image>();
            fImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
            fImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;
            fImg.raycastTarget = false;

            var sock = CreateUIObject("SocketBG", frame.transform);
            StretchFull(sock, 6, 6, 6, 6);
            var sImg = sock.AddComponent<Image>();
            sImg.sprite = theme.SubPanel;
            sImg.type = Image.Type.Sliced;
            sImg.color = ColSlotSocket;
            sImg.raycastTarget = false;

            Sprite sp = LoadSpriteFromPath(weapon.iconPath);
            if (sp == null)
            {
                var emptyGo = CreateUIObject("EmptyRune", frame.transform);
                StretchFull(emptyGo, 16, 16, 16, 16);
                var erImg = emptyGo.AddComponent<Image>();
                erImg.sprite = theme.EmptyRune;
                erImg.preserveAspect = true;
                erImg.raycastTarget = false;
            }

            var iconGo = CreateUIObject("Icon", frame.transform);
            StretchFull(iconGo, 12, 12, 12, 12);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp;
            iconImg.color = sp != null ? Color.white : new Color(1, 1, 1, 0);
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            var lockGo = CreateUIObject("LockBadge", frame.transform);
            var lkRt = lockGo.GetComponent<RectTransform>();
            lkRt.anchorMin = new Vector2(1, 1);
            lkRt.anchorMax = new Vector2(1, 1);
            lkRt.pivot = new Vector2(1, 1);
            lkRt.anchoredPosition = new Vector2(-4, -4);
            lkRt.sizeDelta = new Vector2(44, 18);
            var lkImg = lockGo.AddComponent<Image>();
            lkImg.sprite = theme.Button;
            lkImg.type = Image.Type.Sliced;
            lkImg.color = ColBtnDanger;
            lkImg.raycastTarget = false;
            var lkTxt = CreateUIObject("Label", lockGo.transform);
            StretchFull(lkTxt, 2, 2, 0, 0);
            AddTMP(lkTxt, theme.Font, "LOCK", 10, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;
            lockGo.SetActive(false);

            var nameGo = CreateUIObject("Text", card.transform);
            var nRt = nameGo.GetComponent<RectTransform>();
            nRt.anchorMin = new Vector2(0, 0);
            nRt.anchorMax = new Vector2(1, 0);
            nRt.pivot = new Vector2(0.5f, 0);
            nRt.anchoredPosition = new Vector2(0, 34);
            nRt.sizeDelta = new Vector2(-18, 36);
            var nameTmp = AddTMP(nameGo, theme.Font, weapon.itemName, 15, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);
            nameTmp.textWrappingMode = TextWrappingModes.Normal;
            nameTmp.overflowMode = TextOverflowModes.Ellipsis;
            nameTmp.raycastTarget = false;

            var reqGo = CreateUIObject("ReqText", card.transform);
            var rqRt = reqGo.GetComponent<RectTransform>();
            rqRt.anchorMin = new Vector2(0, 0);
            rqRt.anchorMax = new Vector2(1, 0);
            rqRt.pivot = new Vector2(0.5f, 0);
            rqRt.anchoredPosition = new Vector2(0, 8);
            rqRt.sizeDelta = new Vector2(-18, 22);
            AddTMP(reqGo, theme.Font, "", 13, ColGold, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;

            var weaponNode = card.AddComponent<ForgeWeaponNode>();
            weaponNode.weaponData = weapon;
            weaponNode.nodeButton = btn;
            weaponNode.iconImage = iconImg;
        }

        private static GameObject CreateForgePreviewSocket(
            string name,
            Transform parent,
            ThemeSprites theme,
            Vector2 centerOffset,
            float size,
            out Image iconOut,
            out GameObject emptyOut)
        {
            var frame = CreateUIObject(name, parent);
            var rt = frame.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = centerOffset;
            rt.sizeDelta = new Vector2(size, size);
            var fImg = frame.AddComponent<Image>();
            fImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
            fImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;

            var sock = CreateUIObject("SocketBG", frame.transform);
            StretchFull(sock, 7, 7, 7, 7);
            var sImg = sock.AddComponent<Image>();
            sImg.sprite = theme.SubPanel;
            sImg.type = Image.Type.Sliced;
            sImg.color = ColSlotSocket;

            emptyOut = CreateUIObject("EmptyRune", frame.transform);
            StretchFull(emptyOut, 18, 18, 18, 18);
            var eImg = emptyOut.AddComponent<Image>();
            eImg.sprite = theme.EmptyRune;
            eImg.preserveAspect = true;
            emptyOut.SetActive(false);

            var iconGo = CreateUIObject("Icon", frame.transform);
            StretchFull(iconGo, 14, 14, 14, 14);
            iconOut = iconGo.AddComponent<Image>();
            iconOut.preserveAspect = true;
            return frame;
        }

        private static GameObject CreateRecipeBookSlotTemplate(Transform parent, ThemeSprites theme)
        {
            var card = CreateUIObject("RecipeBookSlotTemplate", parent);
            var rt = card.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(540, 120);
            var bg = card.AddComponent<Image>();
            bg.sprite = theme.SubPanel;
            bg.type = Image.Type.Sliced;
            bg.color = new Color(0.09f, 0.082f, 0.115f, 0.96f);

            var frame = CreateUIObject("IconFrame", card.transform);
            var fRt = frame.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0, 0.5f);
            fRt.anchorMax = new Vector2(0, 0.5f);
            fRt.pivot = new Vector2(0, 0.5f);
            fRt.anchoredPosition = new Vector2(14, 0);
            fRt.sizeDelta = new Vector2(88, 88);
            var fImg = frame.AddComponent<Image>();
            fImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
            fImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;

            var sock = CreateUIObject("SocketBG", frame.transform);
            StretchFull(sock, 6, 6, 6, 6);
            var sImg = sock.AddComponent<Image>();
            sImg.sprite = theme.SubPanel;
            sImg.type = Image.Type.Sliced;
            sImg.color = ColSlotSocket;

            var emptyGo = CreateUIObject("EmptyRune", frame.transform);
            StretchFull(emptyGo, 14, 14, 14, 14);
            var eImg = emptyGo.AddComponent<Image>();
            eImg.sprite = theme.EmptyRune;
            eImg.preserveAspect = true;
            emptyGo.SetActive(false);

            var iconGo = CreateUIObject("ResultWeaponIcon", frame.transform);
            StretchFull(iconGo, 10, 10, 10, 10);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;

            var nameGo = CreateUIObject("ResultWeaponName", card.transform);
            var nRt = nameGo.GetComponent<RectTransform>();
            nRt.anchorMin = new Vector2(0, 1);
            nRt.anchorMax = new Vector2(1, 1);
            nRt.offsetMin = new Vector2(116, -34);
            nRt.offsetMax = new Vector2(-14, -8);
            var nameTmp = AddTMP(nameGo, theme.Font, "Weapon", 17, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

            var clsGo = CreateUIObject("WeaponClass", card.transform);
            var cRt = clsGo.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0, 1);
            cRt.anchorMax = new Vector2(1, 1);
            cRt.offsetMin = new Vector2(116, -54);
            cRt.offsetMax = new Vector2(-14, -34);
            var clsTmp = AddTMP(clsGo, theme.Font, "Class", 13, ColParchment, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);

            var reqGo = CreateUIObject("Requirements", card.transform);
            var rRt = reqGo.GetComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero;
            rRt.anchorMax = Vector2.one;
            rRt.offsetMin = new Vector2(116, 8);
            rRt.offsetMax = new Vector2(-14, -56);
            var reqTmp = AddTMP(reqGo, theme.Font, "", 13, ColIvory, TextAlignmentOptions.TopLeft, FontStyles.Normal);
            reqTmp.textWrappingMode = TextWrappingModes.Normal;
            reqTmp.overflowMode = TextOverflowModes.Ellipsis;

            var slotUI = card.AddComponent<RecipeBookSlotUI>();
            slotUI.resultWeaponIcon = iconImg;
            slotUI.emptyIconFallback = emptyGo;
            slotUI.resultWeaponNameText = nameTmp;
            slotUI.weaponClassText = clsTmp;
            slotUI.requirementsText = reqTmp;

            card.SetActive(false);
            return card;
        }

        private static Sprite LoadSpriteFromPath(string iconPath)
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

        #endregion
    }
}
