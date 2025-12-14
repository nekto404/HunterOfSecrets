using UnityEngine;

[CreateAssetMenu(fileName = "NewTile", menuName = "Tile")]
public class Tile : ScriptableObject
{
    public int id;                          // Унікальний ідентифікатор тайлу
    public string tileName;                 // Назва тайлу
    public Sprite sprite;                   // Спрайт для відображення
    public float travelTime;                // Час для проходження через тайл
    public int negativeEffect;              // Значення негативного ефекту тайлу
}
