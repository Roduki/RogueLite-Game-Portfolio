using TMPro;
using UnityEngine;

public class StatusText : MonoBehaviour
{
    [SerializeField] PlayerStatus status;
    [SerializeField] TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private Transform fillRoot;

    void OnEnable()
    {
        status.OnHpChanged += UpdateHpText; // OnHpChangedにUpdateHpBarを登録する
        status.OnAttackChanged += UpdateAttackText; // OnAttackChangedにUpdateAttackTextを登録する
    }


    void OnDisable()
    {
        status.OnHpChanged -= UpdateHpText;　// OnHpChangedからUpdateHpBarを削除する
    }


    void UpdateHpText(int hp, int maxHp)
    {
        hpText.text = $"HP: {hp}/{maxHp}"; // HPのテキストを更新する

        //HPバーの更新
        float rate = (float)hp / maxHp;
        fillRoot.localScale = new Vector3(rate, fillRoot.localScale.y, fillRoot.localScale.z);
    }

    void UpdateAttackText(int attack)
    {
        attackText.text = $"ATK: {attack}"; // 攻撃力のテキストを更新する
    }
}
