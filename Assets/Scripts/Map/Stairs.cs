using UnityEngine;

public class Stairs : MonoBehaviour
{
    private bool used; // 一度使ったら反応しない

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        // 当たったのがプレイヤーか（コライダーが子にあってもいいように親もたどる）
        if (other.GetComponentInParent<PlayerStatus>() == null) return;

        used = true;

        // 部屋は Dungeon の子として作られるので、親をたどれば DungeonGenerator が見つかる
        DungeonGenerator dungeon = GetComponentInParent<DungeonGenerator>();
        dungeon.NextFloor();
    }

}
