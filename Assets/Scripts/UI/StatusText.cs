using TMPro;
using UnityEngine;

public class StatusText : MonoBehaviour
{
    [SerializeField] PlayerStatus status;
    [SerializeField] TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private Transform fillRootHp;
    [SerializeField] private Transform fillRootMp;
    [SerializeField] private PlayerWeapon playerWeapon;

    void OnEnable()
    {
        status.OnHpChanged += UpdateHpText; // OnHpChangedにUpdateHpBarを登録する
        status.OnMpChanged += UpdateMpText; // OnMpChangedにUpdateMpBarを登録する
        status.OnAttackChanged += UpdateAttackText; // OnAttackChangedにUpdateAttackTextを登録する
        playerWeapon.OnWeaponChanged += UpdateWeaponAttackText;
    }


    void OnDisable()
    {
        status.OnHpChanged -= UpdateHpText;　// OnHpChangedからUpdateHpBarを削除する
        status.OnMpChanged -= UpdateMpText; // OnMpChangedからUpdateMpBarを削除する
        status.OnAttackChanged -= UpdateAttackText; // OnAttackChangedからUpdateAttackTextを削除する
        playerWeapon.OnWeaponChanged -= UpdateWeaponAttackText;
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
        if (playerWeapon.CurrentWeapon == null) return;

        if (playerWeapon.CurrentWeapon.attack > 0) {
            attackText.text = $"ATK: {attack}(+{playerWeapon.CurrentWeapon.attack})"; // 攻撃力のテキストを更新する(+武器の攻撃力)
        }
        else
        {
            attackText.text = $"ATK: {attack}";
        }
        
    }

    void UpdateWeaponAttackText(WeaponData weaponData)
    {
        UpdateAttackText(status.Attack);
    }
}
