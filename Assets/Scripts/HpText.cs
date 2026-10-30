using TMPro;
using UnityEngine;

public class HpText : MonoBehaviour
{
    [SerializeField] PlayerStatus status;
    [SerializeField] TextMeshProUGUI hpText;

    void OnEnable()
    {
        status.OnHpChanged += UpdateHpText; // OnHpChangedにUpdateHpBarを登録する
    }


    void OnDisable()
    {
        status.OnHpChanged -= UpdateHpText;　// OnHpChangedからUpdateHpBarを削除する
    }

    void UpdateHpText(int hp, int maxHp) => hpText.text = $"HP: {hp}/{maxHp}"; // HPのテキストを更新する

}
