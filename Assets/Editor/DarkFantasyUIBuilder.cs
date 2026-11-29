using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RProject.EditorTools
{
    [InitializeOnLoad]
    public static class DarkFantasyUIBuilder
    {
        private const string PrefKey = "RProject_DarkFantasyUI_Built_v1";
        private const string ThemeDir = "Assets/Art/UI_Theme";
        private const string LocScenePath = "Assets/Scenes/LocScene.unity";

        private const string ItemSlotPrefabPath = "Assets/Prefab/UI/ItemSlot.prefab";
        private const string ShopItemSlotPrefabPath = "Assets/Prefab/UI/ShopItemSlot.prefab";
        private const string ShopPanelPrefabPath = "Assets/Prefab/UI/ShopPanel.prefab";
        private const string InventoryPanelPrefabPath = "Assets/Prefab/UI/InventoryPanel.prefab";

        private const string SkillSlotPath = "Assets/Art/SkillSlot.png";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        // Dark Fantasy Forged Iron & Antique Gold Palette
        private static readonly Color ColVignette = new Color(0.03f, 0.025f, 0.04f, 0.80f);
        private static readonly Color ColObsidian = new Color(0.075f, 0.067f, 0.090f, 0.98f);
        private static readonly Color ColSubPanel = new Color(0.110f, 0.100f, 0.130f, 0.96f);
        private static readonly Color ColSlotSocket = new Color(0.060f, 0.055f, 0.075f, 0.95f);
        private static readonly Color ColGold = new Color(0.847f, 0.737f, 0.463f, 1f);        // #D8BC76
        private static readonly Color ColGoldDim = new Color(0.620f, 0.533f, 0.345f, 1f);     // #9E8858
        private static readonly Color ColIvory = new Color(0.929f, 0.902f, 0.839f, 1f);       // #EDE6D6
        private static readonly Color ColParchment = new Color(0.678f, 0.635f, 0.549f, 1f);   // #ADA28C
        private static readonly Color ColMuted = new Color(0.50f, 0.46f, 0.42f, 1f);
        private static readonly Color ColBtnPrimary = new Color(0.133f, 0.302f, 0.212f, 1f);  // #224D36
        private static readonly Color ColBtnSell = new Color(0.380f, 0.243f, 0.114f, 1f);     // #613E1D
        private static readonly Color ColBtnDanger = new Color(0.320f, 0.118f, 0.145f, 1f);   // #521E25
        private static readonly Color ColBtnNeutral = new Color(0.175f, 0.155f, 0.205f, 1f);  // #2D2734

        private static readonly Color ColBarHealth = new Color(0.66f, 0.15f, 0.19f, 1f);
        private static readonly Color ColBarMana = new Color(0.16f, 0.41f, 0.68f, 1f);
        private static readonly Color ColBarSanity = new Color(0.45f, 0.25f, 0.62f, 1f);
        private static readonly Color ColBarShield = new Color(0.34f, 0.58f, 0.66f, 1f);
        private static readonly Color ColBarMastery = new Color(0.69f, 0.55f, 0.25f, 1f);

        private struct ThemeSprites
        {
            public Sprite WindowFrame;
            public Sprite SubPanel;
            public Sprite HeaderBanner;
            public Sprite Button;
            public Sprite Divider;
            public Sprite BarTrack;
            public Sprite BarFill;
            public Sprite SelectionFrame;
            public Sprite EmptyRune;
            public Sprite SkillSlot;
            public TMP_FontAsset Font;
        }

        static DarkFantasyUIBuilder()
        {
            if (EditorPrefs.GetBool(PrefKey, false))
                return;

            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isUpdating)
                    return;

                if (EditorPrefs.GetBool(PrefKey, false))
                    return;

                EditorPrefs.SetBool(PrefKey, true);
                BuildAll(showDialog: false);
            };
        }

        [MenuItem("Tools/R-Project/Rebuild Shop & Inventory UI (LocScene)")]
        public static void RebuildFromMenu()
        {
            EditorPrefs.SetBool(PrefKey, true);
            BuildAll(showDialog: true);
        }

        public static void BuildAll(bool showDialog)
        {
            EnsureDirectories();
            GenerateThemeTextures();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var theme = LoadThemeSprites();
            if (theme.Font == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Missing TMP Font at: " + FontPath);
                return;
            }

            RebuildItemSlotPrefab(theme);
            RebuildShopItemSlotPrefab(theme);
            RebuildShopPanelPrefab(theme);
            RebuildInventoryPanelPrefab(theme);

            AssetDatabase.SaveAssets();
            ApplyToLocScene();

            Debug.Log("[DarkFantasyUIBuilder] Rebuilt Dark Fantasy Shop & Inventory UI and applied to LocScene.");
            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Dark Fantasy UI Rebuilt",
                    "Shop & Inventory prefabs and LocScene UI have been rebuilt cleanly.",
                    "OK");
            }
        }

        private static void EnsureDirectories()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art"))
                AssetDatabase.CreateFolder("Assets", "Art");
            if (!AssetDatabase.IsValidFolder(ThemeDir))
                AssetDatabase.CreateFolder("Assets/Art", "UI_Theme");
        }

        #region Procedural 9-Slice Sprites

        private static void GenerateThemeTextures()
        {
            CreateNineSlicePng($"{ThemeDir}/DF_WindowFrame.png", 128, 128, new Vector4(24, 24, 24, 24), DrawWindowFramePixel);
            CreateNineSlicePng($"{ThemeDir}/DF_SubPanel.png", 64, 64, new Vector4(14, 14, 14, 14), DrawSubPanelPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_HeaderBanner.png", 128, 48, new Vector4(20, 10, 20, 10), DrawHeaderBannerPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_Button.png", 64, 48, new Vector4(12, 12, 12, 12), DrawButtonPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_Divider.png", 128, 8, new Vector4(24, 0, 24, 0), DrawDividerPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_BarTrack.png", 32, 16, new Vector4(6, 4, 6, 4), DrawBarTrackPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_BarFill.png", 32, 16, new Vector4(4, 2, 4, 2), DrawBarFillPixel);
            CreateNineSlicePng($"{ThemeDir}/DF_SelectionFrame.png", 64, 64, new Vector4(12, 12, 12, 12), DrawSelectionFramePixel);
            CreateNineSlicePng($"{ThemeDir}/DF_EmptyRune.png", 64, 64, Vector4.zero, DrawEmptyRunePixel);
        }

        private delegate Color PixelSampler(int x, int y, int w, int h);

        private static void CreateNineSlicePng(string assetPath, int width, int height, Vector4 border, PixelSampler sampler)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[y * width + x] = sampler(x, y, width, height);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            string fullPath = Path.GetFullPath(assetPath);
            File.WriteAllBytes(fullPath, bytes);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = border;
                importer.spritePixelsPerUnit = 100f;
                importer.filterMode = FilterMode.Bilinear;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static Color DrawWindowFramePixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            int corner = CornerLInf(x, y, w, h);

            // Outer transparent bevel for crisp shadow edge
            if (d == 0) return new Color(0.02f, 0.015f, 0.025f, 0.90f);
            if (d == 1 || d == 2) return new Color(0.18f, 0.16f, 0.21f, 1f); // Forged iron outer rim

            // Ornate corner gold bracket plates
            if (corner <= 12 && (d <= 6 || corner == 12))
            {
                if (corner >= 10 || d == 3)
                    return new Color(0.86f, 0.75f, 0.47f, 1f);
                return new Color(0.32f, 0.27f, 0.20f, 1f);
            }

            // Gold filigree line inside outer bevel
            if (d == 3) return new Color(0.68f, 0.57f, 0.34f, 0.95f);
            if (d == 4) return new Color(0.05f, 0.045f, 0.06f, 1f);
            if (d == 5 || d == 6) return new Color(0.14f, 0.125f, 0.165f, 1f);
            if (d == 7) return new Color(0.45f, 0.38f, 0.24f, 0.75f);

            // Subtle vertical gradient obsidian fill (white-biased? Keep white-ish? No, window frame uses white tint or slight tint; keep base dark!)
            float v = (float)y / h;
            return Color.Lerp(new Color(0.84f, 0.82f, 0.88f, 0.98f), new Color(1f, 0.98f, 1f, 0.98f), v);
        }

        private static Color DrawSubPanelPixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            int corner = CornerLInf(x, y, w, h);

            if (d == 0) return new Color(0.04f, 0.035f, 0.05f, 0.95f);
            if (d == 1) return new Color(0.28f, 0.25f, 0.32f, 1f);
            if (corner <= 6 && d <= 2) return new Color(0.75f, 0.64f, 0.38f, 0.95f);
            if (d == 2) return new Color(0.48f, 0.40f, 0.24f, 0.65f);

            // White base inside so Image.color controls exact dark slate tint cleanly
            float v = (float)y / h;
            return Color.Lerp(new Color(0.88f, 0.87f, 0.92f, 1f), Color.white, v);
        }

        private static Color DrawHeaderBannerPixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            if (y == 0 || y == h - 1) return new Color(0.05f, 0.04f, 0.06f, 0.95f);
            if (y == 1 || y == h - 2) return new Color(0.78f, 0.66f, 0.38f, 0.95f);
            if (y == 3 || y == h - 4) return new Color(0.32f, 0.27f, 0.18f, 0.6f);
            if (d <= 2) return new Color(0.55f, 0.46f, 0.28f, 0.8f);

            float v = (float)y / h;
            return Color.Lerp(new Color(0.11f, 0.095f, 0.135f, 0.98f), new Color(0.20f, 0.175f, 0.23f, 0.98f), v);
        }

        private static Color DrawButtonPixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            int corner = CornerLInf(x, y, w, h);

            if (d == 0) return new Color(0.05f, 0.04f, 0.06f, 0.98f);
            if (d == 1) return new Color(0.74f, 0.64f, 0.40f, 0.95f);
            if (corner <= 5 && d <= 2) return new Color(0.92f, 0.82f, 0.55f, 1f);
            if (d == 2) return new Color(0.35f, 0.31f, 0.25f, 0.85f);

            // Metallic vertical sheen in white/grey so Image.color tints the button cleanly
            float v = (float)y / h;
            return Color.Lerp(new Color(0.76f, 0.75f, 0.80f, 1f), new Color(1.0f, 0.99f, 0.97f, 1f), v);
        }

        private static Color DrawDividerPixel(int x, int y, int w, int h)
        {
            float nx = Mathf.Abs((x / (float)(w - 1)) * 2f - 1f);
            float ny = Mathf.Abs((y / (float)(h - 1)) * 2f - 1f);
            float alpha = Mathf.Clamp01(1f - nx * 0.85f) * Mathf.Clamp01(1f - ny * 0.85f);

            // Center diamond highlight
            float distCenter = Mathf.Abs(x - w * 0.5f) + Mathf.Abs(y - h * 0.5f);
            if (distCenter <= 3.5f)
                return new Color(0.95f, 0.84f, 0.55f, 1f);

            return new Color(0.78f, 0.66f, 0.39f, alpha);
        }

        private static Color DrawBarTrackPixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            if (d == 0) return new Color(0.03f, 0.025f, 0.04f, 1f);
            if (d == 1) return new Color(0.30f, 0.27f, 0.34f, 1f);
            return new Color(0.08f, 0.07f, 0.10f, 0.98f);
        }

        private static Color DrawBarFillPixel(int x, int y, int w, int h)
        {
            float v = (float)y / Mathf.Max(1, h - 1);
            float shade = Mathf.Lerp(0.72f, 1.0f, Mathf.Sin(v * Mathf.PI * 0.65f + 0.25f));
            return new Color(shade, shade, shade, 1f);
        }

        private static Color DrawSelectionFramePixel(int x, int y, int w, int h)
        {
            int d = EdgeDistance(x, y, w, h);
            int corner = CornerLInf(x, y, w, h);

            if (d <= 2) return new Color(0.98f, 0.85f, 0.48f, 1f);
            if (d == 3) return new Color(0.78f, 0.60f, 0.25f, 0.65f);
            if (corner <= 10 && d <= 5) return new Color(1f, 0.90f, 0.56f, 0.92f);
            return new Color(0f, 0f, 0f, 0f);
        }

        private static Color DrawEmptyRunePixel(int x, int y, int w, int h)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f) / (w * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f) / (h * 0.5f);
            float diamond = dx + dy;
            float ring = Mathf.Sqrt(dx * dx + dy * dy);

            if (Mathf.Abs(diamond - 0.68f) < 0.05f || Mathf.Abs(diamond - 0.34f) < 0.045f)
                return new Color(0.78f, 0.66f, 0.39f, 0.36f);
            if (Mathf.Abs(ring - 0.52f) < 0.035f)
                return new Color(0.55f, 0.47f, 0.32f, 0.24f);
            if (diamond < 0.14f)
                return new Color(0.85f, 0.72f, 0.44f, 0.32f);
            return new Color(0f, 0f, 0f, 0f);
        }

        private static int EdgeDistance(int x, int y, int w, int h)
        {
            return Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
        }

        private static int CornerLInf(int x, int y, int w, int h)
        {
            int dx = Mathf.Min(x, w - 1 - x);
            int dy = Mathf.Min(y, h - 1 - y);
            return Mathf.Max(dx, dy);
        }

        private static ThemeSprites LoadThemeSprites()
        {
            var skillSprites = AssetDatabase.LoadAllAssetsAtPath(SkillSlotPath).OfType<Sprite>().ToArray();
            return new ThemeSprites
            {
                WindowFrame = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_WindowFrame.png"),
                SubPanel = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_SubPanel.png"),
                HeaderBanner = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_HeaderBanner.png"),
                Button = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_Button.png"),
                Divider = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_Divider.png"),
                BarTrack = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_BarTrack.png"),
                BarFill = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_BarFill.png"),
                SelectionFrame = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_SelectionFrame.png"),
                EmptyRune = AssetDatabase.LoadAssetAtPath<Sprite>($"{ThemeDir}/DF_EmptyRune.png"),
                SkillSlot = skillSprites.FirstOrDefault(),
                Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath)
            };
        }

        #endregion

        #region ItemSlot & ShopItemSlot Prefabs

        private static void RebuildItemSlotPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(ItemSlotPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + ItemSlotPrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                var rt = EnsureRectTransform(root);
                rt.sizeDelta = new Vector2(104, 104);

                var bg = EnsureComponent<Image>(root);
                bg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
                bg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;
                bg.color = Color.white;
                bg.raycastTarget = true;

                var btn = EnsureComponent<Button>(root);
                ConfigureButtonColors(btn, Color.white, new Color(1.08f, 1.02f, 0.88f, 1f), new Color(0.75f, 0.72f, 0.65f, 1f));
                btn.targetGraphic = bg;

                // Inner socket shade
                var socket = CreateUIObject("SocketBG", root.transform);
                StretchFull(socket, 7, 7, 7, 7);
                var socketImg = socket.AddComponent<Image>();
                socketImg.sprite = theme.SubPanel;
                socketImg.type = Image.Type.Sliced;
                socketImg.color = ColSlotSocket;
                socketImg.raycastTarget = false;

                // Subtle rune placeholder if item icon is missing in Resources
                var emptyGo = CreateUIObject("EmptyIconFallback", root.transform);
                StretchFull(emptyGo, 18, 18, 18, 18);
                var emptyImg = emptyGo.AddComponent<Image>();
                emptyImg.sprite = theme.EmptyRune;
                emptyImg.preserveAspect = true;
                emptyImg.raycastTarget = false;
                emptyGo.SetActive(false);

                // Icon
                var iconGo = CreateUIObject("Icon", root.transform);
                StretchFull(iconGo, 14, 14, 14, 14);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;

                // Selection highlight frame
                var selGo = CreateUIObject("SelectedHighlight", root.transform);
                StretchFull(selGo, -2, -2, -2, -2);
                var selImg = selGo.AddComponent<Image>();
                selImg.sprite = theme.SelectionFrame;
                selImg.type = Image.Type.Sliced;
                selImg.color = Color.white;
                selImg.raycastTarget = false;
                selGo.SetActive(false);

                // Top-left Mastery Tier Badge
                var masteryGo = CreateUIObject("MasteryText", root.transform);
                var masteryRt = masteryGo.GetComponent<RectTransform>();
                masteryRt.anchorMin = new Vector2(0, 1);
                masteryRt.anchorMax = new Vector2(0, 1);
                masteryRt.pivot = new Vector2(0, 1);
                masteryRt.anchoredPosition = new Vector2(8, -6);
                masteryRt.sizeDelta = new Vector2(46, 22);
                var masteryTmp = AddTMP(masteryGo, theme.Font, "", 14, ColGold, TextAlignmentOptions.TopLeft, FontStyles.Bold);
                masteryTmp.raycastTarget = false;

                // Top-right Equipped Badge
                var eqGo = CreateUIObject("EquippedBadge", root.transform);
                var eqRt = eqGo.GetComponent<RectTransform>();
                eqRt.anchorMin = new Vector2(1, 1);
                eqRt.anchorMax = new Vector2(1, 1);
                eqRt.pivot = new Vector2(1, 1);
                eqRt.anchoredPosition = new Vector2(-6, -6);
                eqRt.sizeDelta = new Vector2(22, 22);
                var eqBg = eqGo.AddComponent<Image>();
                eqBg.sprite = theme.Button;
                eqBg.type = Image.Type.Sliced;
                eqBg.color = new Color(0.14f, 0.45f, 0.28f, 0.96f);
                eqBg.raycastTarget = false;

                var eqTxtGo = CreateUIObject("Label", eqGo.transform);
                StretchFull(eqTxtGo, 0, 0, 0, 0);
                var eqTmp = AddTMP(eqTxtGo, theme.Font, "E", 13, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);
                eqTmp.raycastTarget = false;
                eqGo.SetActive(false);

                // Bottom-right Quantity Text
                var qtyGo = CreateUIObject("QtyText", root.transform);
                var qtyRt = qtyGo.GetComponent<RectTransform>();
                qtyRt.anchorMin = new Vector2(0, 0);
                qtyRt.anchorMax = new Vector2(1, 0);
                qtyRt.pivot = new Vector2(0.5f, 0);
                qtyRt.anchoredPosition = new Vector2(0, 6);
                qtyRt.sizeDelta = new Vector2(-14, 22);
                var qtyTmp = AddTMP(qtyGo, theme.Font, "", 14, ColIvory, TextAlignmentOptions.BottomRight, FontStyles.Bold);
                qtyTmp.raycastTarget = false;

                // Wire ItemSlotUI
                var slotUI = EnsureComponent<ItemSlotUI>(root);
                slotUI.icon = iconImg;
                slotUI.qtyText = qtyTmp;
                slotUI.masteryText = masteryTmp;
                slotUI.equippedBadge = eqGo;
                slotUI.selectedHighlight = selGo;
                slotUI.emptyIconFallback = emptyGo;
                slotUI.button = btn;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, ItemSlotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void RebuildShopItemSlotPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(ShopItemSlotPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + ShopItemSlotPrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                var rt = EnsureRectTransform(root);
                rt.sizeDelta = new Vector2(150, 178);

                var cardImg = EnsureComponent<Image>(root);
                cardImg.sprite = theme.SubPanel;
                cardImg.type = Image.Type.Sliced;
                cardImg.color = ColSubPanel;
                cardImg.raycastTarget = true;

                var btn = EnsureComponent<Button>(root);
                ConfigureButtonColors(btn, ColSubPanel, new Color(0.18f, 0.16f, 0.21f, 1f), new Color(0.09f, 0.08f, 0.11f, 1f));
                btn.targetGraphic = cardImg;

                // Socket frame centered at top
                var socketFrame = CreateUIObject("SlotFrame", root.transform);
                var frameRt = socketFrame.GetComponent<RectTransform>();
                frameRt.anchorMin = new Vector2(0.5f, 1f);
                frameRt.anchorMax = new Vector2(0.5f, 1f);
                frameRt.pivot = new Vector2(0.5f, 1f);
                frameRt.anchoredPosition = new Vector2(0, -10);
                frameRt.sizeDelta = new Vector2(96, 96);
                var frameImg = socketFrame.AddComponent<Image>();
                frameImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
                frameImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;
                frameImg.color = Color.white;
                frameImg.raycastTarget = false;

                var socketInner = CreateUIObject("SocketBG", socketFrame.transform);
                StretchFull(socketInner, 6, 6, 6, 6);
                var innerImg = socketInner.AddComponent<Image>();
                innerImg.sprite = theme.SubPanel;
                innerImg.type = Image.Type.Sliced;
                innerImg.color = ColSlotSocket;
                innerImg.raycastTarget = false;

                var emptyGo = CreateUIObject("EmptyIconFallback", socketFrame.transform);
                StretchFull(emptyGo, 16, 16, 16, 16);
                var emptyImg = emptyGo.AddComponent<Image>();
                emptyImg.sprite = theme.EmptyRune;
                emptyImg.preserveAspect = true;
                emptyImg.raycastTarget = false;
                emptyGo.SetActive(false);

                var iconGo = CreateUIObject("Icon", socketFrame.transform);
                StretchFull(iconGo, 12, 12, 12, 12);
                var iconImg = iconGo.AddComponent<Image>();
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;

                // Top-right Equipped Badge inside SlotFrame
                var eqGo = CreateUIObject("EquippedBadge", socketFrame.transform);
                var eqRt = eqGo.GetComponent<RectTransform>();
                eqRt.anchorMin = new Vector2(1, 1);
                eqRt.anchorMax = new Vector2(1, 1);
                eqRt.pivot = new Vector2(1, 1);
                eqRt.anchoredPosition = new Vector2(-4, -4);
                eqRt.sizeDelta = new Vector2(22, 22);
                var eqBg = eqGo.AddComponent<Image>();
                eqBg.sprite = theme.Button;
                eqBg.type = Image.Type.Sliced;
                eqBg.color = new Color(0.14f, 0.45f, 0.28f, 0.96f);
                eqBg.raycastTarget = false;
                var eqTxtGo = CreateUIObject("Label", eqGo.transform);
                StretchFull(eqTxtGo, 0, 0, 0, 0);
                AddTMP(eqTxtGo, theme.Font, "E", 12, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold).raycastTarget = false;
                eqGo.SetActive(false);

                // Top-left Owned Count Badge inside SlotFrame
                var ownGo = CreateUIObject("OwnedBadge", socketFrame.transform);
                var ownRt = ownGo.GetComponent<RectTransform>();
                ownRt.anchorMin = new Vector2(0, 1);
                ownRt.anchorMax = new Vector2(0, 1);
                ownRt.pivot = new Vector2(0, 1);
                ownRt.anchoredPosition = new Vector2(4, -4);
                ownRt.sizeDelta = new Vector2(32, 20);
                var ownBg = ownGo.AddComponent<Image>();
                ownBg.sprite = theme.BarTrack;
                ownBg.type = Image.Type.Sliced;
                ownBg.color = new Color(0.16f, 0.14f, 0.20f, 0.94f);
                ownBg.raycastTarget = false;
                var ownTxtGo = CreateUIObject("Count", ownGo.transform);
                StretchFull(ownTxtGo, 2, 2, 0, 0);
                var ownTmp = AddTMP(ownTxtGo, theme.Font, "x1", 11, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
                ownTmp.raycastTarget = false;
                ownGo.SetActive(false);

                // Card selection highlight border
                var selGo = CreateUIObject("SelectedHighlight", root.transform);
                StretchFull(selGo, -2, -2, -2, -2);
                var selImg = selGo.AddComponent<Image>();
                selImg.sprite = theme.SelectionFrame;
                selImg.type = Image.Type.Sliced;
                selImg.color = Color.white;
                selImg.raycastTarget = false;
                selGo.SetActive(false);

                // Item Name
                var nameGo = CreateUIObject("NameText", root.transform);
                var nameRt = nameGo.GetComponent<RectTransform>();
                nameRt.anchorMin = new Vector2(0, 0);
                nameRt.anchorMax = new Vector2(1, 0);
                nameRt.pivot = new Vector2(0.5f, 0);
                nameRt.anchoredPosition = new Vector2(0, 34);
                nameRt.sizeDelta = new Vector2(-14, 34);
                var nameTmp = AddTMP(nameGo, theme.Font, "Item", 14, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);
                nameTmp.textWrappingMode = TextWrappingModes.Normal;
                nameTmp.overflowMode = TextOverflowModes.Ellipsis;
                nameTmp.raycastTarget = false;

                // Price Bar at bottom
                var priceGo = CreateUIObject("PriceText", root.transform);
                var priceRt = priceGo.GetComponent<RectTransform>();
                priceRt.anchorMin = new Vector2(0, 0);
                priceRt.anchorMax = new Vector2(1, 0);
                priceRt.pivot = new Vector2(0.5f, 0);
                priceRt.anchoredPosition = new Vector2(0, 8);
                priceRt.sizeDelta = new Vector2(-14, 24);
                var priceTmp = AddTMP(priceGo, theme.Font, "0 G", 15, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
                priceTmp.raycastTarget = false;

                var slotUI = EnsureComponent<ShopItemSlotUI>(root);
                slotUI.icon = iconImg;
                slotUI.nameText = nameTmp;
                slotUI.priceText = priceTmp;
                slotUI.equippedBadge = eqGo;
                slotUI.ownedBadge = ownGo;
                slotUI.ownedCountText = ownTmp;
                slotUI.selectedHighlight = selGo;
                slotUI.emptyIconFallback = emptyGo;
                slotUI.button = btn;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, ShopItemSlotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        #endregion

        #region ShopPanel Prefab

        private static void RebuildShopPanelPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(ShopPanelPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + ShopPanelPrefabPath);
                return;
            }

            try
            {
                ClearChildren(root);
                var rootRt = EnsureRectTransform(root);
                StretchFull(root, 0, 0, 0, 0);

                // Modal dimmer backdrop
                var backdrop = EnsureComponent<Image>(root);
                backdrop.sprite = null;
                backdrop.color = ColVignette;
                backdrop.raycastTarget = true;

                // Main Window Frame (centered 1480 x 840)
                var window = CreateUIObject("WindowFrame", root.transform);
                var winRt = window.GetComponent<RectTransform>();
                winRt.anchorMin = new Vector2(0.5f, 0.5f);
                winRt.anchorMax = new Vector2(0.5f, 0.5f);
                winRt.pivot = new Vector2(0.5f, 0.5f);
                winRt.anchoredPosition = Vector2.zero;
                winRt.sizeDelta = new Vector2(1480, 840);
                var winImg = window.AddComponent<Image>();
                winImg.sprite = theme.WindowFrame;
                winImg.type = Image.Type.Sliced;
                winImg.color = ColObsidian;

                // Header Banner
                var header = CreateUIObject("HeaderBanner", window.transform);
                var headRt = header.GetComponent<RectTransform>();
                headRt.anchorMin = new Vector2(0, 1);
                headRt.anchorMax = new Vector2(1, 1);
                headRt.pivot = new Vector2(0.5f, 1);
                headRt.anchoredPosition = new Vector2(0, -16);
                headRt.sizeDelta = new Vector2(-36, 72);
                var headImg = header.AddComponent<Image>();
                headImg.sprite = theme.HeaderBanner;
                headImg.type = Image.Type.Sliced;
                headImg.color = Color.white;

                // Shop Title (Left)
                var titleGo = CreateUIObject("ShopName", header.transform);
                var titleRt = titleGo.GetComponent<RectTransform>();
                titleRt.anchorMin = new Vector2(0, 0);
                titleRt.anchorMax = new Vector2(0.28f, 1);
                titleRt.offsetMin = new Vector2(28, 4);
                titleRt.offsetMax = new Vector2(0, -4);
                var titleTmp = AddTMP(titleGo, theme.Font, "MERCHANT WARES", 28, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                // Mode Tabs (BUY WARES / SELL GEAR)
                var tabRow = CreateUIObject("ShopModeTabs", header.transform);
                var tabRt = tabRow.GetComponent<RectTransform>();
                tabRt.anchorMin = new Vector2(0.30f, 0.5f);
                tabRt.anchorMax = new Vector2(0.30f, 0.5f);
                tabRt.pivot = new Vector2(0, 0.5f);
                tabRt.anchoredPosition = Vector2.zero;
                tabRt.sizeDelta = new Vector2(360, 44);
                var tabLayout = tabRow.AddComponent<HorizontalLayoutGroup>();
                tabLayout.spacing = 10;
                tabLayout.childControlWidth = true;
                tabLayout.childControlHeight = true;
                tabLayout.childForceExpandWidth = true;
                tabLayout.childForceExpandHeight = true;

                var buyTabBtn = CreateStyledButton("BuyTabButton", tabRow.transform, theme, "BUY WARES", ColGoldDim, 16, ColIvory);
                var sellTabBtn = CreateStyledButton("SellTabButton", tabRow.transform, theme, "SELL GEAR", ColBtnNeutral, 16, ColIvory);

                // Gold Coin Badge (Right of header, before close X)
                var goldBadge = CreateUIObject("GoldBadge", header.transform);
                var goldBadgeRt = goldBadge.GetComponent<RectTransform>();
                goldBadgeRt.anchorMin = new Vector2(1, 0.5f);
                goldBadgeRt.anchorMax = new Vector2(1, 0.5f);
                goldBadgeRt.pivot = new Vector2(1, 0.5f);
                goldBadgeRt.anchoredPosition = new Vector2(-86, 0);
                goldBadgeRt.sizeDelta = new Vector2(230, 44);
                var goldBadgeImg = goldBadge.AddComponent<Image>();
                goldBadgeImg.sprite = theme.SubPanel;
                goldBadgeImg.type = Image.Type.Sliced;
                goldBadgeImg.color = new Color(0.16f, 0.13f, 0.09f, 0.98f);

                var goldTxtGo = CreateUIObject("GoldText", goldBadge.transform);
                StretchFull(goldTxtGo, 12, 12, 2, 2);
                var goldTmp = AddTMP(goldTxtGo, theme.Font, "0 Gold", 21, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                // Close Shop Button (X)
                var closeBtn = CreateStyledButton("CloseButton", header.transform, theme, "X", ColBtnDanger, 20, ColIvory);
                var closeRt = closeBtn.GetComponent<RectTransform>();
                closeRt.anchorMin = new Vector2(1, 0.5f);
                closeRt.anchorMax = new Vector2(1, 0.5f);
                closeRt.pivot = new Vector2(1, 0.5f);
                closeRt.anchoredPosition = new Vector2(-18, 0);
                closeRt.sizeDelta = new Vector2(46, 44);

                // Left Column: Wares Grid
                var leftCol = CreateUIObject("WaresPanel", window.transform);
                var leftRt = leftCol.GetComponent<RectTransform>();
                leftRt.anchorMin = new Vector2(0, 0);
                leftRt.anchorMax = new Vector2(0.58f, 1);
                leftRt.offsetMin = new Vector2(24, 24);
                leftRt.offsetMax = new Vector2(-10, -102);
                var leftImg = leftCol.AddComponent<Image>();
                leftImg.sprite = theme.SubPanel;
                leftImg.type = Image.Type.Sliced;
                leftImg.color = ColSubPanel;

                var leftHeader = CreateSectionTitle("WaresTitle", leftCol.transform, theme, "MERCHANT CATALOG");
                var leftHeadRt = leftHeader.GetComponent<RectTransform>();
                leftHeadRt.anchorMin = new Vector2(0, 1);
                leftHeadRt.anchorMax = new Vector2(1, 1);
                leftHeadRt.pivot = new Vector2(0.5f, 1);
                leftHeadRt.anchoredPosition = new Vector2(0, -10);
                leftHeadRt.sizeDelta = new Vector2(-24, 38);

                // Category Filter Bar
                var filterRow = CreateUIObject("FilterRow", leftCol.transform);
                var filterRt = filterRow.GetComponent<RectTransform>();
                filterRt.anchorMin = new Vector2(0, 1);
                filterRt.anchorMax = new Vector2(1, 1);
                filterRt.pivot = new Vector2(0.5f, 1);
                filterRt.anchoredPosition = new Vector2(0, -54);
                filterRt.sizeDelta = new Vector2(-32, 30);
                var filterLayout = filterRow.AddComponent<HorizontalLayoutGroup>();
                filterLayout.spacing = 8;
                filterLayout.childControlWidth = true;
                filterLayout.childControlHeight = true;
                filterLayout.childForceExpandWidth = true;
                filterLayout.childForceExpandHeight = true;

                var filterAllBtn = CreateStyledButton("FilterAll", filterRow.transform, theme, "ALL", ColGoldDim, 13, ColIvory);
                var filterWeapBtn = CreateStyledButton("FilterWeapons", filterRow.transform, theme, "WEAPONS", ColBtnNeutral, 13, ColIvory);
                var filterGearBtn = CreateStyledButton("FilterArmor", filterRow.transform, theme, "ARMOR & MISC", ColBtnNeutral, 13, ColIvory);

                var scrollResult = CreateGridScrollView("ItemList", leftCol.transform, theme, new Vector2(150, 178), new Vector2(16, 16), new RectOffset(16, 16, 10, 16));
                var scrollRt = scrollResult.ScrollRect.GetComponent<RectTransform>();
                scrollRt.anchorMin = Vector2.zero;
                scrollRt.anchorMax = Vector2.one;
                scrollRt.offsetMin = new Vector2(10, 12);
                scrollRt.offsetMax = new Vector2(-10, -90);

                // Right Column: Item Inspector
                var rightCol = CreateUIObject("InspectorPanel", window.transform);
                var rightRt = rightCol.GetComponent<RectTransform>();
                rightRt.anchorMin = new Vector2(0.58f, 0);
                rightRt.anchorMax = new Vector2(1, 1);
                rightRt.offsetMin = new Vector2(10, 24);
                rightRt.offsetMax = new Vector2(-24, -102);
                var rightImg = rightCol.AddComponent<Image>();
                rightImg.sprite = theme.SubPanel;
                rightImg.type = Image.Type.Sliced;
                rightImg.color = ColSubPanel;

                // Empty State Hint (sits behind ItemDetail)
                var emptyHint = CreateUIObject("EmptySelectionHint", rightCol.transform);
                StretchFull(emptyHint, 40, 40, 40, 40);
                var emptyTmp = AddTMP(
                    emptyHint,
                    theme.Font,
                    "SELECT AN ITEM\nTO INSPECT ITS\nATTRIBUTES & VALUE",
                    20,
                    ColMuted,
                    TextAlignmentOptions.Center,
                    FontStyles.Normal);

                // ItemDetail Panel (toggled on/off by ShopUI)
                var detailPanel = CreateUIObject("ItemDetail", rightCol.transform);
                StretchFull(detailPanel, 0, 0, 0, 0);
                var detailBg = detailPanel.AddComponent<Image>();
                detailBg.sprite = theme.SubPanel;
                detailBg.type = Image.Type.Sliced;
                detailBg.color = new Color(ColSubPanel.r, ColSubPanel.g, ColSubPanel.b, 1f);

                // Close Detail Button (top right of Inspector)
                var closeDetailBtn = CreateStyledButton("CloseDetailButton", detailPanel.transform, theme, "X", ColBtnNeutral, 16, ColParchment);
                var closeDetRt = closeDetailBtn.GetComponent<RectTransform>();
                closeDetRt.anchorMin = new Vector2(1, 1);
                closeDetRt.anchorMax = new Vector2(1, 1);
                closeDetRt.pivot = new Vector2(1, 1);
                closeDetRt.anchoredPosition = new Vector2(-14, -14);
                closeDetRt.sizeDelta = new Vector2(36, 36);

                // Large Framed Preview Icon
                var iconFrame = CreateUIObject("DetailIconFrame", detailPanel.transform);
                var iconFrameRt = iconFrame.GetComponent<RectTransform>();
                iconFrameRt.anchorMin = new Vector2(0.5f, 1);
                iconFrameRt.anchorMax = new Vector2(0.5f, 1);
                iconFrameRt.pivot = new Vector2(0.5f, 1);
                iconFrameRt.anchoredPosition = new Vector2(0, -24);
                iconFrameRt.sizeDelta = new Vector2(138, 138);
                var iconFrameImg = iconFrame.AddComponent<Image>();
                iconFrameImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
                iconFrameImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;
                iconFrameImg.color = Color.white;

                var iconSocket = CreateUIObject("Socket", iconFrame.transform);
                StretchFull(iconSocket, 8, 8, 8, 8);
                var iconSockImg = iconSocket.AddComponent<Image>();
                iconSockImg.sprite = theme.SubPanel;
                iconSockImg.type = Image.Type.Sliced;
                iconSockImg.color = ColSlotSocket;

                var iconLargeGo = CreateUIObject("IconLarge", iconFrame.transform);
                StretchFull(iconLargeGo, 16, 16, 16, 16);
                var iconLargeImg = iconLargeGo.AddComponent<Image>();
                iconLargeImg.preserveAspect = true;

                // Item Name
                var detNameGo = CreateUIObject("NameText", detailPanel.transform);
                var detNameRt = detNameGo.GetComponent<RectTransform>();
                detNameRt.anchorMin = new Vector2(0, 1);
                detNameRt.anchorMax = new Vector2(1, 1);
                detNameRt.pivot = new Vector2(0.5f, 1);
                detNameRt.anchoredPosition = new Vector2(0, -172);
                detNameRt.sizeDelta = new Vector2(-36, 40);
                var detNameTmp = AddTMP(detNameGo, theme.Font, "Item Name", 25, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                // Ornamental Divider
                var div1 = CreateDivider("DividerTop", detailPanel.transform, theme);
                var div1Rt = div1.GetComponent<RectTransform>();
                div1Rt.anchorMin = new Vector2(0.08f, 1);
                div1Rt.anchorMax = new Vector2(0.92f, 1);
                div1Rt.pivot = new Vector2(0.5f, 1);
                div1Rt.anchoredPosition = new Vector2(0, -216);
                div1Rt.sizeDelta = new Vector2(0, 6);

                // Description
                var detDescGo = CreateUIObject("DescText", detailPanel.transform);
                var detDescRt = detDescGo.GetComponent<RectTransform>();
                detDescRt.anchorMin = new Vector2(0, 1);
                detDescRt.anchorMax = new Vector2(1, 1);
                detDescRt.pivot = new Vector2(0.5f, 1);
                detDescRt.anchoredPosition = new Vector2(0, -230);
                detDescRt.sizeDelta = new Vector2(-44, 116);
                var detDescTmp = AddTMP(detDescGo, theme.Font, "Description", 17, ColParchment, TextAlignmentOptions.TopLeft, FontStyles.Normal);
                detDescTmp.textWrappingMode = TextWrappingModes.Normal;
                detDescTmp.overflowMode = TextOverflowModes.Ellipsis;

                // Stats Box
                var statsBox = CreateUIObject("StatsBox", detailPanel.transform);
                var statsBoxRt = statsBox.GetComponent<RectTransform>();
                statsBoxRt.anchorMin = new Vector2(0, 0);
                statsBoxRt.anchorMax = new Vector2(1, 1);
                statsBoxRt.offsetMin = new Vector2(22, 168);
                statsBoxRt.offsetMax = new Vector2(-22, -356);
                var statsBoxImg = statsBox.AddComponent<Image>();
                statsBoxImg.sprite = theme.SubPanel;
                statsBoxImg.type = Image.Type.Sliced;
                statsBoxImg.color = new Color(0.075f, 0.068f, 0.092f, 0.92f);

                var detStatsGo = CreateUIObject("StatsDetail", statsBox.transform);
                StretchFull(detStatsGo, 16, 16, 12, 12);
                var detStatsTmp = AddTMP(detStatsGo, theme.Font, "", 17, ColIvory, TextAlignmentOptions.TopLeft, FontStyles.Normal);
                detStatsTmp.textWrappingMode = TextWrappingModes.Normal;

                // Price Display Row
                var detPriceGo = CreateUIObject("PriceText", detailPanel.transform);
                var detPriceRt = detPriceGo.GetComponent<RectTransform>();
                detPriceRt.anchorMin = new Vector2(0, 0);
                detPriceRt.anchorMax = new Vector2(1, 0);
                detPriceRt.pivot = new Vector2(0.5f, 0);
                detPriceRt.anchoredPosition = new Vector2(0, 118);
                detPriceRt.sizeDelta = new Vector2(-44, 34);
                var detPriceTmp = AddTMP(detPriceGo, theme.Font, "0 Gold", 23, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                // Transaction Feedback Line
                var feedbackGo = CreateUIObject("StatusFeedback", detailPanel.transform);
                var fbRt = feedbackGo.GetComponent<RectTransform>();
                fbRt.anchorMin = new Vector2(0, 0);
                fbRt.anchorMax = new Vector2(1, 0);
                fbRt.pivot = new Vector2(0.5f, 0);
                fbRt.anchoredPosition = new Vector2(0, 86);
                fbRt.sizeDelta = new Vector2(-44, 26);
                var feedbackTmp = AddTMP(feedbackGo, theme.Font, "", 15, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);

                // Buy & Sell Buttons Row
                var buyBtn = CreateStyledButton("BuyButton", detailPanel.transform, theme, "BUY ITEM", ColBtnPrimary, 17, ColIvory);
                var buyRt = buyBtn.GetComponent<RectTransform>();
                buyRt.anchorMin = new Vector2(0.06f, 0);
                buyRt.anchorMax = new Vector2(0.48f, 0);
                buyRt.pivot = new Vector2(0.5f, 0);
                buyRt.anchoredPosition = new Vector2(0, 22);
                buyRt.sizeDelta = new Vector2(0, 52);

                var sellBtn = CreateStyledButton("SellButton", detailPanel.transform, theme, "SELL ITEM", ColBtnSell, 17, ColIvory);
                var sellRt = sellBtn.GetComponent<RectTransform>();
                sellRt.anchorMin = new Vector2(0.52f, 0);
                sellRt.anchorMax = new Vector2(0.94f, 0);
                sellRt.pivot = new Vector2(0.5f, 0);
                sellRt.anchoredPosition = new Vector2(0, 22);
                sellRt.sizeDelta = new Vector2(0, 52);

                detailPanel.SetActive(false);

                // Wire ShopUI
                var shopItemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ShopItemSlotPrefabPath);
                var shopUI = EnsureComponent<ShopUI>(root);
                shopUI.shopTitle = titleTmp;
                shopUI.goldText = goldTmp;
                shopUI.contentParent = scrollResult.Content;
                shopUI.shopItemSlotPrefab = shopItemPrefab;
                shopUI.detailPanel = detailPanel;
                shopUI.detailIcon = iconLargeImg;
                shopUI.detailName = detNameTmp;
                shopUI.detailDesc = detDescTmp;
                shopUI.detailPrice = detPriceTmp;
                shopUI.detailStats = detStatsTmp;
                shopUI.buyButton = buyBtn;
                shopUI.sellButton = sellBtn;
                shopUI.closeButton = closeBtn;
                shopUI.closeDetailButton = closeDetailBtn;
                shopUI.buyTabButton = buyTabBtn;
                shopUI.sellTabButton = sellTabBtn;
                shopUI.filterAllButton = filterAllBtn;
                shopUI.filterWeaponsButton = filterWeapBtn;
                shopUI.filterArmorButton = filterGearBtn;
                shopUI.statusFeedbackText = feedbackTmp;
                shopUI.emptyHintText = emptyTmp;
                var waresTitleChild = leftHeader.transform.Find("Text");
                shopUI.waresTitleText = waresTitleChild != null ? waresTitleChild.GetComponent<TMP_Text>() : null;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, ShopPanelPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        #endregion

        #region InventoryPanel Prefab

        private static void RebuildInventoryPanelPrefab(ThemeSprites theme)
        {
            var root = PrefabUtility.LoadPrefabContents(InventoryPanelPrefabPath);
            if (root == null)
            {
                Debug.LogError("[DarkFantasyUIBuilder] Cannot load " + InventoryPanelPrefabPath);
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

                // Main Window Frame (1720 x 900 centered cleanly inside 1920x1080 CanvasScaler)
                var window = CreateUIObject("WindowFrame", root.transform);
                var winRt = window.GetComponent<RectTransform>();
                winRt.anchorMin = new Vector2(0.5f, 0.5f);
                winRt.anchorMax = new Vector2(0.5f, 0.5f);
                winRt.pivot = new Vector2(0.5f, 0.5f);
                winRt.anchoredPosition = Vector2.zero;
                winRt.sizeDelta = new Vector2(1720, 900);
                var winImg = window.AddComponent<Image>();
                winImg.sprite = theme.WindowFrame;
                winImg.type = Image.Type.Sliced;
                winImg.color = ColObsidian;

                // Header Banner
                var header = CreateUIObject("HeaderBanner", window.transform);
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

                var titleGo = CreateUIObject("HeaderTitle", header.transform);
                StretchFull(titleGo, 28, 320, 4, 4);
                AddTMP(titleGo, theme.Font, "ADVENTURER ARMORY  &  INVENTORY", 28, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

                // Gold Badge in Inventory Header
                var invGoldBadge = CreateUIObject("HeaderGoldBadge", header.transform);
                var invGoldRt = invGoldBadge.GetComponent<RectTransform>();
                invGoldRt.anchorMin = new Vector2(1, 0.5f);
                invGoldRt.anchorMax = new Vector2(1, 0.5f);
                invGoldRt.pivot = new Vector2(1, 0.5f);
                invGoldRt.anchoredPosition = new Vector2(-78, 0);
                invGoldRt.sizeDelta = new Vector2(220, 42);
                var invGoldBg = invGoldBadge.AddComponent<Image>();
                invGoldBg.sprite = theme.SubPanel;
                invGoldBg.type = Image.Type.Sliced;
                invGoldBg.color = new Color(0.16f, 0.13f, 0.09f, 0.98f);
                var invGoldTxtGo = CreateUIObject("HeaderGoldText", invGoldBadge.transform);
                StretchFull(invGoldTxtGo, 10, 10, 2, 2);
                var invGoldTmp = AddTMP(invGoldTxtGo, theme.Font, "0 Gold", 20, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

                var closeInvBtn = CreateStyledButton("CloseInventoryButton", header.transform, theme, "X", ColBtnDanger, 20, ColIvory);
                var closeInvRt = closeInvBtn.GetComponent<RectTransform>();
                closeInvRt.anchorMin = new Vector2(1, 0.5f);
                closeInvRt.anchorMax = new Vector2(1, 0.5f);
                closeInvRt.pivot = new Vector2(1, 0.5f);
                closeInvRt.anchoredPosition = new Vector2(-16, 0);
                closeInvRt.sizeDelta = new Vector2(44, 42);

                // Body Area (Horizontal 3-column layout)
                var body = CreateUIObject("BodyContainer", window.transform);
                var bodyRt = body.GetComponent<RectTransform>();
                bodyRt.anchorMin = Vector2.zero;
                bodyRt.anchorMax = Vector2.one;
                bodyRt.offsetMin = new Vector2(24, 22);
                bodyRt.offsetMax = new Vector2(-24, -96);
                var bodyLayout = body.AddComponent<HorizontalLayoutGroup>();
                bodyLayout.spacing = 16;
                bodyLayout.childControlWidth = true;
                bodyLayout.childControlHeight = true;
                bodyLayout.childForceExpandWidth = false;
                bodyLayout.childForceExpandHeight = true;

                // === COLUMN 1: BACKPACK (Inventory List) ===
                var leftCol = CreateColumnPanel("IventoryListPanel", body.transform, theme, 540, 0.32f);
                var leftTitle = CreateSectionTitle("BackpackTitle", leftCol.transform, theme, "BACKPACK");
                AnchorTopStretch(leftTitle, -10, 38);

                var bagFilterRow = CreateUIObject("BagFilterRow", leftCol.transform);
                var bagFilterRt = bagFilterRow.GetComponent<RectTransform>();
                bagFilterRt.anchorMin = new Vector2(0, 1);
                bagFilterRt.anchorMax = new Vector2(1, 1);
                bagFilterRt.pivot = new Vector2(0.5f, 1);
                bagFilterRt.anchoredPosition = new Vector2(0, -54);
                bagFilterRt.sizeDelta = new Vector2(-28, 30);
                var bagFilterLayout = bagFilterRow.AddComponent<HorizontalLayoutGroup>();
                bagFilterLayout.spacing = 6;
                bagFilterLayout.childControlWidth = true;
                bagFilterLayout.childControlHeight = true;
                bagFilterLayout.childForceExpandWidth = true;
                bagFilterLayout.childForceExpandHeight = true;

                var bagAllBtn = CreateStyledButton("FilterAll", bagFilterRow.transform, theme, "ALL", ColGoldDim, 13, ColIvory);
                var bagWeapBtn = CreateStyledButton("FilterWeapons", bagFilterRow.transform, theme, "WEAPONS", ColBtnNeutral, 13, ColIvory);
                var bagGearBtn = CreateStyledButton("FilterGear", bagFilterRow.transform, theme, "GEAR", ColBtnNeutral, 13, ColIvory);
                var bagSortBtn = CreateStyledButton("SortButton", bagFilterRow.transform, theme, "SORT", ColBtnSell, 13, ColIvory);

                var invScroll = CreateGridScrollView("InventoryScroll", leftCol.transform, theme, new Vector2(104, 104), new Vector2(12, 12), new RectOffset(14, 14, 10, 14));
                var invScrollRt = invScroll.ScrollRect.GetComponent<RectTransform>();
                invScrollRt.anchorMin = Vector2.zero;
                invScrollRt.anchorMax = Vector2.one;
                invScrollRt.offsetMin = new Vector2(8, 12);
                invScrollRt.offsetMax = new Vector2(-8, -90);

                // === COLUMN 2: CHARACTER STATUS / ITEM INSPECTOR ===
                var centerCol = CreateColumnPanel("CenterColumn", body.transform, theme, 660, 0.40f);
                var statusPanel = BuildPlayerStatusSubPanel(centerCol.transform, theme);
                var detailPanel = BuildInventoryDetailSubPanel(
                    centerCol.transform,
                    theme,
                    out Image detIcon,
                    out TextMeshProUGUI detName,
                    out TextMeshProUGUI detDesc,
                    out TextMeshProUGUI detPrice,
                    out TextMeshProUGUI detQty,
                    out TextMeshProUGUI detStats,
                    out Slider detMasteryBar,
                    out TextMeshProUGUI detMasteryText,
                    out Button useBtn,
                    out Button closeDetBtn);

                // === COLUMN 3: EQUIPMENT PAPER-DOLL ===
                var rightCol = CreateColumnPanel("EquipmentPanel", body.transform, theme, 440, 0.28f);
                BuildEquipmentSubPanel(rightCol, theme);

                // Wire InventoryUI
                var itemSlotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ItemSlotPrefabPath);
                var invUI = EnsureComponent<InventoryUI>(root);
                invUI.itemSlotPrefab = itemSlotPrefab;
                invUI.contentParent = invScroll.Content;
                invUI.detailPanel = detailPanel;
                invUI.playerStatusPanel = statusPanel;
                invUI.detailIcon = detIcon;
                invUI.detailName = detName;
                invUI.detailDesc = detDesc;
                invUI.detailPrice = detPrice;
                invUI.detailQty = detQty;
                invUI.detailStats = detStats;
                invUI.detailMasteryBar = detMasteryBar;
                invUI.detailMasteryText = detMasteryText;
                invUI.useButton = useBtn;
                invUI.closeDetailButton = closeDetBtn;
                invUI.closeInventoryButton = closeInvBtn;
                invUI.headerGoldText = invGoldTmp;
                invUI.filterAllButton = bagAllBtn;
                invUI.filterWeaponsButton = bagWeapBtn;
                invUI.filterGearButton = bagGearBtn;
                invUI.sortButton = bagSortBtn;

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, InventoryPanelPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject BuildPlayerStatusSubPanel(Transform parent, ThemeSprites theme)
        {
            var panel = CreateUIObject("PlayerStatusPanel", parent);
            StretchFull(panel, 0, 0, 0, 0);

            var title = CreateSectionTitle("StatusTitle", panel.transform, theme, "CHARACTER ATTRIBUTES");
            AnchorTopStretch(title, -10, 38);

            // Scrollable status interior to prevent any clipping on any resolution
            var scroll = CreateVerticalScrollView("StatusScroll", panel.transform, theme, 8, new RectOffset(14, 14, 8, 12));
            var scrollRt = scroll.ScrollRect.GetComponent<RectTransform>();
            scrollRt.anchorMin = Vector2.zero;
            scrollRt.anchorMax = Vector2.one;
            scrollRt.offsetMin = new Vector2(8, 10);
            scrollRt.offsetMax = new Vector2(-8, -50);

            var c = scroll.Content;

            // --- Section: Vitals & Defense Bars ---
            CreateSubHeader(c, theme, "VITALS & PROTECTION");
            var hpBar = CreateLabeledStatusSlider(c, theme, "HEALTH", ColBarHealth, out TMP_Text curHpTxt);
            var mpBar = CreateLabeledStatusSlider(c, theme, "MANA", ColBarMana, out TMP_Text curMpTxt);
            var sanBar = CreateLabeledStatusSlider(c, theme, "SANITY", ColBarSanity, out TMP_Text curSanTxt);
            var shBar = CreateLabeledStatusSlider(c, theme, "SHIELD", ColBarShield, out TMP_Text curShTxt);

            // --- Section: Combat & Core Stats (2-column cards) ---
            CreateSubHeader(c, theme, "COMBAT & ECONOMY");
            var grid = CreateUIObject("StatsGrid", c);
            var gridLe = grid.AddComponent<LayoutElement>();
            gridLe.preferredHeight = 386;
            var glg = grid.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(288, 28);
            glg.spacing = new Vector2(12, 4);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;

            var maxHpTxt = CreateStatCell(grid.transform, theme, "Max Health");
            var hpRegenTxt = CreateStatCell(grid.transform, theme, "Health Regen");
            var maxMpTxt = CreateStatCell(grid.transform, theme, "Max Mana");
            var mpRegenTxt = CreateStatCell(grid.transform, theme, "Mana Regen");
            var maxSanTxt = CreateStatCell(grid.transform, theme, "Max Sanity");
            var maxShTxt = CreateStatCell(grid.transform, theme, "Max Shield");
            var shRegenTxt = CreateStatCell(grid.transform, theme, "Shield Regen");
            var shCdTxt = CreateStatCell(grid.transform, theme, "Shield CD");
            var physDmgTxt = CreateStatCell(grid.transform, theme, "Base Phys DMG");
            var physBonusTxt = CreateStatCell(grid.transform, theme, "Phys Bonus");
            var magDmgTxt = CreateStatCell(grid.transform, theme, "Base Magic DMG");
            var magBonusTxt = CreateStatCell(grid.transform, theme, "Magic Bonus");
            var physArmTxt = CreateStatCell(grid.transform, theme, "Physical Armor");
            var magArmTxt = CreateStatCell(grid.transform, theme, "Magic Armor");
            var critTxt = CreateStatCell(grid.transform, theme, "Crit Chance");
            var atkSpdTxt = CreateStatCell(grid.transform, theme, "Attack Speed");
            var moveSpdTxt = CreateStatCell(grid.transform, theme, "Move Speed");
            var baseSpdTxt = CreateStatCell(grid.transform, theme, "Base Speed");
            var dashCdTxt = CreateStatCell(grid.transform, theme, "Dash CD");
            var invincTxt = CreateStatCell(grid.transform, theme, "Invincible");
            var luckTxt = CreateStatCell(grid.transform, theme, "Luck");
            var goldTxt = CreateStatCell(grid.transform, theme, "Gold");
            var energyTxt = CreateStatCell(grid.transform, theme, "Energy");

            // --- Section: Weapon Masteries (All 9 including DualBlades) ---
            CreateSubHeader(c, theme, "WEAPON MASTERIES");
            var gsRow = CreateMasteryRow(c, theme, "Greatsword", out Slider gsSlider, out TMP_Text gsTxt);
            var katRow = CreateMasteryRow(c, theme, "Katana", out Slider katSlider, out TMP_Text katTxt);
            var whRow = CreateMasteryRow(c, theme, "Warhammer", out Slider whSlider, out TMP_Text whTxt);
            var gaRow = CreateMasteryRow(c, theme, "Greataxe", out Slider gaSlider, out TMP_Text gaTxt);
            var spRow = CreateMasteryRow(c, theme, "Spear", out Slider spSlider, out TMP_Text spTxt);
            var bowRow = CreateMasteryRow(c, theme, "Bow", out Slider bowSlider, out TMP_Text bowTxt);
            var stRow = CreateMasteryRow(c, theme, "Staff", out Slider stSlider, out TMP_Text stTxt);
            var orbRow = CreateMasteryRow(c, theme, "Orb", out Slider orbSlider, out TMP_Text orbTxt);
            var dbRow = CreateMasteryRow(c, theme, "Dual Blades", out Slider dbSlider, out TMP_Text dbTxt);

            // Wire PlayerStatusUI
            var statusUI = panel.AddComponent<PlayerStatusUI>();
            statusUI.maxHealthText = maxHpTxt;
            statusUI.currentHealthText = curHpTxt;
            statusUI.healthRegenText = hpRegenTxt;
            statusUI.maxManaText = maxMpTxt;
            statusUI.currentManaText = curMpTxt;
            statusUI.manaRegenText = mpRegenTxt;
            statusUI.healthSlider = hpBar;
            statusUI.manaSlider = mpBar;
            statusUI.sanitySlider = sanBar;
            statusUI.basePhysicalDamageText = physDmgTxt;
            statusUI.physicalDamageBonusText = physBonusTxt;
            statusUI.baseMagicDamageText = magDmgTxt;
            statusUI.magicDamageBonusText = magBonusTxt;
            statusUI.physicalArmorText = physArmTxt;
            statusUI.magicArmorText = magArmTxt;
            statusUI.shieldText = curShTxt;
            statusUI.maxShieldText = maxShTxt;
            statusUI.shieldRegenText = shRegenTxt;
            statusUI.shieldCooldownText = shCdTxt;
            statusUI.shieldSlider = shBar;
            statusUI.baseSpeedText = baseSpdTxt;
            statusUI.movementSpeedText = moveSpdTxt;
            statusUI.attackSpeedText = atkSpdTxt;
            statusUI.critChanceText = critTxt;
            statusUI.dashCooldownText = dashCdTxt;
            statusUI.isInvincibleText = invincTxt;
            statusUI.goldText = goldTxt;
            statusUI.energyCubesText = energyTxt;
            statusUI.currentSanityText = curSanTxt;
            statusUI.maxSanityText = maxSanTxt;
            statusUI.luckText = luckTxt;

            statusUI.greatswordMasteryText = gsTxt;
            statusUI.katanaMasteryText = katTxt;
            statusUI.warhammerMasteryText = whTxt;
            statusUI.greataxeMasteryText = gaTxt;
            statusUI.spearMasteryText = spTxt;
            statusUI.bowMasteryText = bowTxt;
            statusUI.staffMasteryText = stTxt;
            statusUI.orbMasteryText = orbTxt;
            statusUI.dualBladesMasteryText = dbTxt;

            statusUI.greatswordSlider = gsSlider;
            statusUI.katanaSlider = katSlider;
            statusUI.warhammerSlider = whSlider;
            statusUI.greataxeSlider = gaSlider;
            statusUI.spearSlider = spSlider;
            statusUI.bowSlider = bowSlider;
            statusUI.staffSlider = stSlider;
            statusUI.orbSlider = orbSlider;
            statusUI.dualBladesSlider = dbSlider;

            return panel;
        }

        private static GameObject BuildInventoryDetailSubPanel(
            Transform parent,
            ThemeSprites theme,
            out Image detailIcon,
            out TextMeshProUGUI detailName,
            out TextMeshProUGUI detailDesc,
            out TextMeshProUGUI detailPrice,
            out TextMeshProUGUI detailQty,
            out TextMeshProUGUI detailStats,
            out Slider detailMasteryBar,
            out TextMeshProUGUI detailMasteryText,
            out Button useButton,
            out Button closeDetailButton)
        {
            var panel = CreateUIObject("InventoryDetailPanel", parent);
            StretchFull(panel, 0, 0, 0, 0);

            var title = CreateSectionTitle("DetailHeader", panel.transform, theme, "ITEM INSPECTOR");
            AnchorTopStretch(title, -10, 38);

            // Top Right Back Button
            closeDetailButton = CreateStyledButton("ClossDetail", panel.transform, theme, "BACK", ColBtnNeutral, 15, ColParchment);
            var backRt = closeDetailButton.GetComponent<RectTransform>();
            backRt.anchorMin = new Vector2(1, 1);
            backRt.anchorMax = new Vector2(1, 1);
            backRt.pivot = new Vector2(1, 1);
            backRt.anchoredPosition = new Vector2(-14, -12);
            backRt.sizeDelta = new Vector2(88, 34);

            // Item Icon Frame
            var iconFrame = CreateUIObject("IconFrame", panel.transform);
            var iconFrameRt = iconFrame.GetComponent<RectTransform>();
            iconFrameRt.anchorMin = new Vector2(0.5f, 1);
            iconFrameRt.anchorMax = new Vector2(0.5f, 1);
            iconFrameRt.pivot = new Vector2(0.5f, 1);
            iconFrameRt.anchoredPosition = new Vector2(0, -64);
            iconFrameRt.sizeDelta = new Vector2(132, 132);
            var frameImg = iconFrame.AddComponent<Image>();
            frameImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
            frameImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;

            var socket = CreateUIObject("Socket", iconFrame.transform);
            StretchFull(socket, 8, 8, 8, 8);
            var sockImg = socket.AddComponent<Image>();
            sockImg.sprite = theme.SubPanel;
            sockImg.type = Image.Type.Sliced;
            sockImg.color = ColSlotSocket;

            var iconGo = CreateUIObject("ItemIcon", iconFrame.transform);
            StretchFull(iconGo, 16, 16, 16, 16);
            detailIcon = iconGo.AddComponent<Image>();
            detailIcon.preserveAspect = true;

            // Name
            var nameGo = CreateUIObject("IconName", panel.transform);
            var nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0, 1);
            nameRt.anchorMax = new Vector2(1, 1);
            nameRt.pivot = new Vector2(0.5f, 1);
            nameRt.anchoredPosition = new Vector2(0, -206);
            nameRt.sizeDelta = new Vector2(-36, 38);
            detailName = AddTMP(nameGo, theme.Font, "Item Name", 25, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

            // Price & Qty Pill Row
            var metaRow = CreateUIObject("MetaRow", panel.transform);
            var metaRt = metaRow.GetComponent<RectTransform>();
            metaRt.anchorMin = new Vector2(0, 1);
            metaRt.anchorMax = new Vector2(1, 1);
            metaRt.pivot = new Vector2(0.5f, 1);
            metaRt.anchoredPosition = new Vector2(0, -246);
            metaRt.sizeDelta = new Vector2(-48, 30);

            var priceGo = CreateUIObject("ItemPrice", metaRow.transform);
            var priceRt = priceGo.GetComponent<RectTransform>();
            priceRt.anchorMin = new Vector2(0, 0);
            priceRt.anchorMax = new Vector2(0.6f, 1);
            priceRt.offsetMin = Vector2.zero;
            priceRt.offsetMax = Vector2.zero;
            detailPrice = AddTMP(priceGo, theme.Font, "0 Gold", 17, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

            var qtyGo = CreateUIObject("QtyText", metaRow.transform);
            var qtyRt = qtyGo.GetComponent<RectTransform>();
            qtyRt.anchorMin = new Vector2(0.6f, 0);
            qtyRt.anchorMax = new Vector2(1, 1);
            qtyRt.offsetMin = Vector2.zero;
            qtyRt.offsetMax = Vector2.zero;
            detailQty = AddTMP(qtyGo, theme.Font, "x1", 17, ColIvory, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

            // Description
            var descGo = CreateUIObject("ItemDesc", panel.transform);
            var descRt = descGo.GetComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0, 1);
            descRt.anchorMax = new Vector2(1, 1);
            descRt.pivot = new Vector2(0.5f, 1);
            descRt.anchoredPosition = new Vector2(0, -278);
            descRt.sizeDelta = new Vector2(-48, 132);
            detailDesc = AddTMP(descGo, theme.Font, "Description", 16, ColParchment, TextAlignmentOptions.TopLeft, FontStyles.Normal);
            detailDesc.textWrappingMode = TextWrappingModes.Normal;
            detailDesc.overflowMode = TextOverflowModes.Ellipsis;

            // Stats Card
            var statsCard = CreateUIObject("StatsCard", panel.transform);
            var statsRt = statsCard.GetComponent<RectTransform>();
            statsRt.anchorMin = Vector2.zero;
            statsRt.anchorMax = Vector2.one;
            statsRt.offsetMin = new Vector2(22, 134);
            statsRt.offsetMax = new Vector2(-22, -418);
            var statsImg = statsCard.AddComponent<Image>();
            statsImg.sprite = theme.SubPanel;
            statsImg.type = Image.Type.Sliced;
            statsImg.color = new Color(0.075f, 0.068f, 0.092f, 0.92f);

            var statsTxtGo = CreateUIObject("StatsText", statsCard.transform);
            StretchFull(statsTxtGo, 16, 16, 12, 12);
            detailStats = AddTMP(statsTxtGo, theme.Font, "", 17, ColIvory, TextAlignmentOptions.TopLeft, FontStyles.Normal);
            detailStats.textWrappingMode = TextWrappingModes.Normal;

            // Hidden/Optional Detail Mastery Row (managed dynamically by InventoryUI)
            var masteryHolder = CreateUIObject("MasteryHolder", panel.transform);
            var mRt = masteryHolder.GetComponent<RectTransform>();
            mRt.anchorMin = new Vector2(0, 0);
            mRt.anchorMax = new Vector2(1, 0);
            mRt.pivot = new Vector2(0.5f, 0);
            mRt.anchoredPosition = new Vector2(0, 92);
            mRt.sizeDelta = new Vector2(-48, 28);

            detailMasteryBar = CreateStyledSlider("DetailMasteryBar", masteryHolder.transform, theme, ColBarMastery);
            var mbRt = detailMasteryBar.GetComponent<RectTransform>();
            mbRt.anchorMin = new Vector2(0, 0.5f);
            mbRt.anchorMax = new Vector2(0.68f, 0.5f);
            mbRt.pivot = new Vector2(0, 0.5f);
            mbRt.anchoredPosition = Vector2.zero;
            mbRt.sizeDelta = new Vector2(0, 14);

            var mTxtGo = CreateUIObject("DetailMasteryText", masteryHolder.transform);
            var mTxtRt = mTxtGo.GetComponent<RectTransform>();
            mTxtRt.anchorMin = new Vector2(0.70f, 0);
            mTxtRt.anchorMax = new Vector2(1, 1);
            mTxtRt.offsetMin = Vector2.zero;
            mTxtRt.offsetMax = Vector2.zero;
            detailMasteryText = AddTMP(mTxtGo, theme.Font, "", 14, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

            // Use / Equip Button
            useButton = CreateStyledButton("UseButton", panel.transform, theme, "EQUIP / USE", ColBtnPrimary, 19, ColIvory);
            var useRt = useButton.GetComponent<RectTransform>();
            useRt.anchorMin = new Vector2(0.15f, 0);
            useRt.anchorMax = new Vector2(0.85f, 0);
            useRt.pivot = new Vector2(0.5f, 0);
            useRt.anchoredPosition = new Vector2(0, 24);
            useRt.sizeDelta = new Vector2(0, 54);

            panel.SetActive(false);
            return panel;
        }

        private static void BuildEquipmentSubPanel(GameObject rightCol, ThemeSprites theme)
        {
            var title = CreateSectionTitle("EquipmentTitle", rightCol.transform, theme, "EQUIPMENT");
            AnchorTopStretch(title, -10, 38);

            // Paper-doll silhouette canvas inside EquipmentPanel
            var paperDoll = CreateUIObject("PaperDollArea", rightCol.transform);
            var pdRt = paperDoll.GetComponent<RectTransform>();
            pdRt.anchorMin = Vector2.zero;
            pdRt.anchorMax = Vector2.one;
            pdRt.offsetMin = new Vector2(12, 54);
            pdRt.offsetMax = new Vector2(-12, -56);

            // Faint center connecting cross / silhouette line
            var vertSpine = CreateUIObject("SpineLine", paperDoll.transform);
            var vsRt = vertSpine.GetComponent<RectTransform>();
            vsRt.anchorMin = new Vector2(0.5f, 0.12f);
            vsRt.anchorMax = new Vector2(0.5f, 0.88f);
            vsRt.sizeDelta = new Vector2(3, 0);
            var vsImg = vertSpine.AddComponent<Image>();
            vsImg.color = new Color(0.62f, 0.53f, 0.34f, 0.25f);

            var horizSpine = CreateUIObject("ArmLine", paperDoll.transform);
            var hsRt = horizSpine.GetComponent<RectTransform>();
            hsRt.anchorMin = new Vector2(0.18f, 0.57f);
            hsRt.anchorMax = new Vector2(0.82f, 0.57f);
            hsRt.sizeDelta = new Vector2(0, 3);
            var hsImg = horizSpine.AddComponent<Image>();
            hsImg.color = new Color(0.62f, 0.53f, 0.34f, 0.25f);

            // 7 Paper-doll equipment slots cleanly positioned
            var slots = new List<EquipSlotMap>
            {
                CreateEquipSlot("Helmet",    paperDoll.transform, theme, "HELMET",     new Vector2(0, 250),    EquipmentType.Helmet,     EquipSlot.None),
                CreateEquipSlot("Chest_Amor",paperDoll.transform, theme, "CHEST",      new Vector2(0, 92),     EquipmentType.ChestArmor, EquipSlot.None),
                CreateEquipSlot("Weapon_1",  paperDoll.transform, theme, "MAIN HAND",  new Vector2(-134, 92),  EquipmentType.Weapon,     EquipSlot.MainHand),
                CreateEquipSlot("Weapon_2",  paperDoll.transform, theme, "OFF HAND",   new Vector2(134, 92),   EquipmentType.Weapon,     EquipSlot.OffHand),
                CreateEquipSlot("Leg_Amor",  paperDoll.transform, theme, "LEGS",       new Vector2(0, -68),    EquipmentType.LegArmor,   EquipSlot.None),
                CreateEquipSlot("Jewelry",   paperDoll.transform, theme, "RELIC",      new Vector2(134, -68),  EquipmentType.Jewelry,    EquipSlot.None),
                CreateEquipSlot("Shoes",     paperDoll.transform, theme, "BOOTS",      new Vector2(0, -228),   EquipmentType.Shoes,      EquipSlot.None),
            };

            var equipMgr = rightCol.AddComponent<EquipmentManagerUI>();
            equipMgr.equipmentSlots = slots;

            // Helpful interaction hint at bottom
            var hintGo = CreateUIObject("EquipHint", rightCol.transform);
            var hintRt = hintGo.GetComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0, 0);
            hintRt.anchorMax = new Vector2(1, 0);
            hintRt.pivot = new Vector2(0.5f, 0);
            hintRt.anchoredPosition = new Vector2(0, 12);
            hintRt.sizeDelta = new Vector2(-24, 34);
            AddTMP(hintGo, theme.Font, "Drag gear onto slots or click to unequip", 14, ColMuted, TextAlignmentOptions.Center, FontStyles.Italic);
        }

        private static EquipSlotMap CreateEquipSlot(
            string name,
            Transform parent,
            ThemeSprites theme,
            string labelText,
            Vector2 anchoredPos,
            EquipmentType type,
            EquipSlot specificSlot)
        {
            var container = CreateUIObject(name, parent);
            var cRt = container.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.pivot = new Vector2(0.5f, 0.5f);
            cRt.anchoredPosition = anchoredPos;
            cRt.sizeDelta = new Vector2(106, 130);

            // Socket frame button (104x104 at top)
            var socketBtnGo = CreateUIObject("SlotSocket", container.transform);
            var sbRt = socketBtnGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(0.5f, 1f);
            sbRt.anchorMax = new Vector2(0.5f, 1f);
            sbRt.pivot = new Vector2(0.5f, 1f);
            sbRt.anchoredPosition = Vector2.zero;
            sbRt.sizeDelta = new Vector2(104, 104);

            var frameImg = socketBtnGo.AddComponent<Image>();
            frameImg.sprite = theme.SkillSlot != null ? theme.SkillSlot : theme.SubPanel;
            frameImg.type = theme.SkillSlot != null ? Image.Type.Simple : Image.Type.Sliced;
            frameImg.color = Color.white;
            frameImg.raycastTarget = true;

            var btn = socketBtnGo.AddComponent<Button>();
            ConfigureButtonColors(btn, Color.white, new Color(1.08f, 1.02f, 0.88f, 1f), new Color(0.75f, 0.72f, 0.65f, 1f));
            btn.targetGraphic = frameImg;

            var innerSocket = CreateUIObject("SocketBG", socketBtnGo.transform);
            StretchFull(innerSocket, 7, 7, 7, 7);
            var sockImg = innerSocket.AddComponent<Image>();
            sockImg.sprite = theme.SubPanel;
            sockImg.type = Image.Type.Sliced;
            sockImg.color = ColSlotSocket;
            sockImg.raycastTarget = false;

            var iconGo = CreateUIObject("Icon", socketBtnGo.transform);
            StretchFull(iconGo, 14, 14, 14, 14);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.enabled = true;
            iconImg.color = new Color(1, 1, 1, 0);
            iconImg.raycastTarget = false;

            var labelGo = CreateUIObject("SlotLabel", container.transform);
            var lblRt = labelGo.GetComponent<RectTransform>();
            lblRt.anchorMin = new Vector2(0, 0);
            lblRt.anchorMax = new Vector2(1, 0);
            lblRt.pivot = new Vector2(0.5f, 0);
            lblRt.anchoredPosition = new Vector2(0, 0);
            lblRt.sizeDelta = new Vector2(16, 24);
            AddTMP(labelGo, theme.Font, labelText, 12, ColParchment, TextAlignmentOptions.Center, FontStyles.Bold);

            return new EquipSlotMap
            {
                type = type,
                specificSlot = specificSlot,
                iconImage = iconImg,
                slotButton = btn
            };
        }

        #endregion

        #region LocScene Wiring

        private static void ApplyToLocScene()
        {
            var activeScene = SceneManager.GetActiveScene();
            bool needOpen = activeScene.path != LocScenePath;
            Scene locScene = needOpen
                ? EditorSceneManager.OpenScene(LocScenePath, OpenSceneMode.Single)
                : activeScene;

            if (!locScene.IsValid())
            {
                Debug.LogWarning("[DarkFantasyUIBuilder] Could not open LocScene at " + LocScenePath);
                return;
            }

            GameObject canvasGo = GameObject.Find("Inventory_and_shop");
            if (canvasGo == null)
            {
                // Fallback search even if inactive
                foreach (var rootGo in locScene.GetRootGameObjects())
                {
                    if (rootGo.name == "Inventory_and_shop")
                    {
                        canvasGo = rootGo;
                        break;
                    }
                }
            }

            if (canvasGo != null)
            {
                var scaler = canvasGo.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920, 1080);
                    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    scaler.matchWidthOrHeight = 0.5f;
                    EditorUtility.SetDirty(scaler);
                }

                Transform shopTf = canvasGo.transform.Find("ShopPanel");
                if (shopTf != null)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(shopTf.gameObject))
                        PrefabUtility.RevertPrefabInstance(shopTf.gameObject, InteractionMode.AutomatedAction);
                    shopTf.gameObject.SetActive(false); // Hidden in edit mode so InventoryPanel can be inspected cleanly
                    EditorUtility.SetDirty(shopTf.gameObject);
                }

                Transform invTf = canvasGo.transform.Find("InventoryPanel");
                if (invTf != null)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(invTf.gameObject))
                        PrefabUtility.RevertPrefabInstance(invTf.gameObject, InteractionMode.AutomatedAction);
                    invTf.gameObject.SetActive(true); // Awake() hides it on Play; visible in Scene view for inspection
                    EditorUtility.SetDirty(invTf.gameObject);
                }
            }
            else
            {
                Debug.LogWarning("[DarkFantasyUIBuilder] Canvas 'Inventory_and_shop' not found in LocScene.");
            }

            EditorSceneManager.MarkSceneDirty(locScene);
            EditorSceneManager.SaveScene(locScene);
        }

        #endregion

        #region UI Primitive Helpers

        private struct ScrollResult
        {
            public ScrollRect ScrollRect;
            public RectTransform Content;
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static RectTransform EnsureRectTransform(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            return rt;
        }

        private static T EnsureComponent<T>(GameObject go) where T : Component
        {
            var comp = go.GetComponent<T>();
            if (comp == null) comp = go.AddComponent<T>();
            return comp;
        }

        private static void ClearChildren(GameObject parent)
        {
            for (int i = parent.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(parent.transform.GetChild(i).gameObject);
        }

        private static void StretchFull(GameObject go, float left, float right, float bottom, float top)
        {
            var rt = EnsureRectTransform(go);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void AnchorTopStretch(GameObject go, float yPos, float height)
        {
            var rt = EnsureRectTransform(go);
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, yPos);
            rt.sizeDelta = new Vector2(-24, height);
        }

        private static TextMeshProUGUI AddTMP(
            GameObject go,
            TMP_FontAsset font,
            string text,
            float size,
            Color color,
            TextAlignmentOptions align,
            FontStyles style)
        {
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = style;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            return tmp;
        }

        private static GameObject CreateColumnPanel(string name, Transform parent, ThemeSprites theme, float prefWidth, float flexWidth)
        {
            var col = CreateUIObject(name, parent);
            var le = col.AddComponent<LayoutElement>();
            le.preferredWidth = prefWidth;
            le.flexibleWidth = flexWidth;
            var img = col.AddComponent<Image>();
            img.sprite = theme.SubPanel;
            img.type = Image.Type.Sliced;
            img.color = ColSubPanel;
            return col;
        }

        private static GameObject CreateSectionTitle(string name, Transform parent, ThemeSprites theme, string titleText)
        {
            var container = CreateUIObject(name, parent);
            var textGo = CreateUIObject("Text", container.transform);
            StretchFull(textGo, 8, 8, 6, 0);
            AddTMP(textGo, theme.Font, titleText, 19, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);

            var div = CreateDivider("Rule", container.transform, theme);
            var divRt = div.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0.05f, 0);
            divRt.anchorMax = new Vector2(0.95f, 0);
            divRt.pivot = new Vector2(0.5f, 0);
            divRt.anchoredPosition = Vector2.zero;
            divRt.sizeDelta = new Vector2(0, 5);
            return container;
        }

        private static GameObject CreateDivider(string name, Transform parent, ThemeSprites theme)
        {
            var go = CreateUIObject(name, parent);
            var img = go.AddComponent<Image>();
            img.sprite = theme.Divider;
            img.type = Image.Type.Sliced;
            img.color = ColGoldDim;
            img.raycastTarget = false;
            return go;
        }

        private static Button CreateStyledButton(
            string name,
            Transform parent,
            ThemeSprites theme,
            string label,
            Color baseColor,
            float fontSize,
            Color textColor)
        {
            var go = CreateUIObject(name, parent);
            var img = go.AddComponent<Image>();
            img.sprite = theme.Button;
            img.type = Image.Type.Sliced;
            img.color = baseColor;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            ConfigureButtonColors(
                btn,
                Color.white,
                new Color(1.18f, 1.14f, 1.05f, 1f),
                new Color(0.75f, 0.72f, 0.70f, 1f));

            var txtGo = CreateUIObject("Label", go.transform);
            StretchFull(txtGo, 8, 8, 2, 2);
            var tmp = AddTMP(txtGo, theme.Font, label, fontSize, textColor, TextAlignmentOptions.Center, FontStyles.Bold);
            tmp.raycastTarget = false;
            return btn;
        }

        private static void ConfigureButtonColors(Button btn, Color normal, Color highlighted, Color pressed)
        {
            var cb = btn.colors;
            cb.normalColor = normal;
            cb.highlightedColor = highlighted;
            cb.pressedColor = pressed;
            cb.selectedColor = highlighted;
            cb.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.55f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;
        }

        private static ScrollResult CreateGridScrollView(
            string name,
            Transform parent,
            ThemeSprites theme,
            Vector2 cellSize,
            Vector2 spacing,
            RectOffset padding)
        {
            var sr = CreateBaseScrollView(name, parent, theme, out RectTransform content);
            var glg = content.gameObject.AddComponent<GridLayoutGroup>();
            glg.cellSize = cellSize;
            glg.spacing = spacing;
            glg.padding = padding;
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.childAlignment = TextAnchor.UpperCenter;
            glg.constraint = GridLayoutGroup.Constraint.Flexible;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return new ScrollResult { ScrollRect = sr, Content = content };
        }

        private static ScrollResult CreateVerticalScrollView(
            string name,
            Transform parent,
            ThemeSprites theme,
            float spacing,
            RectOffset padding)
        {
            var sr = CreateBaseScrollView(name, parent, theme, out RectTransform content);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = padding;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return new ScrollResult { ScrollRect = sr, Content = content };
        }

        private static ScrollRect CreateBaseScrollView(string name, Transform parent, ThemeSprites theme, out RectTransform contentOut)
        {
            var root = CreateUIObject(name, parent);
            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 36f;

            // Viewport
            var viewport = CreateUIObject("Viewport", root.transform);
            StretchFull(viewport, 0, 14, 0, 0);
            var vpImg = viewport.AddComponent<Image>();
            vpImg.color = Color.white;
            vpImg.raycastTarget = true;
            var mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            // Content
            var content = CreateUIObject("Content", viewport.transform);
            var cRt = content.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0, 1);
            cRt.anchorMax = new Vector2(1, 1);
            cRt.pivot = new Vector2(0.5f, 1);
            cRt.anchoredPosition = Vector2.zero;
            cRt.sizeDelta = Vector2.zero;

            // Styled Vertical Scrollbar
            var sbGo = CreateUIObject("Scrollbar Vertical", root.transform);
            var sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1, 0);
            sbRt.anchorMax = new Vector2(1, 1);
            sbRt.pivot = new Vector2(1, 0.5f);
            sbRt.anchoredPosition = Vector2.zero;
            sbRt.sizeDelta = new Vector2(10, 0);
            var sbTrack = sbGo.AddComponent<Image>();
            sbTrack.sprite = theme.BarTrack;
            sbTrack.type = Image.Type.Sliced;
            sbTrack.color = new Color(0.18f, 0.16f, 0.22f, 0.85f);

            var slidingArea = CreateUIObject("Sliding Area", sbGo.transform);
            StretchFull(slidingArea, 1, 1, 2, 2);

            var handleGo = CreateUIObject("Handle", slidingArea.transform);
            StretchFull(handleGo, 0, 0, 0, 0);
            var handleImg = handleGo.AddComponent<Image>();
            handleImg.sprite = theme.BarFill;
            handleImg.type = Image.Type.Sliced;
            handleImg.color = ColGoldDim;

            var sb = sbGo.AddComponent<Scrollbar>();
            sb.targetGraphic = handleImg;
            sb.handleRect = handleGo.GetComponent<RectTransform>();
            sb.direction = Scrollbar.Direction.BottomToTop;

            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = cRt;
            sr.verticalScrollbar = sb;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            sr.verticalScrollbarSpacing = 4f;

            contentOut = cRt;
            return sr;
        }

        private static void CreateSubHeader(Transform parent, ThemeSprites theme, string label)
        {
            var holder = CreateUIObject("SubHeader_" + label, parent);
            holder.AddComponent<LayoutElement>().preferredHeight = 26;

            var txtGo = CreateUIObject("Title", holder.transform);
            var txtRt = txtGo.GetComponent<RectTransform>();
            txtRt.anchorMin = new Vector2(0, 0.25f);
            txtRt.anchorMax = new Vector2(1, 1);
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            AddTMP(txtGo, theme.Font, label, 14, ColGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

            var div = CreateDivider("Rule", holder.transform, theme);
            var divRt = div.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0, 0);
            divRt.anchorMax = new Vector2(1, 0);
            divRt.pivot = new Vector2(0.5f, 0);
            divRt.sizeDelta = new Vector2(0, 3);
        }

        private static Slider CreateLabeledStatusSlider(
            Transform parent,
            ThemeSprites theme,
            string label,
            Color fillColor,
            out TMP_Text valueOverlayText)
        {
            var row = CreateUIObject("VitalRow_" + label, parent);
            row.AddComponent<LayoutElement>().preferredHeight = 26;

            var lblGo = CreateUIObject("Label", row.transform);
            var lblRt = lblGo.GetComponent<RectTransform>();
            lblRt.anchorMin = new Vector2(0, 0);
            lblRt.anchorMax = new Vector2(0.22f, 1);
            lblRt.offsetMin = Vector2.zero;
            lblRt.offsetMax = Vector2.zero;
            AddTMP(lblGo, theme.Font, label, 14, ColParchment, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);

            var slider = CreateStyledSlider("Slider_" + label, row.transform, theme, fillColor);
            var sRt = slider.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.23f, 0.1f);
            sRt.anchorMax = new Vector2(1, 0.9f);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;

            var overlayGo = CreateUIObject("ValueText", slider.transform);
            StretchFull(overlayGo, 8, 8, 0, 0);
            valueOverlayText = AddTMP(overlayGo, theme.Font, "100 / 100", 13, ColIvory, TextAlignmentOptions.Center, FontStyles.Bold);
            valueOverlayText.raycastTarget = false;

            return slider;
        }

        private static TMP_Text CreateStatCell(Transform parent, ThemeSprites theme, string placeholder)
        {
            var cell = CreateUIObject("Cell_" + placeholder, parent);
            var bg = cell.AddComponent<Image>();
            bg.sprite = theme.BarTrack;
            bg.type = Image.Type.Sliced;
            bg.color = new Color(0.08f, 0.075f, 0.105f, 0.9f);

            var txtGo = CreateUIObject("Text", cell.transform);
            StretchFull(txtGo, 8, 8, 0, 0);
            return AddTMP(txtGo, theme.Font, placeholder + ": 0", 13, ColIvory, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);
        }

        private static GameObject CreateMasteryRow(
            Transform parent,
            ThemeSprites theme,
            string weaponName,
            out Slider slider,
            out TMP_Text valueText)
        {
            var row = CreateUIObject("Mastery_" + weaponName, parent);
            row.AddComponent<LayoutElement>().preferredHeight = 22;

            var lblGo = CreateUIObject("WeaponName", row.transform);
            var lblRt = lblGo.GetComponent<RectTransform>();
            lblRt.anchorMin = new Vector2(0, 0);
            lblRt.anchorMax = new Vector2(0.24f, 1);
            lblRt.offsetMin = Vector2.zero;
            lblRt.offsetMax = Vector2.zero;
            AddTMP(lblGo, theme.Font, weaponName, 14, ColParchment, TextAlignmentOptions.MidlineLeft, FontStyles.Normal);

            slider = CreateStyledSlider("Slider", row.transform, theme, ColBarMastery);
            var sRt = slider.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.25f, 0.18f);
            sRt.anchorMax = new Vector2(0.86f, 0.82f);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;

            var valGo = CreateUIObject("Value", row.transform);
            var valRt = valGo.GetComponent<RectTransform>();
            valRt.anchorMin = new Vector2(0.88f, 0);
            valRt.anchorMax = new Vector2(1, 1);
            valRt.offsetMin = Vector2.zero;
            valRt.offsetMax = Vector2.zero;
            valueText = AddTMP(valGo, theme.Font, "0.0", 14, ColGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);

            return row;
        }

        private static Slider CreateStyledSlider(string name, Transform parent, ThemeSprites theme, Color fillColor)
        {
            var go = CreateUIObject(name, parent);
            var slider = go.AddComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.value = 50f;

            var bg = CreateUIObject("Background", go.transform);
            StretchFull(bg, 0, 0, 0, 0);
            var bgImg = bg.AddComponent<Image>();
            bgImg.sprite = theme.BarTrack;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = Color.white;

            var fillArea = CreateUIObject("Fill Area", go.transform);
            StretchFull(fillArea, 3, 3, 2, 2);

            var fill = CreateUIObject("Fill", fillArea.transform);
            var fillRt = fill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.sizeDelta = Vector2.zero;
            var fillImg = fill.AddComponent<Image>();
            fillImg.sprite = theme.BarFill;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = fillColor;

            slider.fillRect = fillRt;
            slider.targetGraphic = bgImg;
            return slider;
        }

        #endregion
    }
}
