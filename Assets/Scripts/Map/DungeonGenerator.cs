using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    [Header("階層")]
    [Tooltip("[0] = 1階、[1] = 2階…。クリア画面に行かず、万一、用意した数より深い階層に行ってしまった場合、最後のものを使う")]
    [SerializeField] private FloorData[] floorData; // 階層ごとの部屋の種類などのデータ

    [SerializeField] private int roomSize = 21;  // 部屋の大きさ（＝部屋どうしの間)

    [SerializeField] private int seed = 0;       // 乱数の種（0ならランダム）


    [Tooltip("プレイヤー（次の階層でスタート地点に戻すため）")]
    [SerializeField] private Rigidbody2D player;


    [Header("暗転")]
    [SerializeField] private CanvasGroup blackoutOverlay;
    [SerializeField] private TextMeshProUGUI floorText;

    [SerializeField] private float fadeTime = 1f;


    private int floor = 1;          // 今の階層
    private bool changingFloor;     // 作り直し中か（2回呼ばれないように）


    private static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    private readonly List<Vector2Int> cells = new(); // 部屋があるマスのリスト(置いた順)

    private readonly Dictionary<Vector2Int, List<Vector2Int>> doors = new(); // マス → そのマスで開ける方向の辞書(リスト)

    private readonly Dictionary<Vector2Int, int> distance = new(); // マス → スタートから何部屋目か

    FloorData CurrentFloor => floorData[Mathf.Min(floor - 1, floorData.Length - 1)];

    // 全部の階層をクリアしたときのお知らせ
    public event System.Action OnAllFloorsCleared;

    // 今が最後の階層か（floorData の数 = 用意した階層の数）
    public bool IsLastFloor => floor >= floorData.Length;

    void Awake()
    {
        if (seed == 0) seed = Random.Range(1, int.MaxValue);
        Random.InitState(seed);
        Debug.Log("Dungeon seed: " + seed);

        Generate();
    }

    // 地図を作って、部屋を置く
    void Generate()
    {
        // 前の階層の地図を消す（残っていると「もう部屋がある」と判断されて置けない）
        cells.Clear();
        doors.Clear();
        distance.Clear();

        BuildMap();
        SpawnRooms();
    }


    // 地図を作る
    void BuildMap()
    {
        int count = CurrentFloor.roomCount;

        // Lobby は上にしか出入口がないので、最初の部屋は必ず上
        Vector2Int start = Vector2Int.zero;
        AddCell(start, 0);
        AddCell(Vector2Int.up, 1); // スタートから上に一部屋目を追加
        Connect(start, Vector2Int.up); // スタートと一部屋目をつなぐ

        int tries = 0;
        while(cells.Count < count && tries < 1000)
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

        if (cells.Count < count) Debug.LogWarning("部屋を " + count + " 個置けませんでした: " + cells.Count);

    }

    // 部屋を置く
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
            if (c == Vector2Int.zero) prefab = CurrentFloor.startRoom;
            else if (c == boss) prefab = CurrentFloor.bossRoom;
            else prefab = CurrentFloor.normalRooms[Random.Range(0, CurrentFloor.normalRooms.Length)];

            Vector3 pos = new Vector3(c.x * roomSize, c.y * roomSize, 0);
            Room room = Instantiate(prefab, pos, Quaternion.identity, transform);
            room.name = prefab.name + " " + c;

            foreach (Vector2Int dir in doors[c]) room.Open(dir);
            

            // 通常部屋だけ敵を出す（スタートとボス部屋には出さない）
            if (c != Vector2Int.zero && c != boss) room.SpawnEnemies(CurrentFloor);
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

    // 次の階層へ
    public void NextFloor()
    {
        if (changingFloor) return; // 作り直し中なら無視

        // 最後の層なら、次の層へ行かず、「仮クリア」画面へ
        if (IsLastFloor)
        {
            changingFloor = true;
            OnAllFloorsCleared?.Invoke();
            return;
        }

        StartCoroutine(NextFloorRoutine());
    }

    IEnumerator NextFloorRoutine()
    {
        changingFloor = true;
        yield return Fade(0f, 1f); // 暗くする
        floor++;
        Debug.Log("階層: " + floor);
        yield return DisplayText();


        // 現在ある全ての部屋を消す
        Room[] rooms = GetComponentsInChildren<Room>();
        foreach (Room room in rooms)
        {
            room.DestroyRoom();
        }

        // 1フレーム待つ（Destroy が実行されるのを待つ）
        yield return null;

        // 部屋の再生成
        Generate();

        // プレイヤーをスタート地点に戻す
        player.position = Vector2.zero; // 物理的な位置をすぐに移動
        player.transform.position = Vector2.zero; // 見た目の位置
        player.linearVelocity = Vector2.zero;

        yield return Fade(1f, 0f); // 明るくする
        changingFloor = false;
    }


    // from から to へ徐々に透明度を変化する
    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            blackoutOverlay.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        blackoutOverlay.alpha = to;
    }

    IEnumerator DisplayText()
    {
        floorText.text = $"Floor {floor}";
        yield return new WaitForSecondsRealtime(1.5f);
        floorText.text = "";
    }
}
