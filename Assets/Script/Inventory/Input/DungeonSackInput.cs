using UnityEngine;

[DisallowMultipleComponent]
public class DungeonSackInput : MonoBehaviour
{
    private static DungeonSackInput s_Instance;

    [SerializeField] private DungeonSackUI ui;

    private void Awake()
    {
        if (s_Instance != null && s_Instance != this)
        {
            enabled = false;
            return;
        }
        s_Instance = this;
        ResolveUI();
    }

    private void ResolveUI()
    {
        if (ui != null) return;
        if (DungeonSack.Instance != null && DungeonSack.Instance.dungeonSackUIReference != null)
            ui = DungeonSack.Instance.dungeonSackUIReference;

        if (ui == null)
            ui = Object.FindAnyObjectByType<DungeonSackUI>(FindObjectsInactive.Include);
    }

    private void OnDestroy()
    {
        if (s_Instance == this) s_Instance = null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            ResolveUI();
            if (ui == null)
            {
                Debug.LogWarning("[DungeonSackInput] DungeonSackUI reference not found.");
                return;
            }
            ui.Toggle();
        }
    }
}
