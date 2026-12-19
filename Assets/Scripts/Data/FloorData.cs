using UnityEngine;

// 出現リストの1行分（どの敵が、どれくらい出やすいか）
[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject prefab;          // 出す敵のプレハブ
    [Min(1)] public int weight = 1;    // 出やすさ（大きいほど出やすい）
}

[CreateAssetMenu(menuName = "Dungeon/FloorData")]
public class FloorData : ScriptableObject
{
    [Tooltip("この階層の部屋の数（スタートとボスを含む）")]
    public int roomCount = 6;

    [Tooltip("この階層のロビー部屋（上にだけ出入口があり、(0,0) が部屋の中にあること）")]
    public Room startRoom;

    [Tooltip("この階層で出る通常部屋")]
    public Room[] normalRooms;

    [Tooltip("この階層のボス部屋")]
    public Room bossRoom;

    [Header("敵のランダム出現")]
    [Tooltip("この階層の通常部屋に出る敵と、その出やすさ")]
    public EnemySpawnEntry[] enemyTable;

    [Tooltip("1部屋に出る敵の数（最小, 最大）")]
    public Vector2Int enemiesPerRoom = new Vector2Int(2, 4);
}