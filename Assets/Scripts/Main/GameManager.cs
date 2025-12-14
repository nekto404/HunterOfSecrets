using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject shopPrefab;
    public MenuController menuController;

    [SerializeField]
    private Shop shopInstance;
    [SerializeField]
    private Location currentLocation;

    [SerializeField]
    private float timeRemaining; // Залишок часу
    [SerializeField]
    private bool isRoundActive = false;
    [SerializeField]
    private List<int> fullPath = new List<int>();
    [SerializeField]
    private Coroutine pathTraversalCoroutine;

    public int secretsFound = 0; // Кількість знайдених секретів
    public int secretsRequiredForEvacuation = 3;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Інстанс GameManager вже існує на сцені.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        // Очищуємо стан попередньої гри
        CleanupGameState();

        if (Player.Instance == null)
        {
            Player.InitializeInstance();
        }

        if (menuController != null)
        {
            menuController.ClearLastGameUI();
        }
        else
        {
            Debug.LogError("MenuController не призначений в GameManager.");
            return;
        }

        Player.Instance.Initialize();

        LoadShop();
        LoadRandomLocation();
        menuController.GameShop.SetActive(true);
    }

    private void CleanupGameState()
    {
        Debug.Log("Очищення стану гри...");

        // Зупиняємо та очищуємо coroutine
        if (pathTraversalCoroutine != null)
        {
            StopCoroutine(pathTraversalCoroutine);
            pathTraversalCoroutine = null;
        }

        // Видаляємо магазин
        if (shopInstance != null)
        {
            Destroy(shopInstance.gameObject);
            shopInstance = null;
        }

        // Очищуємо локацію
        currentLocation = null;

        // Очищуємо шлях
        if (fullPath == null)
        {
            fullPath = new List<int>();
        }
        else
        {
            fullPath.Clear();
        }

        // Скидаємо лічильники
        secretsFound = 0;
        isRoundActive = false;
        timeRemaining = 0;

        Debug.Log("Стан гри очищено.");
    }

    private void LoadShop()
    {
        if (shopInstance == null)
        {
            GameObject shopObject = Instantiate(shopPrefab);
            shopInstance = shopObject.GetComponent<Shop>();

            if (shopInstance == null)
            {
                Debug.LogError("Не вдалося знайти компонент Shop на об'єкті.");
            }
            else
            {
                Debug.Log("Магазин ініціалізовано.");
                shopInstance.UpdateAvailableItems();
            }
        }
    }

    private void LoadRandomLocation()
    {
        Location[] locations = Resources.LoadAll<Location>("Locations");

        if (locations.Length > 0)
        {
            currentLocation = locations[Random.Range(0, locations.Length)];
            Debug.Log("Випадкова локація завантажена: " + currentLocation.locationName);
        }
        else
        {
            Debug.LogWarning("Не вдалося знайти жодної локації в Resources/Locations.");
        }
    }

    public Location GetCurrentLocation()
    {
        if (currentLocation == null)
        {
            Debug.LogWarning("Локація ще не завантажена.");
        }
        return currentLocation;
    }

    public void RestartGame()
    {
        Debug.Log("Перезапуск гри...");
        StartGame();
    }

    public void ShowConfirmationToStartExploration()
    {
        if (menuController == null)
        {
            Debug.LogError("MenuController не призначений в GameManager.");
            return;
        }

        // Створюємо нову подію UnityEvent
        UnityEvent onYesEvent = new UnityEvent();
        onYesEvent.RemoveAllListeners(); // Очищаємо можливих старих слухачів

        // Додаємо обробник для кнопки так
        onYesEvent.AddListener(StartRound);

        // Викликаємо метод MenuController для відображення ConfirmationUI
        menuController.ShowConfirmation(
            new List<UnityEvent> { onYesEvent },
            new List<UnityEvent>(), // Порожній список для кнопки "Ні"
            "Are you ready to start the exploration?"
        );
    }

    public void StartRound()
    {
        Debug.Log("Раунд запущено!");
        if (currentLocation == null)
        {
            Debug.LogError("Неможливо розпочати раунд: локація не завантажена.");
            return;
        }

        // Отримуємо індекс гравця (із забезпеченням 0, якщо рівень нижче одно)
        int playerLevel = Mathf.Clamp(Player.Instance.Level - 1, 0, currentLocation.travelTimes.Length - 1);

        // Встановлюємо залишковий таймер з `travelTimes`
        timeRemaining = currentLocation.travelTimes[playerLevel];

        isRoundActive = true;
        menuController.GameShop.SetActive(false);
        menuController.GameLocation.SetActive(true);

        // Розраховуємо навички, що активуються при вході на тайл
        Player.Instance.CalculateTileEnterSkills();

        // Розраховуємо навички, що активуються при отриманні стаку статусу
        Player.Instance.CalculateGetPlayerEffectStacksSkills();

        // Показуємо вибір шляху через ShowPathSelection
        ShowPathSelection();
    }

    private void ShowPathSelection()
    {
        // Отримуємо два випадкових шляхи через метод у Location
        var randomPaths = currentLocation.GetTwoRandomPaths();

        if (randomPaths == null || randomPaths.Count < 2)
        {
            Debug.LogError("Не вдалося отримати два випадкових шляхи.");
            return;
        }

        // Налаштування дій для першого шляху
        var firstPathActions = new List<UnityEngine.Events.UnityEvent>();
        var firstAction = new UnityEngine.Events.UnityEvent();
        firstAction.AddListener(() => OnPathChosen(randomPaths[0])); // Передаємо перший шлях
        firstPathActions.Add(firstAction);

        // Налаштування дій для другого шляху
        var secondPathActions = new List<UnityEngine.Events.UnityEvent>();
        var secondAction = new UnityEngine.Events.UnityEvent();
        secondAction.AddListener(() => OnPathChosen(randomPaths[1])); // Передаємо другий шлях
        secondPathActions.Add(secondAction);
        menuController.LocationUI.HideAll();
        // Показати UI для вибору шляху
        menuController.LocationUI.ShowPathUI(randomPaths[0].pathSteps, randomPaths[1].pathSteps, firstPathActions, secondPathActions);
    }

    private void OnPathChosen(Path chosenPath)
    {
        // Додаємо обраний шлях до загального проходу
        fullPath.AddRange(chosenPath.pathSteps);

        // Приховуємо UI
        menuController.LocationUI.HideAll();

        // Зупиняємося попередньої корутини шляху
        if (pathTraversalCoroutine != null)
        {
            StopCoroutine(pathTraversalCoroutine);
            pathTraversalCoroutine = null;
        }
        pathTraversalCoroutine = StartCoroutine(TraversePath(chosenPath.pathSteps));
    }

    private IEnumerator TraversePath(int[] pathStepIds)
    {
        for (int i = 0; i < pathStepIds.Length; i++)
        {
            // Отримуємо поточний тайл за його ID
            Tile currentTile = TileManager.Instance.GetTileById(pathStepIds[i]);
            if (currentTile == null)
            {
                Debug.LogWarning($"Тайл за ID {pathStepIds[i]} не знайдено. Пропускаємо.");
                continue;
            }

            // Отримуємо початкове значення для часу на тайл
            float modifiedTravelTime = currentTile.travelTime;
            foreach (var skill in Player.Instance.GetTileEnterSkills())
            {
                if (skill.Effect == Effect.AddStackWithChance && skill.TriggerValue == pathStepIds[i])
                {
                    Player.Instance.ActivateSkill(skill, null, ref modifiedTravelTime);
                }
            }

            // Отримуємо спрайти для стану руху
            Sprite previousTileSprite = i > 0 ? TileManager.Instance.GetTileById(pathStepIds[i - 1]).sprite : null;
            Sprite currentTileSprite = currentTile.sprite;
            Sprite nextTileSprite = i < pathStepIds.Length - 1 ? TileManager.Instance.GetTileById(pathStepIds[i + 1]).sprite : null;

            float timeSpent = 0f;
            float updateInterval = 0.1f; // Інтервал оновлення (10 разів на секунду)

            // Відображаємо початковий стан подорожі
            menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, 0f);

            // Цикл підрахування часу
            while (timeSpent < modifiedTravelTime)
            {
                // Перевіряємо, чи потрібно гравцю зупинитися
                if (Player.Instance.ShouldStop())
                {
                    Debug.Log("Гравець зупинився на 3 секунди.");
                    yield return new WaitForSeconds(3f); // Зупиняємо гравця на 3 секунди
                }

                yield return new WaitForSeconds(updateInterval); // Чекаємо 0.1 секунди
                timeSpent += updateInterval * Player.Instance.GetSpeedModifier(); // Застосовуємо модифікатор швидкості

                // Оновлюємо прогрес у LocationUI
                float progress = Mathf.Clamp01(timeSpent / modifiedTravelTime);
                menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, progress);

                // Раніше застосування ефектів, якщо це є, по завершенні подорожі тайлом
                if (currentTile.negativeEffect > 0)
                {
                    int effectInterval = Mathf.FloorToInt(timeSpent / modifiedTravelTime);
                    if (effectInterval > 0 && Mathf.FloorToInt((timeSpent - updateInterval) / modifiedTravelTime) < effectInterval)
                    {
                        ApplyNegativeEffect(currentTile.negativeEffect);
                    }
                }

                Debug.Log($"Прогрес на тайлі {currentTile.tileName}: {progress * 100}%");
                Debug.Log($"Поточні статуси: {Player.Instance.GetActiveStatuses()}");
            }

            Debug.Log($"Гравець успішно пройшов тайл {currentTile.tileName} (ID: {pathStepIds[i]})");
        }

        // Приховуємо RunUI після завершення шляху
        menuController.LocationUI.HideAll();

        Debug.Log("Гравець завершив проходження шляху.");

        // Якщо доступні події у поточній локації
        if (currentLocation.events.Count > 0)
        {
            LocationEvent randomEvent = currentLocation.events[UnityEngine.Random.Range(0, currentLocation.events.Count)];
            ShowLocationEvent(randomEvent);
        }
        else
        {
            Debug.LogWarning("У поточній локації немає доступних подій.");
        }
        // Якщо після завершення продовжується раунд
    }

    private float ActivateSkill(Skill skill, Tile currentTile, float modifiedTravelTime)
    {
        switch (skill.Effect)
        {
            case Effect.RemoveStackWithChance:
                if (UnityEngine.Random.Range(0, 100) < skill.EffectValue)
                {
                    Player.Instance.RemoveStatus(skill.EffectValueAdditional);
                    Debug.Log($"Навик {skill.EffectDescription} активований: знімаємо стак статуса {skill.EffectValueAdditional}");
                }
                break;

            case Effect.AbbreviatedPassageOfTile:
                // Зменшення часу проходження тайлу
                if (skill.EffectValue > 0)
                {
                    modifiedTravelTime /= skill.EffectValue;
                    Debug.Log($"Навик {skill.EffectDescription} активований: час проходження тайлу зменшено до {modifiedTravelTime} секунд.");
                }
                break;

            case Effect.AddStackWithChance:
                if (UnityEngine.Random.Range(0, 100) < skill.EffectValue)
                {
                    Player.Instance.ApplyStatus(skill.EffectValueAdditional);
                    Debug.Log($"Навик {skill.EffectDescription} активований: додано стак статуса {skill.EffectValueAdditional}");
                }
                break;
        }

        if (skill.OneTimeUse)
        {
            // Логіка для видалення одноразового предмета
        }

        return modifiedTravelTime;
    }

    private void ShowLocationEvent(LocationEvent locationEvent)
    {
        // Готуємо списки дій для події
        List<UnityEvent> firstActions = new List<UnityEvent>();
        List<UnityEvent> secondActions = new List<UnityEvent>();

        // Перша кнопка: гравець бере участь у події
        UnityEvent participateAction = new UnityEvent();
        participateAction.AddListener(() =>
        {
            if (UnityEngine.Random.Range(0, 100) < locationEvent.successChance)
            {
                // Успіх: отримання нагороди
                EventOutcome reward = locationEvent.GetRandomReward();
                ProcessEventOutcome(reward);
                Debug.Log($"Гравець успішно завершив подію '{locationEvent.eventName}': {reward.description}");
            }
            else
            {
                // Невдача: отримання покарання
                EventOutcome penalty = locationEvent.GetRandomPenalty();
                ProcessEventOutcome(penalty);
                Debug.Log($"Гравець провалив подію '{locationEvent.eventName}': {penalty.description}");
            }
        });
        firstActions.Add(participateAction);

        // Друга кнопка: гравець пропускає подію
        UnityEvent skipAction = new UnityEvent();
        skipAction.AddListener(() =>
        {
            Debug.Log($"Гравець пропустив подію '{locationEvent.eventName}'.");
            ShowPathSelection();
        });
        secondActions.Add(skipAction);

        // Відображаємо UI з подією
        menuController.LocationUI.ShowActionChoseUI(locationEvent, firstActions, secondActions);

        // Логи для відладки
        Debug.Log($"Подія '{locationEvent.eventName}' показана гравцю.");
        Debug.Log($"Опис події: {locationEvent.description}");
    }

    public void CheckEvacuationAvailability()
    {
        if (secretsFound >= secretsRequiredForEvacuation)
        {
            Debug.Log("Відкрито можливість евакуації!");
            EndRound();
        }
    }

    public void ProcessEventOutcome(EventOutcome outcome)
    {
        // List of actions to execute after showing the result
        List<UnityEvent> skipActions = new List<UnityEvent>();
        UnityEvent skipAction = new UnityEvent();
        skipAction.AddListener(() =>
        {
            Debug.Log("The player finished viewing the event result.");
            // Return to path selection

            ShowPathSelection();
        });
        skipActions.Add(skipAction);

        string message = string.Empty;

        switch (outcome.outcomeType)
        {
            case EventOutcome.OutcomeType.Coins:
                Player.Instance.AddCoins(outcome.value);
                message = outcome.value > 0
                    ? $"You gained {Mathf.Abs(outcome.value)} coins!"
                    : $"You lost {Mathf.Abs(outcome.value)} coins!";
                break;

            case EventOutcome.OutcomeType.StatusEffect:
                if (outcome.effectType >= 0 && outcome.effectType < Player.Instance.CurrentStatuses.Length)
                {
                    for (int i = 0; i < outcome.value; i++)
                    {
                        Player.Instance.ApplyStatus(outcome.effectType);
                    }
                    message = $"You are affected by: {outcome.description}.";
                }
                break;

            case EventOutcome.OutcomeType.TimeLose:
                timeRemaining -= outcome.value;
                message = $"You lost {outcome.value} seconds.";
                break;

            case EventOutcome.OutcomeType.SecretFounded:
                secretsFound++;
                message = "You found a secret!";
                CheckEvacuationAvailability();
                break;

            case EventOutcome.OutcomeType.ItemReward:
                // Placeholder for item reward handling
                Debug.Log($"Item found: {outcome.itemReward.Name}. UI implementation pending.");
                ShowItemRewardPlaceholder(outcome.itemReward);
                return; // Exit to avoid calling ShowTextResultUI
        }

        if (!string.IsNullOrEmpty(message))
        {
            // Display result as text
            Debug.Log("Send text " + message);
            menuController.LocationUI.HideAll();
            menuController.LocationUI.ShowTextResultUI(skipActions, message);
        }
    }

    // Метод-заповнювач для предметів
    private void ShowItemRewardPlaceholder(Item itemReward)
    {
        Debug.Log($"Тут буде пізно UI для предмета: {itemReward.Name}.");

        menuController.LocationUI.HideAll();
        ShowPathSelection(); // Повертаємо до вибору шляху
    }

    private void ApplyNegativeEffect(int effectValue)
    {
        Debug.Log($"Гравець отримує негативний ефект: {effectValue}");
        Player.Instance.ApplyStatus(effectValue); // Метод у класі `Player`
        Debug.Log($"Поточні статуси: {Player.Instance.GetActiveStatuses()}");
        UpdatePlayerStatusUI();
    }

    private void UpdatePlayerStatusUI()
    {
        if (menuController != null && menuController.PlayerStatusUI != null)
        {
            menuController.PlayerStatusUI.UpdateStatusUI();
        }
    }

    private void Update()
    {
        if (isRoundActive)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
            }
            else
            {
                EndRound();
            }
        }
    }

    public float GetTimeRemaining()
    {
        return isRoundActive ? timeRemaining : 0f;
    }

    public Shop GetCurrentShop()
    {
        return shopInstance;
    }

    private void EndRound()
    {
        Debug.Log("Раунд завершено!");
        
        // Зупиняємо coroutine якщо він активний
        if (pathTraversalCoroutine != null)
        {
            StopCoroutine(pathTraversalCoroutine);
            pathTraversalCoroutine = null;
        }

        isRoundActive = false;

        if (secretsFound >= secretsRequiredForEvacuation)
        {
            menuController.ShowWinScreen();
            Debug.Log("Гру виграно! Ви здійснили евакуацію.");
        }
        else if (timeRemaining <= 0)
        {
            menuController.ShowLoseScreen();
            Debug.Log("Гру програно! Час завершився.");
        }
    }
}
