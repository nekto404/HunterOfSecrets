using UnityEngine;
using UnityEngine.EventSystems;

public class ShopActionTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    private string actionName;
    private string actionDescription;
    private int cost;

    public void Initialize(string name, string description, int actionCost)
    {
        actionName = name;
        actionDescription = description;
        cost = actionCost;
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
        if (ItemTooltip.Instance != null)
        {
            ShowActionTooltip();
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
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.UpdateTooltipPosition(Input.mousePosition);
        }
    }

    private void ShowActionTooltip()
    {
        // Створюємо тимчасовий Item для відображення в tooltip
        Item tempItem = ScriptableObject.CreateInstance<Item>();
        tempItem.Name = actionName;
        tempItem.Price = cost;
        tempItem.Size = 0; // Не показуємо розмір для дій
        tempItem.Skills = new System.Collections.Generic.List<Skill>();

        // Додаємо опис як skill
        if (!string.IsNullOrEmpty(actionDescription))
        {
            Skill descSkill = new Skill();
            descSkill.EffectDescription = actionDescription;
            descSkill.OneTimeUse = false;
            tempItem.Skills.Add(descSkill);
        }

        ItemTooltip.Instance.ShowTooltip(tempItem, Input.mousePosition);

        // Видаляємо тимчасовий об'єкт після показу
        Destroy(tempItem);
    }
}
