using UnityEngine;
using System.Collections;

public class EnemySkillUser : MonoBehaviour
{
    [SerializeField] private EnemySkill[] skills;

    [SerializeField] private SpriteRenderer body;                            // 点滅させる体の絵
    [SerializeField] private Color windupColor = new Color(1f, 0.4f, 0.4f);  // 構え中の色

    public Rigidbody2D Rb { get; private set; }
    public bool IsUsingSkill { get; private set; } // スキル中かどうか
    public float[] nextUseTime; // スキルごとの次に使える時間
    public Transform Body => body.transform;
    private Hurtbox target;

    private Color baseColor; // 体の元の色（ボスごとに違うので覚えておく）

    private EnemyStatus status;
    public int Attack => status.Data.attack;



    PlayerStatus player;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        nextUseTime = new float[skills.Length];
        status = GetComponent<EnemyStatus>();
        baseColor = body.color;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<PlayerStatus>();
        if (player != null) target = player.GetComponentInChildren<Hurtbox>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsUsingSkill || target == null || player.IsDead) return;

        float dist = Vector2.Distance(transform.position, player.transform.position);

        for (int i = 0; i< skills.Length; i++)
        {
            if (Time.time >= nextUseTime[i] && dist <= skills[i].range)
            {
                StartCoroutine(UseSkill(i));
                break;
            }
        }
        

    }

    // どのスキルでも同じ流れ: 予兆　→　発動　→　硬直
    IEnumerator UseSkill(int i) {
        EnemySkill skill = skills[i];
        IsUsingSkill = true;
        Rb.linearVelocity = Vector2.zero; // 移動を止める

        yield return Windup(skill.windup); // 予兆
        yield return skill.Execute(this, target); // 発動
        yield return new WaitForSeconds(skill.recovery); // 硬直

        nextUseTime[i] = Time.time + skill.cooldown; // 次に使える時間を更新
        IsUsingSkill = false;
    }

    // 構えの間、赤と元の色を交互に点滅させる
    IEnumerator Windup(float time)
    {
        Vector3 baseScale = body.transform.localScale;
        float t = 0f;
        while (t < time)
        {
            float k = t / time; // 0 → 1 (構えの進み具合い)
            bool red = Mathf.FloorToInt(t / 0.08f) % 2 == 0; // 0.08秒ごとに切り替え
            body.color = red ? windupColor : baseColor;

            // 横に広がって、縦に縮む（最大 20%）
            body.transform.localScale = new Vector3(baseScale.x * (1f + 0.2f * k), baseScale.y * (1f - 0.2f * k), baseScale.z);

            t += Time.deltaTime;
            yield return null;
        }
        body.color = baseColor; // 元に戻す
        body.transform.localScale = baseScale; // 元に戻す
    }
}
