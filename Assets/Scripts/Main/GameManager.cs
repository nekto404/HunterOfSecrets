using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    private Location[] allLocations; // Всі доступні локації

    [SerializeField]
    private float timeRemaining; // Залишок часу
    [SerializeField]
    private bool isRoundActive = false;
    [SerializeField]
    private bool _isReturning = false; // Чи повертається гравець назад
    public bool isReturning => _isReturning; // Публічний доступ для читання
    [SerializeField]
    private List<int> fullPath = new List<int>(); // Повний пройдений шлях
    [SerializeField]
    private Coroutine pathTraversalCoroutine;

    [Header("Game Settings")]
    public int secretsPerLocation = 3; // Скільки секретів на кожній локації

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

    private void Start()
    {
        // Завантажуємо всі локації з Resources
        LoadAllLocations();
    }

    private void LoadAllLocations()
    {
        allLocations = Resources.LoadAll<Location>("Locations");
        if (allLocations.Length == 0)
        {
            Debug.LogError("Не знайдено жодної локації в Resources/Locations!");
        }
        else
        {
            Debug.Log($"Завантажено {allLocations.Length} локацій.");
        }
    }

    public void StartGame()
    {
        // Очищуємо стан попередньої гри
        CleanupGameState();

        if (Player.Instance == null)
        {
            Player.InitializeInstance();
        }

        if (GameProgress.Instance == null)
        {
            GameProgress.InitializeInstance();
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

        // Ініціалізуємо гравця
        Player.Instance.Initialize();

        // Ініціалізуємо прогрес гри
        GameProgress.Instance.Initialize(allLocations, secretsPerLocation);

        // Завантажуємо магазин та локацію
        LoadShop();
        LoadNextLocation();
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

        // Очищуємо шлях
        if (fullPath == null)
        {
            fullPath = new List<int>();
        }
        else
        {
            fullPath.Clear();
        }

        // Скидаємо лічильники раунду
        isRoundActive = false;
        _isReturning = false;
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

    private void LoadNextLocation()
    {
        // Отримуємо наступну незавершену локацію
        Location nextLocation = GameProgress.Instance.GetNextIncompleteLocation();

        if (nextLocation != null)
        {
            currentLocation = nextLocation;
            var progress = GameProgress.Instance.GetLocationProgress(currentLocation);
            
            Debug.Log($"Завантажена локація: {currentLocation.locationName}");
            Debug.Log($"Прогрес локації: {progress.secretsFound}/{progress.secretsRequired}");
            Debug.Log($"Загальний прогрес: {GameProgress.Instance.GetProgressString()}");
        }
        else
        {
            // Всі локації завершені - фінальна перемога!
            Debug.Log("Всі локації завершені! Фінальна перемога!");
            ShowFinalVictory();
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
        Debug.Log("Повний рестарт гри...");
        
        // Очищуємо прогрес
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.Reset();
        }
        
        StartGame();
    }

    public void ShowConfirmationToStartExploration()
    {
        if (menuController == null)
        {
            Debug.LogError("MenuController не призначений в GameManager.");
            return;
        }

        var progress = GameProgress.Instance.GetLocationProgress(currentLocation);
        string message = $"Location: {currentLocation.locationName}\n" +
                        $"Secrets here: {progress.secretsFound}/{progress.secretsRequired}\n" +
                        $"Total progress: {GameProgress.Instance.GetProgressString()}\n\n" +
                        $"Are you ready to start the exploration?";

        // Створюємо нову подію UnityEvent
        UnityEvent onYesEvent = new UnityEvent();
        onYesEvent.RemoveAllListeners();

        // Додаємо обробник для кнопки так
        onYesEvent.AddListener(StartRound);

        // Викликаємо метод MenuController для відображення ConfirmationUI
        menuController.ShowConfirmation(
            new List<UnityEvent> { onYesEvent },
            new List<UnityEvent>(),
            message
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

        // Отримуємо індекс гравця
        int playerLevel = Mathf.Clamp(Player.Instance.Level - 1, 0, currentLocation.travelTimes.Length - 1);

        // Встановлюємо залишковий таймер
        timeRemaining = currentLocation.travelTimes[playerLevel];

        isRoundActive = true;
        _isReturning = false;
        menuController.GameShop.SetActive(false);
        menuController.GameLocation.SetActive(true);

        // Скидаємо лічильник секретів поточного забігу
        GameProgress.Instance.CurrentRunSecrets = 0;

        // Розраховуємо навички
        Player.Instance.CalculateTileEnterSkills();
        Player.Instance.CalculateGetPlayerEffectStacksSkills();

        // Показуємо вибір шляху
        ShowPathSelection();
    }

    private void ShowPathSelection()
    {
        // Не показуємо вибір шляху, якщо гравець повертається
        if (_isReturning)
        {
            Debug.Log("Гравець повертається назад, вибір шляху недоступний.");
            return;
        }

        // Отримуємо два випадкових шляхи
        var randomPaths = currentLocation.GetTwoRandomPaths();

        if (randomPaths == null || randomPaths.Count < 2)
        {
            Debug.LogError("Не вдалося отримати два випадкових шляхи.");
            return;
        }

        // Налаштування дій для першого шляху
        var firstPathActions = new List<UnityEngine.Events.UnityEvent>();
        var firstAction = new UnityEngine.Events.UnityEvent();
        firstAction.AddListener(() => OnPathChosen(randomPaths[0]));
        firstPathActions.Add(firstAction);

        // Налаштування дій для другого шляху
        var secondPathActions = new List<UnityEngine.Events.UnityEvent>();
        var secondAction = new UnityEngine.Events.UnityEvent();
        secondAction.AddListener(() => OnPathChosen(randomPaths[1]));
        secondPathActions.Add(secondAction);
        
        menuController.LocationUI.HideAll();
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

    // Метод для початку дострокової втечі (викликається з UI)
    public void StartEarlyEscape()
    {
        if (!isRoundActive || _isReturning)
        {
            Debug.LogWarning("Неможливо почати втечу зараз.");
            return;
        }

        if (GameProgress.Instance.CurrentRunSecrets < 1)
        {
            Debug.LogWarning("Потрібно знайти хоча б один секрет перед втечею!");
            return;
        }

        Debug.Log($"Гравець вирішив втекти достроково з {GameProgress.Instance.CurrentRunSecrets} секретами!");
        
        // Показуємо підтвердження
        ShowEscapeConfirmation();
    }

    private void ShowEscapeConfirmation()
    {
        List<UnityEvent> yesActions = new List<UnityEvent>();
        UnityEvent yesAction = new UnityEvent();
        yesAction.AddListener(() =>
        {
            Debug.Log("Підтверджено втечу!");
            StartReturnJourney();
        });
        yesActions.Add(yesAction);

        List<UnityEvent> noActions = new List<UnityEvent>();
        UnityEvent noAction = new UnityEvent();
        noAction.AddListener(() =>
        {
            Debug.Log("Втечу скасовано, продовжуємо дослідження.");
            menuController.LocationUI.HideAll();
            ShowPathSelection();
        });
        noActions.Add(noAction);

        string message = $"Escape now with {GameProgress.Instance.CurrentRunSecrets} secret(s)?\n\n" +
                        $"You can continue exploring to find more secrets,\n" +
                        $"but you risk running out of time!";

        menuController.ShowConfirmation(yesActions, noActions, message);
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
            float updateInterval = 0.1f;

            // Відображаємо початковий стан подорожі
            menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, 0f);

            // Цикл підрахування часу
            while (timeSpent < modifiedTravelTime)
            {
                // Перевіряємо, чи потрібно гравцю зупинитися
                if (Player.Instance.ShouldStop())
                {
                    Debug.Log("Гравець зупинився на 3 секунди.");
                    yield return new WaitForSeconds(3f);
                }

                yield return new WaitForSeconds(updateInterval);
                timeSpent += updateInterval * Player.Instance.GetSpeedModifier();

                // Оновлюємо прогрес у LocationUI
                float progress = Mathf.Clamp01(timeSpent / modifiedTravelTime);
                menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, progress);

                // Застосовуємо негативні ефекти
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

        // Якщо не повертаємося - показуємо події
        if (!_isReturning)
        {
            // Якщо доступні події у поточній локації
            if (currentLocation.events.Count > 0)
            {
                LocationEvent randomEvent = currentLocation.events[UnityEngine.Random.Range(0, currentLocation.events.Count)];
                ShowLocationEvent(randomEvent);
            }
            else
            {
                Debug.LogWarning("У поточній локації немає доступних подій.");
                ShowPathSelection();
            }
        }
        else
        {
            // Якщо повертаємося і досягли кінця - повернення успішне!
            Debug.Log("Гравець успішно повернувся!");
            CompleteRun(true);
        }
    }

    private IEnumerator TraversePathBack()
    {
        Debug.Log("Початок повернення назад по пройденому шляху...");
        
        // Створюємо зворотний шлях
        List<int> reversePath = new List<int>(fullPath);
        reversePath.Reverse();

        for (int i = 0; i < reversePath.Count; i++)
        {
            // Отримуємо поточний тайл за його ID
            Tile currentTile = TileManager.Instance.GetTileById(reversePath[i]);
            if (currentTile == null)
            {
                Debug.LogWarning($"Тайл за ID {reversePath[i]} не знайдено. Пропускаємо.");
                continue;
            }

            // Отримуємо початкове значення для часу на тайл
            float modifiedTravelTime = currentTile.travelTime;

            // Отримуємо спрайти для стану руху (зворотний порядок)
            Sprite previousTileSprite = i > 0 ? TileManager.Instance.GetTileById(reversePath[i - 1]).sprite : null;
            Sprite currentTileSprite = currentTile.sprite;
            Sprite nextTileSprite = i < reversePath.Count - 1 ? TileManager.Instance.GetTileById(reversePath[i + 1]).sprite : null;

            float timeSpent = 0f;
            float updateInterval = 0.1f;

            // Відображаємо початковий стан подорожі
            menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, 0f);

            // Цикл підрахування часу
            while (timeSpent < modifiedTravelTime)
            {
                // Перевіряємо, чи потрібно гравцю зупинитися
                if (Player.Instance.ShouldStop())
                {
                    Debug.Log("Гравець зупинився на 3 секунди при поверненні.");
                    yield return new WaitForSeconds(3f);
                }

                yield return new WaitForSeconds(updateInterval);
                timeSpent += updateInterval * Player.Instance.GetSpeedModifier();

                // Оновлюємо прогрес у LocationUI
                float progress = Mathf.Clamp01(timeSpent / modifiedTravelTime);
                menuController.LocationUI.ShowRunUI(previousTileSprite, currentTileSprite, nextTileSprite, progress);

                // Застосовуємо негативні ефекти і при поверненні
                if (currentTile.negativeEffect > 0)
                {
                    int effectInterval = Mathf.FloorToInt(timeSpent / modifiedTravelTime);
                    if (effectInterval > 0 && Mathf.FloorToInt((timeSpent - updateInterval) / modifiedTravelTime) < effectInterval)
                    {
                        ApplyNegativeEffect(currentTile.negativeEffect);
                    }
                }

                Debug.Log($"Повернення - прогрес на тайлі {currentTile.tileName}: {progress * 100}%");
            }

            Debug.Log($"Гравець успішно повернувся через тайл {currentTile.tileName} (ID: {reversePath[i]})");
        }

        // Приховуємо RunUI після завершення повернення
        menuController.LocationUI.HideAll();

        Debug.Log("Гравець успішно завершив повернення!");
        
        // Успішне завершення забігу!
        CompleteRun(true);
    }

    private void StartReturnJourney()
    {
        _isReturning = true;
        
        // Зупиняємо поточну корутину якщо вона є
        if (pathTraversalCoroutine != null)
        {
            StopCoroutine(pathTraversalCoroutine);
            pathTraversalCoroutine = null;
        }

        // Показуємо повідомлення гравцю
        List<UnityEvent> continueActions = new List<UnityEvent>();
        UnityEvent continueAction = new UnityEvent();
        continueAction.AddListener(() =>
        {
            Debug.Log("Гравець розпочинає повернення.");
            menuController.LocationUI.HideAll();
            
            // Запускаємо повернення
            pathTraversalCoroutine = StartCoroutine(TraversePathBack());
        });
        continueActions.Add(continueAction);

        menuController.LocationUI.HideAll();
        menuController.LocationUI.ShowTextResultUI(
            continueActions, 
            $"Time to return! You're bringing back {GameProgress.Instance.CurrentRunSecrets} secret(s)!"
        );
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

    public void ProcessEventOutcome(EventOutcome outcome)
    {
        string message = string.Empty;
        bool shouldAutoEscape = false;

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
                GameProgress.Instance.AddSecretToCurrentRun();
                
                var locationProgress = GameProgress.Instance.GetLocationProgress(currentLocation);
                int totalPossible = locationProgress.secretsFound + GameProgress.Instance.CurrentRunSecrets;
                int secretsNeeded = locationProgress.secretsRequired - locationProgress.secretsFound;
                
                // Перевіряємо чи знайдено достатньо секретів для завершення локації
                if (GameProgress.Instance.CurrentRunSecrets >= secretsNeeded)
                {
                    shouldAutoEscape = true;
                    message = $"You found the final secret for this location!\n" +
                             $"Current run: {GameProgress.Instance.CurrentRunSecrets} secret(s)\n" +
                             $"This location will be: {totalPossible}/{locationProgress.secretsRequired} ✅\n\n" +
                             $"Time to escape!";
                }
                else
                {
                    message = $"You found a secret!\n" +
                             $"Current run: {GameProgress.Instance.CurrentRunSecrets} secret(s)\n" +
                             $"This location: {totalPossible}/{locationProgress.secretsRequired}\n" +
                             $"Need {secretsNeeded - GameProgress.Instance.CurrentRunSecrets} more to complete!";
                }
                break;

            case EventOutcome.OutcomeType.ItemReward:
                Debug.Log($"Item found: {outcome.itemReward.Name}. UI implementation pending.");
                ShowItemRewardPlaceholder(outcome.itemReward);
                return;
        }

        if (!string.IsNullOrEmpty(message))
        {
            // Створюємо дії для продовження
            List<UnityEvent> skipActions = new List<UnityEvent>();
            UnityEvent skipAction = new UnityEvent();
            
            if (shouldAutoEscape)
            {
                // Якщо досягли максимуму секретів - автоматична втеча
                skipAction.AddListener(() =>
                {
                    Debug.Log("Автоматичний початок втечі після завершення локації.");
                    StartReturnJourney();
                });
            }
            else
            {
                // Інакше продовжуємо дослідження
                skipAction.AddListener(() =>
                {
                    Debug.Log("The player finished viewing the event result.");
                    if (!_isReturning)
                    {
                        ShowPathSelection();
                    }
                });
            }
            skipActions.Add(skipAction);

            Debug.Log("Send text " + message);
            menuController.LocationUI.HideAll();
            menuController.LocationUI.ShowTextResultUI(skipActions, message);
        }
    }

    private void ShowItemRewardPlaceholder(Item itemReward)
    {
        Debug.Log($"Тут буде пізно UI для предмета: {itemReward.Name}.");

        menuController.LocationUI.HideAll();
        
        if (!_isReturning)
        {
            ShowPathSelection();
        }
    }

    private void ApplyNegativeEffect(int effectValue)
    {
        Debug.Log($"Гравець отримує негативний ефект: {effectValue}");
        Player.Instance.ApplyStatus(effectValue);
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
                // Час вийшов - провал забігу
                CompleteRun(false);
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

    private void CompleteRun(bool successful)
    {
        Debug.Log($"Завершення забігу. Успішно: {successful}");
        
        // Зупиняємо coroutine якщо він активний
        if (pathTraversalCoroutine != null)
        {
            StopCoroutine(pathTraversalCoroutine);
            pathTraversalCoroutine = null;
        }

        isRoundActive = false;

        // Зберігаємо прогрес
        GameProgress.Instance.CompleteCurrentRun(currentLocation, successful);

        if (successful)
        {
            // Успішний забіг - повертаємося в магазин
            ReturnToShop();
        }
        else
        {
            // Провал - показуємо екран програшу
            menuController.ShowLoseScreen();
            Debug.Log("Забіг провалено! Час завершився.");
        }
    }

    private void ReturnToShop()
    {
        Debug.Log("Повернення в магазин...");
        
        // Очищуємо стан раунду
        fullPath.Clear();
        _isReturning = false;
        currentLocation = null;

        // Перевіряємо чи гра завершена
        if (GameProgress.Instance.IsGameComplete())
        {
            ShowFinalVictory();
            return;
        }

        // Показуємо результати забігу
        ShowRunResults();
    }

    private void ShowRunResults()
    {
        List<UnityEvent> continueActions = new List<UnityEvent>();
        UnityEvent continueAction = new UnityEvent();
        continueAction.AddListener(() =>
        {
            Debug.Log("Гравець продовжує в магазині.");
            
            // Завантажуємо наступну локацію
            LoadNextLocation();
            
            // Оновлюємо магазин
            if (shopInstance != null)
            {
                shopInstance.UpdateAvailableItems();
            }
            
            // Показуємо магазин
            menuController.LocationUI.HideAll();
            menuController.GameShop.SetActive(true);
        });
        continueActions.Add(continueAction);

        string message = $"Run Complete!\n\n" +
                        $"Progress: {GameProgress.Instance.GetProgressString()}\n\n" +
                        $"You can now buy new items and continue your adventure!";

        menuController.LocationUI.ShowTextResultUI(continueActions, message);
    }

    private void ShowFinalVictory()
    {
        Debug.Log("ВСІ ЛОКАЦІЇ ЗАВЕРШЕНІ! ФІНАЛЬНА ПЕРЕМОГА!");
        
        menuController.LocationUI.HideAll();
        menuController.GameShop.SetActive(false);
        menuController.ShowWinScreen();
        
        // Можна додати спеціальне повідомлення про фінальну перемогу
    }
}
