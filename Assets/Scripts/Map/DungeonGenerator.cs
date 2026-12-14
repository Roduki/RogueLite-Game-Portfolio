using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [SerializeField] private Room startRoom;     // Lobby
    [SerializeField] private Room bossRoom;      // Room_Boss
    [SerializeField] private Room[] normalRooms; // Room_1 など（ランダムに選ぶ）
    [SerializeField] private int roomCount = 8;  // スタートとボスを含めた部屋の数
    [SerializeField] private int roomSize = 21;  // 部屋の大きさ（＝部屋どうしの間

    [SerializeField] private int seed = 0;       // 乱数の種（0ならランダム）

    private static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    private readonly List<Vector2Int> cells = new(); // 部屋があるマスのリスト(置いた順)

    private readonly Dictionary<Vector2Int, List<Vector2Int>> doors = new(); // マス → そのマスで開ける方向の辞書(リスト)

    private readonly Dictionary<Vector2Int, int> distance = new(); // マス → スタートから何部屋目か

    void Awake()
    {
        if (seed == 0) seed = Random.Range(1, int.MaxValue);
        Random.InitState(seed);
        Debug.Log("Dungeon seed: " + seed);

        BuildMap();
        SpawnRooms();
    }

    // 地図を作る
    void BuildMap()
    {
        // Lobby は上にしか出入口がないので、最初の部屋は必ず上
        Vector2Int start = Vector2Int.zero;
        AddCell(start, 0);
        AddCell(Vector2Int.up, 1); // スタートから上に一部屋目を追加
        Connect(start, Vector2Int.up); // スタートと一部屋目をつなぐ

        int tries = 0;
        while(cells.Count < roomCount && tries < 1000)
        {
            tries++;

            // 部屋を一つランダムに選ぶ(0番=スタートからは伸ばさない)
            Vector2Int from = cells[Random.Range(1, cells.Count)]; // 1番目以降の部屋からランダムに選ぶ
            Vector2Int next = from + Dirs[Random.Range(0, Dirs.Length)]; // 選んだ部屋の隣のマスから次に部屋を置くマスを選ぶ

            if (doors.ContainsKey(next)) continue; // すでに部屋がある　-> cells.Contains(next)でももちろん大丈夫だが、Listなのでキーから探しに行くDictionaryより遅くなる
            if (CountNeighbors(next) > 1) continue; // 周りに部屋が多すぎる(固まり防止)

            AddCell(next, distance[from] + 1);
            Connect(from, next);
        }

        if (cells.Count < roomCount) Debug.LogWarning("部屋を " + roomCount + " 個置けませんでした: " + cells.Count);

    }

    // ②③ 部屋を置く
    void SpawnRooms()
    {
        // スタートから一番遠いマスをボス部屋にする
        Vector2Int boss = cells[1];
        foreach (Vector2Int c in cells)
        {
            if (distance[c] > distance[boss]) boss = c;
        }


        foreach (Vector2Int c in cells)
        {
            Room prefab;
            if (c == Vector2Int.zero) prefab = startRoom;
            else if (c == boss) prefab = bossRoom;
            else prefab = normalRooms[Random.Range(0, normalRooms.Length)];

            Vector3 pos = new Vector3(c.x * roomSize, c.y * roomSize, 0);
            Room room = Instantiate(prefab, pos, Quaternion.identity, transform);
            room.name = prefab.name + " " + c;

            foreach (Vector2Int dir in doors[c]) room.Open(dir);
        }
    }

    void AddCell(Vector2Int c, int dist)
    {
        cells.Add(c);
        doors[c] = new List<Vector2Int>();
        distance[c] = dist;
    }

    // a と b をつなぐ (お互いの方向を記録する)
    void Connect(Vector2Int a, Vector2Int b)
    {
        doors[a].Add(b - a);
        doors[b].Add(a - b);
    }

    int CountNeighbors(Vector2Int c)
    {
        int n = 0;
        foreach (Vector2Int d in Dirs)
        {
            if (doors.ContainsKey(c + d)) n++;
        }
        return n;
    }
}
