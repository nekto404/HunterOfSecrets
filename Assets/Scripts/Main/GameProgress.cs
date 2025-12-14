using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LocationProgress
{
    public Location location;
    public int secretsFound; // Скільки секретів знайдено на цій локації
    public int secretsRequired; // Скільки потрібно всього (зазвичай 3)
    
    public bool IsCompleted => secretsFound >= secretsRequired;
    
    public LocationProgress(Location loc, int required = 3)
    {
        location = loc;
        secretsFound = 0;
        secretsRequired = required;
    }
}

public class GameProgress
{
    private static GameProgress _instance;
    public static GameProgress Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameProgress();
            }
            return _instance;
        }
    }

    // Прогрес по всіх локаціях
    public Dictionary<string, LocationProgress> LocationProgresses { get; private set; }
    
    // Загальний прогрес
    public int TotalSecretsFound { get; private set; }
    public int TotalSecretsRequired { get; private set; }
    
    // Поточна спроба
    public int CurrentRunSecrets { get; set; } // Секрети знайдені в поточному забігу
    
    private GameProgress()
    {
        LocationProgresses = new Dictionary<string, LocationProgress>();
        TotalSecretsFound = 0;
        TotalSecretsRequired = 0;
        CurrentRunSecrets = 0;
    }

    public static void InitializeInstance()
    {
        if (_instance == null)
        {
            _instance = new GameProgress();
        }
    }

    public void Initialize(Location[] allLocations, int secretsPerLocation = 3)
    {
        LocationProgresses.Clear();
        TotalSecretsFound = 0;
        TotalSecretsRequired = allLocations.Length * secretsPerLocation;
        CurrentRunSecrets = 0;

        foreach (var location in allLocations)
        {
            LocationProgresses[location.locationName] = new LocationProgress(location, secretsPerLocation);
        }

        Debug.Log($"GameProgress ініціалізовано: {allLocations.Length} локацій, по {secretsPerLocation} секретів = {TotalSecretsRequired} всього");
    }

    public LocationProgress GetLocationProgress(Location location)
    {
        if (location == null) return null;
        
        if (LocationProgresses.ContainsKey(location.locationName))
        {
            return LocationProgresses[location.locationName];
        }
        return null;
    }

    public void AddSecretToCurrentRun()
    {
        CurrentRunSecrets++;
        Debug.Log($"Знайдено секрет в поточному забігу: {CurrentRunSecrets}");
    }

    public void CompleteCurrentRun(Location location, bool successful)
    {
        if (!successful || location == null)
        {
            Debug.Log("Забіг провалено, прогрес не зберігається.");
            CurrentRunSecrets = 0;
            return;
        }

        var progress = GetLocationProgress(location);
        if (progress != null)
        {
            int secretsBefore = progress.secretsFound;
            progress.secretsFound += CurrentRunSecrets;
            
            // Обмежуємо максимум
            if (progress.secretsFound > progress.secretsRequired)
            {
                progress.secretsFound = progress.secretsRequired;
            }

            int secretsAdded = progress.secretsFound - secretsBefore;
            TotalSecretsFound += secretsAdded;

            Debug.Log($"Локація '{location.locationName}': було {secretsBefore}, додано {secretsAdded}, стало {progress.secretsFound}/{progress.secretsRequired}");
            Debug.Log($"Загальний прогрес: {TotalSecretsFound}/{TotalSecretsRequired}");
        }

        CurrentRunSecrets = 0;
    }

    public Location GetNextIncompleteLocation()
    {
        foreach (var kvp in LocationProgresses)
        {
            if (!kvp.Value.IsCompleted)
            {
                return kvp.Value.location;
            }
        }
        return null; // Всі локації завершені
    }

    public bool IsGameComplete()
    {
        return TotalSecretsFound >= TotalSecretsRequired;
    }

    public void Reset()
    {
        foreach (var progress in LocationProgresses.Values)
        {
            progress.secretsFound = 0;
        }
        TotalSecretsFound = 0;
        CurrentRunSecrets = 0;
        Debug.Log("GameProgress скинуто.");
    }

    public string GetProgressString()
    {
        return $"{TotalSecretsFound}/{TotalSecretsRequired} секретів знайдено";
    }

    public string GetLocationProgressString(Location location)
    {
        var progress = GetLocationProgress(location);
        if (progress != null)
        {
            return $"{progress.secretsFound}/{progress.secretsRequired}";
        }
        return "0/0";
    }
}
