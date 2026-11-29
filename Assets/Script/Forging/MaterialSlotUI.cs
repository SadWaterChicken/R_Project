using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI for material requirement slot in Forging Workbench
/// </summary>
public class MaterialSlotUI : MonoBehaviour
{
    public Image materialIcon;
    public GameObject emptyIconFallback;
    public TMP_Text materialNameText;
    public TMP_Text quantityText;

    private static readonly Color ColHasEnough = new Color(0.45f, 0.88f, 0.50f, 1f);
    private static readonly Color ColMissing = new Color(0.94f, 0.38f, 0.36f, 1f);

    public void SetMaterial(ForgingMaterial material, int required, int playerHas)
    {
        if (material == null) return;

        Sprite iconToUse = material.icon;
        if (iconToUse == null && !string.IsNullOrEmpty(material.iconPath))
        {
            iconToUse = Resources.Load<Sprite>(material.iconPath);
        }

        SetInfo(iconToUse, material.materialName, required, playerHas);
    }

    public void SetInfo(Sprite icon, string name, int required, int playerHas)
    {
        if (materialIcon != null)
        {
            materialIcon.sprite = icon;
            materialIcon.color = icon == null ? new Color(1, 1, 1, 0) : Color.white;
            materialIcon.preserveAspect = true;
        }

        if (emptyIconFallback != null)
            emptyIconFallback.SetActive(icon == null);

        if (materialNameText != null)
            materialNameText.text = name;

        if (quantityText != null)
        {
            bool hasEnough = playerHas >= required;
            quantityText.text = $"{playerHas} / {required}";
            quantityText.color = hasEnough ? ColHasEnough : ColMissing;
        }
    }
}
