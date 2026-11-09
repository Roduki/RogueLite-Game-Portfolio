using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform aimPivot; // 剣を向ける回転の中心（AimPivot）
    [SerializeField] private Animator weaponAnimator; // 剣のAnimator
    [SerializeField] private Transform visual; // 体の見た目のオブジェクト
    [SerializeField] private PlayerWeapon playerWeapon; // プレイヤーの武器

    private float nextAttackTime; // 次に攻撃できる時刻

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 1. マウスの位置を、画面の座標からゲームの世界の座標に変換する
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);

        // 2. AimPivotから見た、マウスの方向
        Vector2 dir = mouseWorld - (Vector2)aimPivot.position;

        // 3. 算出したベクトルを、角度に変換
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //ラジアンを算出した後、度(°dgree)に変換

        // 4. AimPivotをその角度に合わせて回転
        aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        // 5. 剣が左にあるとき上下反転して、剣が逆さにならないようにする
        bool isLeft = dir.x < 0f;
        aimPivot.localScale = new Vector3(1f, isLeft ? -1f : 1f, 1f);


        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            // 攻撃アニメーションを再生する
            weaponAnimator.SetTrigger("Attack");
            // 次に攻撃できる時刻を更新する
            nextAttackTime = Time.time + playerWeapon.CurrentWeapon.cooldown;

            //playerの向きの変更
            visual.localScale = new Vector3(isLeft ? -1f : 1f, 1f, 1f);
        }
    }
}
