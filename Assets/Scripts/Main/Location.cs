using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Path
{
    public int[] pathSteps = new int[5]; // Масив з 5 індексами для конкретного шляху
}

[CreateAssetMenu(fileName = "NewLocation", menuName = "Game/Location")]
public class Location : ScriptableObject
{
    [Header("Загальні параметри локації")]
    public string locationName;                // Назва локації
    [TextArea]
    public string description;                 // Опис локації
    public Sprite locationSprite;              // Спрайт локації

    [Header("Налаштування подорожування")]
    [Tooltip("Час на подорожування для кожного рівня гравця від 1 до 5")]
    public int[] travelTimes = new int[5];     // Час подорожування для кожного рівня гравця

    [Header("Події на локації")]
    public List<LocationEvent> events;         // Список можливих подій
    public List<Path> paths = new List<Path>(); // Список шляхів, які можуть бути у подорожувальній мережі Path

    // Метод для отримання двох випадкових шляхів
    public List<Path> GetTwoRandomPaths()
    {
        if (paths.Count < 2)
        {
            Debug.LogWarning("Недостатньо шляхів для вибору двох випадкових.");
            return paths;
        }

        // Вибір двох випадкових шляхів
        int firstPathIndex = Random.Range(0, paths.Count);
        int secondPathIndex;
        do
        {
            secondPathIndex = Random.Range(0, paths.Count);
        } while (secondPathIndex == firstPathIndex);

        return new List<Path> { paths[firstPathIndex], paths[secondPathIndex] };
    }
}
