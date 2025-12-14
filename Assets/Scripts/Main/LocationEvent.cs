using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class EventOutcome
{
    public string description;                   // Опис результату для користувача
    [Range(0, 100)]
    public int chance;                           // Шанс на результат (у відсотках)

    public enum OutcomeType
    {
        Coins,                                   
        StatusEffect,                            
        ItemReward,  
        SecretFounded,
        TimeLose
    }

    public OutcomeType outcomeType;              // Тип наслідку
    public int value;
    public int effectType;
    public Item itemReward;                      // Предмет у разі нагороди (необов'язково)

    public EventOutcome(string description, int chance, OutcomeType outcomeType, int value, Item item = null, int effectType = 0)
    {
        this.description = description;
        this.chance = chance;
        this.outcomeType = outcomeType;
        this.value = value;
        this.itemReward = item;
        this.effectType = effectType;
    }
}

[CreateAssetMenu(fileName = "NewLocationEvent", menuName = "Location Event")]
public class LocationEvent : ScriptableObject
{
    public string eventName;                           // Назва події
    [TextArea]
    public string description;                         // Опис події
    public Sprite spriteOriginal;                      // Спрайт для відображення візуальної події
    public Sprite spriteAlter;                         // Спрайт для відображення альтернативної події
    [Range(0, 100)]
    public int successChance;                          // Відсоток шансу на успіх в інтеракції (0-100)

    public List<EventOutcome> rewards;                 // Список можливих нагород у разі успіху
    public List<EventOutcome> penalties;               // Список можливих покарань у разі провалу

    // Метод для отримання випадкової нагороди
    public EventOutcome GetRandomReward()
    {
        return GetRandomOutcome(rewards);
    }

    // Метод для отримання випадкового покарання
    public EventOutcome GetRandomPenalty()
    {
        return GetRandomOutcome(penalties);
    }

    // Допоміжний метод для вибору випадкового наслідку
    private EventOutcome GetRandomOutcome(List<EventOutcome> outcomes)
    {
        int totalChance = 0;
        foreach (var outcome in outcomes)
            totalChance += outcome.chance;

        int randomValue = UnityEngine.Random.Range(0, totalChance);
        int accumulatedChance = 0;

        foreach (var outcome in outcomes)
        {
            accumulatedChance += outcome.chance;
            if (randomValue < accumulatedChance)
                return outcome;
        }
        return null; // Повертає null, якщо список outcomes порожній або інші помилки
    }
}
