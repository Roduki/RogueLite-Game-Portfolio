using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerStatus : MonoBehaviour, IDamageable
{
    public event System.Action<int, int> OnHpChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する
    public event System.Action<float, float> OnMpChanged; // MP が変わったときのお知らせ（UI 用）
    public event System.Action<int> OnAttackChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する


    [SerializeField] private int hp;
    [SerializeField] private int maxHp;
    [SerializeField] int attack;
    [SerializeField] private GameObject statusCanvas;
    [SerializeField] private float mp;
    [SerializeField] private float maxMp;
    [SerializeField] private float mpRegenPerSecond = 5f; // 1秒あたりの回復量

    public int Attack => attack;
    public float Mp => mp;
    public float MaxMp => maxMp;

    bool statusOpening = false;

    public event System.Action OnDied;          // 死んだときのお知らせ（1回だけ）
    public bool IsDead { get; private set; }    // もう死んでいるか


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHp;
        OnHpChanged?.Invoke(hp, maxHp);

        OnAttackChanged?.Invoke(attack);

        mp = maxMp;
        OnMpChanged?.Invoke(mp, maxMp);
    }

    // Update is called once per frame
    void Update()
    {
        if (mp < maxMp)
        {
            mp = Mathf.Min(mp + mpRegenPerSecond * Time.deltaTime, maxMp);
            OnMpChanged?.Invoke(mp, maxMp);
        }

        var kb = Keyboard.current;

        // キーボードが見つからないとき
        if (kb == null) return;

        // Tabキーが押されたときステータス画面を開く
        if (kb.tabKey.wasPressedThisFrame)
        {
            if (statusOpening)
            {
                statusOpening = false;
                statusCanvas.SetActive(false);
            }
            else
            {
                statusOpening = true;
                statusCanvas.SetActive(true);

                // ステータスを開くときステータスの値を更新
                OnHpChanged?.Invoke(hp, maxHp);
            }
        }

        // スペースキーが押されたときダメージを受ける(テスト用)
        if (kb.spaceKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }

    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        hp = Mathf.Max(hp - damage, 0);
        OnHpChanged?.Invoke(hp, maxHp); // OnHpChangedが登録されていれば登録してる関数を実行する

        if (hp == 0)
        {
            IsDead = true;
            OnDied?.Invoke();
        }
    }

    // MP を消費する（消費できれば true、足りなければ false を返す）
    public bool TryUseMp(float cost)
    {
        if (mp < cost) return false;
        mp -= cost;
        OnMpChanged?.Invoke(mp, maxMp);
        return true;
    }
}
