using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemy Data")]

public class EnemyData : ScriptableObject
{
    public string enemyName;
    public Sprite enemySprite;
    public float health;
    public float attack;
    public float defense;
}
