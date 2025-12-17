using UnityEngine;
using UnityEngine.EventSystems;

public class ItemUIHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    private Item item;

    public void Initialize(Item itemData)
    {
        item = itemData;
    }

    private void OnDisable()
    {
        // �������� tooltip ���� ������� ����������
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.HideTooltip();
        }
    }

    private void OnDestroy()
    {
        // �������� tooltip ���� ������� ����������
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.HideTooltip();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item != null)
        {
            if (ItemTooltip.Instance != null)
            {
                ItemTooltip.Instance.ShowTooltip(item, Input.mousePosition);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.HideTooltip();
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (ItemTooltip.Instance != null && item != null)
        {
            ItemTooltip.Instance.UpdateTooltipPosition(Input.mousePosition);
        }
    }
}
