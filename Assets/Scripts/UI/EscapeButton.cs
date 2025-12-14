using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Компонент для відображення кнопки дострокової втечі
/// Додайте цей компонент на Canvas в GameLocation UI
/// </summary>
public class EscapeButton : MonoBehaviour
{
    [Header("UI References")]
    public Button escapeButton;
    public TextMeshProUGUI secretCountText;
    public GameObject buttonContainer;

    [Header("Settings")]
    public bool autoHide = true; // Автоматично ховати коли немає секретів

    private void Start()
    {
        if (escapeButton == null)
        {
            escapeButton = GetComponent<Button>();
        }

        if (escapeButton != null)
        {
            escapeButton.onClick.AddListener(OnEscapeButtonClicked);
        }

        // Починаємо зі схованою кнопкою
        if (buttonContainer != null)
        {
            buttonContainer.SetActive(false);
        }
        else if (gameObject != null)
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (autoHide)
        {
            UpdateButtonVisibility();
        }

        UpdateSecretCount();
    }

    private void UpdateButtonVisibility()
    {
        bool shouldShow = CanEscape();

        if (buttonContainer != null)
        {
            if (buttonContainer.activeSelf != shouldShow)
            {
                buttonContainer.SetActive(shouldShow);
            }
        }
        else
        {
            if (gameObject.activeSelf != shouldShow)
            {
                gameObject.SetActive(shouldShow);
            }
        }

        // Активність кнопки
        if (escapeButton != null)
        {
            escapeButton.interactable = shouldShow;
        }
    }

    private void UpdateSecretCount()
    {
        if (secretCountText != null && GameProgress.Instance != null)
        {
            int secrets = GameProgress.Instance.CurrentRunSecrets;
            secretCountText.text = $"Escape with {secrets} secret{(secrets != 1 ? "s" : "")}";
        }
    }

    private bool CanEscape()
    {
        if (GameManager.Instance == null || GameProgress.Instance == null)
        {
            return false;
        }

        // Показувати кнопку тільки якщо:
        // 1. Є хоча б 1 секрет
        // 2. Раунд активний
        // 3. НЕ повертаємося
        return GameProgress.Instance.CurrentRunSecrets >= 1 
               && !GameManager.Instance.isReturning;
    }

    private void OnEscapeButtonClicked()
    {
        if (CanEscape() && GameManager.Instance != null)
        {
            Debug.Log("Гравець натиснув кнопку втечі!");
            GameManager.Instance.StartEarlyEscape();
        }
        else
        {
            Debug.LogWarning("Неможливо почати втечу зараз!");
        }
    }

    private void OnDestroy()
    {
        if (escapeButton != null)
        {
            escapeButton.onClick.RemoveListener(OnEscapeButtonClicked);
        }
    }
}
