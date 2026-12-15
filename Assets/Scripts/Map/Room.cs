using UnityEngine;

// 部屋1つ分。出入口のふた（Block）を開ける役目
public class Room : MonoBehaviour
{
    [SerializeField] private GameObject blockUp;
    [SerializeField] private GameObject blockDown;
    [SerializeField] private GameObject blockLeft;
    [SerializeField] private GameObject blockRight;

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
}
