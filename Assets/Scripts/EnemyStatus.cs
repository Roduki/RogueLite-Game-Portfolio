using System.Runtime.CompilerServices;
using UnityEngine;


public class EnemyStatus : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    public event System.Action<int, int> OnHpChanged; // お知らせの窓口(メソッドを登録するための変数)を用意する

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
        if(UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame) 
        {
            TakeDamage(1);
        }
    }

    //ダメージを受けたとき
    public void TakeDamage(int damage)
    {
        hp = Mathf.Max(hp - damage, 0);
        OnHpChanged?.Invoke(hp, maxHp);
        if (hp == 0) Destroy(gameObject);
    }
}
