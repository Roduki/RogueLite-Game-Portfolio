using UnityEngine;

// ボス部屋：ボスが倒れたら、階段を出す
public class BossRoom : MonoBehaviour
{
    [Header("ボス部屋")]
    [Tooltip("この部屋のボス（倒すと階段が出る）")]
    [SerializeField] private EnemyStatus boss;

    [Tooltip("次の階層への階段（最初はオフにしておく）")]
    [SerializeField] private GameObject stairs;

    void OnEnable()
    {
        boss.OnDied += HandleBossDied;
    }

    void OnDisable()
    {
        // ボスが先に消えている（Destroy 済み）ときは、外す必要がない
        if (boss != null) boss.OnDied -= HandleBossDied;
    }

    // ボスが死んだときに呼ばれる
    void HandleBossDied(EnemyStatus deadBoss)
    {
        stairs.SetActive(true);
    }
}
