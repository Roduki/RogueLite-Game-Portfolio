using System.Collections.Generic;
using UnityEngine;

// 部屋1つ分。出入口のふた（Block）を開ける役目
public class Room : MonoBehaviour
{
    [SerializeField] private GameObject blockUp;
    [SerializeField] private GameObject blockDown;
    [SerializeField] private GameObject blockLeft;
    [SerializeField] private GameObject blockRight;


    [Tooltip("出現ポイントをまとめた親（子の位置に敵が出る）")]
    [SerializeField] private Transform spawnPointsRoot;


    // dir の方向の出入口を開ける（ふたを消す）
    public void Open(Vector2Int dir)
    {
        GameObject block = null;
        if (dir == Vector2Int.up) block = blockUp;
        else if (dir == Vector2Int.down) block = blockDown;
        else if (dir == Vector2Int.left) block = blockLeft;
        else if (dir == Vector2Int.right) block = blockRight;

        if (block != null) block.SetActive(false);
    }

    public void DestroyRoom()
    {
        Destroy(gameObject);
    }



    // この階層の出現リストを使って、敵をランダムに出す
    public void SpawnEnemies(FloorData floor)
    {
        if (spawnPointsRoot == null || floor.enemyTable == null || floor.enemyTable.Length == 0) return;

        // 出現ポイントの候補を集める
        List<Transform> points = new List<Transform>();
        foreach (Transform p in spawnPointsRoot) points.Add(p);

        // 何体出すか（int の Random.Range は最大値を含まないので +1）
        int count = Random.Range(floor.enemiesPerRoom.x, floor.enemiesPerRoom.y + 1);
        count = Mathf.Min(count, points.Count); // ポイントの数より多くは出さない

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, points.Count);
            Transform point = points[index];
            points.RemoveAt(index); // 同じ場所に2体出ないように、使ったポイントは外す

            GameObject prefab = PickEnemy(floor.enemyTable);
            Instantiate(prefab, point.position, Quaternion.identity, transform); // 部屋の子にする
        }
    }

    // 重み付きで1体選ぶ（例：Slime 3, Bee 1 なら Slime が 3/4 の確率）
    GameObject PickEnemy(EnemySpawnEntry[] table)
    {
        int total = 0;
        foreach (EnemySpawnEntry e in table) total += e.weight;

        int r = Random.Range(0, total);
        foreach (EnemySpawnEntry e in table)
        {
            if (r < e.weight) return e.prefab;
            r -= e.weight;
        }
        return table[0].prefab; // ここには来ないはずの保険
    }


    // シーン上で出現ポイントを赤い丸で見えるようにする（ゲームには影響しない）
    void OnDrawGizmos()
    {
        if (spawnPointsRoot == null) return;
        Gizmos.color = Color.red;
        foreach (Transform p in spawnPointsRoot) Gizmos.DrawWireSphere(p.position, 0.4f);
    }
}
