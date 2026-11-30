using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform aimPivot; // 剣を向ける回転の中心（AimPivot）
    [SerializeField] private Animator weaponAnimator; // 剣のAnimator
    [SerializeField] private Transform visual; // 体の見た目のオブジェクト
    [SerializeField] private PlayerWeapon playerWeapon; // プレイヤーの武器
    [SerializeField] private Animator slashAnimator; // 追加：斬撃エフェクトの Animator

    [SerializeField] private BoxCollider2D hitbox; // 剣の当たり判定（AttackHitBox）
    [SerializeField] private PlayerStatus status;

    // Action から使うための「窓口」（読むだけ）
    public Animator WeaponAnimator => weaponAnimator;
    public Animator SlashAnimator => slashAnimator;
    public BoxCollider2D Hitbox => hitbox;
    public Transform AimPivot => aimPivot;
    public PlayerStatus Status => status;
    public Vector2 AimDirection { get; private set; } // マウスの方向（魔法で使う）
    public Vector2 MouseWorld { get; private set; }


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
        AimDirection = dir.normalized;

        // 3. 算出したベクトルを、角度に変換
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //ラジアンを算出した後、度(°dgree)に変換

        // 4. AimPivotをその角度に合わせて回転
        aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        // 5. 剣が左にあるとき上下反転して、剣が逆さにならないようにする
        bool isLeft = dir.x < 0f;
        aimPivot.localScale = new Vector3(1f, isLeft ? -1f : 1f, 1f);


        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            WeaponData weapon = playerWeapon.CurrentWeapon;

            // 武器の「使ったときの動き」を実行する。使えたときだけクールタイムと向きを更新
            if (weapon.action != null && weapon.action.Use(this, weapon))
            {
                // クールタイムの設定
                nextAttackTime = Time.time + weapon.cooldown;
                //playerの向きの変更
                visual.localScale = new Vector3(isLeft ? -1f : 1f, 1f, 1f);
            }
        }

        // 他のScript(MagicAction)などでの使用用
        MouseWorld = mouseWorld;
    }
}
