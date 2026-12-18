using System.Runtime.CompilerServices;
using UnityEngine;


public class EnemyStatus : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyData data;
    public EnemyData Data => data;
    public event System.Action<int, int> OnHpChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する

    public event System.Action OnDamaged;   // ダメージを受けたときのお知らせ

    // 死んだときのお知らせ（1回だけ）。誰が死んだか分かるように、自分（EnemyStatus）を渡す
    public event System.Action<EnemyStatus> OnDied;

    // もう死んでいるか（外からは読むだけ）
    public bool IsDead { get; private set; }


    int hp;
    int maxHp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHp = data.maxHp;
        hp = data.hp;
        OnHpChanged?.Invoke(hp, maxHp);
    }

    // Update is called once per frame
    void Update()
    {

    }

    //ダメージを受けたとき
    public bool TakeDamage(int damage)
    {
        if (IsDead) return false; // すでに死んでいるなら何もしない

        hp = Mathf.Max(hp - damage, 0);
        OnHpChanged?.Invoke(hp, maxHp);
        OnDamaged?.Invoke();
        if (hp == 0)
        {
            IsDead = true;
            OnDied?.Invoke(this);
            Destroy(gameObject);
        }
        return true;
    }
}
