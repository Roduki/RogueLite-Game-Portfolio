using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerStatus : MonoBehaviour
{
    public event System.Action<int, int> OnHpChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する
    public event System.Action<int> OnAttackChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する

    [SerializeField] private int hp;
    [SerializeField] private int maxHp;
    [SerializeField]  int attack;
    [SerializeField] private GameObject statusCanvas;

    public int Attack => attack;

    bool statusOpening = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHp;
        OnHpChanged?.Invoke(hp, maxHp);
        OnAttackChanged?.Invoke(attack);
    }

    // Update is called once per frame
    void Update()
    {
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
        hp = Mathf.Max(hp - damage, 0);
        OnHpChanged?.Invoke(hp, maxHp); // OnHpChangedが登録されていれば登録してる関数を実行する
    }
}
