using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeBookSlotUI : MonoBehaviour
{
    public Image resultWeaponIcon;
    public GameObject emptyIconFallback;
    public TMP_Text resultWeaponNameText;
    public TMP_Text weaponClassText;
    public TMP_Text requirementsText;

    public void SetRecipe(ForgingRecipe recipe, ItemData resultWeapon)
    {
        Sprite sp = null;
        if (!string.IsNullOrEmpty(resultWeapon.iconPath))
        {
            sp = Resources.Load<Sprite>(resultWeapon.iconPath);
            if (sp == null)
            {
                var tex = Resources.Load<Texture2D>(resultWeapon.iconPath);
                if (tex != null) sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            }
        }

        if (resultWeaponIcon != null)
        {
            resultWeaponIcon.sprite = sp;
            resultWeaponIcon.color = sp != null ? Color.white : new Color(1, 1, 1, 0);
            resultWeaponIcon.preserveAspect = true;
        }
        if (emptyIconFallback != null) emptyIconFallback.SetActive(sp == null);

        if (resultWeaponNameText != null)
            resultWeaponNameText.text = resultWeapon.itemName;

        if (weaponClassText != null)
            weaponClassText.text = $"{resultWeapon.weaponClassName}  •  Tier {resultWeapon.itemTier}";

        if (requirementsText != null)
        {
            var sb = new System.Text.StringBuilder();

            if (recipe.requiredWeapons != null && recipe.requiredWeapons.Count > 0)
            {
                var reqW = recipe.requiredWeapons[0];
                if (reqW != null && reqW.weapon != null) sb.AppendLine($"Base: {reqW.weapon.itemName}");
            }

            if (recipe.requiredMaterials != null && recipe.requiredMaterials.Count > 0)
            {
                var matParts = new System.Collections.Generic.List<string>();
                foreach (var req in recipe.requiredMaterials)
                {
                    if (req.material == null) continue;
                    string matLabel = string.IsNullOrEmpty(req.material.materialName) ? req.material.materialID : req.material.materialName;
                    matParts.Add(req.quantity > 0 ? $"{req.quantity}x {matLabel}" : $"{matLabel} (0 req)");
                }
                if (matParts.Count > 0)
                    sb.AppendLine($"Mats: {string.Join(", ", matParts)}");
                else
                    sb.AppendLine("Mats: None");
            }

            sb.Append($"Gold: {recipe.goldCost:N0} G  •  Mastery: {recipe.requiredMastery:F0}");
            requirementsText.text = sb.ToString();
        }
    }
}
