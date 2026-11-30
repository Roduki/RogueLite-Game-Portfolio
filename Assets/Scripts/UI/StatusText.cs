using TMPro;
using UnityEngine;

public class StatusText : MonoBehaviour
{
    [SerializeField] PlayerStatus status;
    [SerializeField] TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private Transform fillRootHp;
    [SerializeField] private Transform fillRootMp;

    void OnEnable()
    {
        status.OnHpChanged += UpdateHpText; // OnHpChangedにUpdateHpBarを登録する
        status.OnMpChanged += UpdateMpText; // OnMpChangedにUpdateMpBarを登録する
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
        fillRootHp.localScale = new Vector3(rate, fillRootHp.localScale.y, fillRootHp.localScale.z);
    }

    void UpdateMpText(float mp, float maxMp)
    {
        //MPバーの更新
        float rate = (float)mp / maxMp;
        fillRootMp.localScale = new Vector3(rate, fillRootMp.localScale.y, fillRootMp.localScale.z);
    }

    void UpdateAttackText(int attack)
    {
        attackText.text = $"ATK: {attack}"; // 攻撃力のテキストを更新する
    }
}
