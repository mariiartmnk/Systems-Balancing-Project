using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TowerUpgradeTooltip : MonoBehaviour
{
    private TextMeshProUGUI label;
    private RectTransform canvasRect;
    private Tower hoveredTower;

    void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
        canvasRect = (RectTransform)transform.parent;
        label.enabled = false;
    }

    public void Show(Tower tower) => hoveredTower = tower;

    public void Hide(Tower tower)
    {
        if (hoveredTower == tower)
            hoveredTower = null;
    }

    void LateUpdate()
    {
        label.enabled = false;

        if (hoveredTower == null || !hoveredTower.isActiveAndEnabled)
            return;

        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 screenPoint = cam.WorldToScreenPoint(hoveredTower.transform.position + Vector3.up * 1.1f);

        if (screenPoint.z <= 0f)
            return;

        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPoint, null, out Vector3 position))
            return;

        label.rectTransform.position = position;
        label.text = hoveredTower.CanUpgrade() ? $"Upgrade ${hoveredTower.GetUpgradeCost()}" : "Max level";
        label.enabled = true;
    }
}