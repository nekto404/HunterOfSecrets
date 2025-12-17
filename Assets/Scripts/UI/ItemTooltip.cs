using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemTooltip : MonoBehaviour
{
    public static ItemTooltip Instance { get; private set; }

    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
    [SerializeField] private RectTransform tooltipRectTransform;
    [SerializeField] private Canvas canvas;
    [SerializeField] private float offsetX = 10f;
    [SerializeField] private float offsetY = 10f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Перевірка, чи всі необхідні компоненти призначені
        if (tooltipPanel == null)
        {
            Debug.LogError("ItemTooltip: tooltipPanel is not assigned!");
        }
        if (itemNameText == null)
        {
            Debug.LogError("ItemTooltip: itemNameText is not assigned!");
        }
        if (itemDescriptionText == null)
        {
            Debug.LogError("ItemTooltip: itemDescriptionText is not assigned!");
        }
        if (tooltipRectTransform == null)
        {
            tooltipRectTransform = tooltipPanel?.GetComponent<RectTransform>();
            if (tooltipRectTransform == null)
            {
                Debug.LogError("ItemTooltip: tooltipRectTransform is not assigned and couldn't be found!");
            }
        }
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("ItemTooltip: canvas is not assigned and couldn't be found!");
            }
        }

        HideTooltip();
    }

    public void ShowTooltip(Item item, Vector2 position)
    {
        if (item == null)
        {
            Debug.LogWarning("ItemTooltip.ShowTooltip: item is null!");
            return;
        }

        if (tooltipPanel == null || itemNameText == null || itemDescriptionText == null)
        {
            Debug.LogError("ItemTooltip.ShowTooltip: Required components are missing!");
            return;
        }

        // Встановлюємо назву предмета
        itemNameText.text = item.Name;

        // Формуємо опис з усіх ефектів
        string description = BuildItemDescription(item);
        itemDescriptionText.text = description;

        // Показуємо панель
        tooltipPanel.SetActive(true);

        // Оновлюємо розмір підказки під контент
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(tooltipRectTransform);

        // Позиціонуємо підказку
        PositionTooltip(position);
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }

    public void UpdateTooltipPosition(Vector2 position)
    {
        if (tooltipPanel.activeSelf)
        {
            PositionTooltip(position);
        }
    }

    private string BuildItemDescription(Item item)
    {
        string description = "";

        // Інформація про розмір та ціну
        // Не показуємо розмір для дій магазину (Size = 0)
        if (item.Size > 0)
        {
            description += $"<color=#FFD700>Size:</color> {item.Size}\n";
        }
        description += $"<color=#FFD700>Cost:</color> {item.Price} coins\n\n";

        // Додаємо опис кожного скілу
        if (item.Skills != null && item.Skills.Count > 0)
        {
            description += "<color=#00FF00>Effects:</color>\n";

            // Групуємо однакові ефекти
            var skillGroups = new System.Collections.Generic.Dictionary<string, int>();
            var skillOneTimeUse = new System.Collections.Generic.Dictionary<string, bool>();

            foreach (var skill in item.Skills)
            {
                string skillDesc;
                if (!string.IsNullOrEmpty(skill.EffectDescription))
                {
                    skillDesc = skill.EffectDescription;
                }
                else
                {
                    skillDesc = GetAutomaticDescription(skill);
                }

                if (skillGroups.ContainsKey(skillDesc))
                {
                    skillGroups[skillDesc]++;
                }
                else
                {
                    skillGroups[skillDesc] = 1;
                    skillOneTimeUse[skillDesc] = skill.OneTimeUse;
                }
            }

            // Виводимо згруповані ефекти
            foreach (var group in skillGroups)
            {
                if (group.Value > 1)
                {
                    description += $"• {group.Key} x{group.Value}\n";
                }
                else
                {
                    description += $"• {group.Key}\n";
                }

                if (skillOneTimeUse[group.Key])
                {
                    description += "  <color=#FF6B6B>(One-time use)</color>\n";
                }
            }
        }
        else
        {
            description += "<color=#888888>No special effects</color>";
        }

        return description;
    }

    private string GetAutomaticDescription(Skill skill)
    {
        string trigger = GetTriggerText(skill.Trigger);
        string effect = GetEffectText(skill.Effect, skill.EffectValue, skill.EffectValueAdditional);

        return $"{trigger}: {effect}";
    }

    private string GetTriggerText(Trigger trigger)
    {
        switch (trigger)
        {
            case Trigger.RoundStart:
                return "Round start";
            case Trigger.TileEnter:
                return "Tile enter";
            case Trigger.GetPlayerEffectStacks:
                return "Get effect";
            default:
                return trigger.ToString();
        }
    }

    private string GetEffectText(Effect effect, int value, int additionalValue)
    {
        switch (effect)
        {
            case Effect.RemoveStackWithChance:
                return $"Remove effect ({value}%)";
            case Effect.AbbreviatedPassageOfTile:
                if (additionalValue == 1)
                    return "Slowdown";
                else if (additionalValue == 2)
                    return "Stop";
                else
                    return "Movement effect";
            case Effect.AddStackWithChance:
                return $"Add effect ({value}%)";
            default:
                return effect.ToString();
        }
    }

    private void PositionTooltip(Vector2 mousePosition)
    {
        // Конвертуємо позицію миші в canvas space
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            mousePosition,
            canvas.worldCamera,
            out localPoint
        );

        // Отримуємо розміри підказки та canvas
        Vector2 tooltipSize = tooltipRectTransform.sizeDelta;
        RectTransform canvasRect = canvas.transform as RectTransform;
        Vector2 canvasSize = canvasRect.sizeDelta;

        // Позиція за замовчуванням - справа знизу від курсора
        Vector2 tooltipPosition = localPoint + new Vector2(offsetX, -offsetY);

        // Перевіряємо, чи не виходить за межі екрану праворуч
        if (tooltipPosition.x + tooltipSize.x > canvasSize.x / 2)
        {
            tooltipPosition.x = localPoint.x - tooltipSize.x - offsetX;
        }

        // Перевіряємо, чи не виходить за межі екрану знизу
        if (tooltipPosition.y - tooltipSize.y < -canvasSize.y / 2)
        {
            tooltipPosition.y = localPoint.y + tooltipSize.y + offsetY;
        }

        tooltipRectTransform.localPosition = tooltipPosition;
    }
}
