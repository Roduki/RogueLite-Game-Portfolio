using UnityEngine;
using System.Collections;

public class EnemySkillUser : MonoBehaviour
{
    [SerializeField] private EnemySkill[] skills;

    public Rigidbody2D Rb { get; private set; }
    public bool IsUsingSkill { get; private set; } // スキル中かどうか
    public float[] nextUseTime; // スキルごとの次に使える時間
    private Hurtbox target;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        nextUseTime = new float[skills.Length];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerStatus player = FindAnyObjectByType<PlayerStatus>();
        if (player != null) target = player.GetComponentInChildren<Hurtbox>();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsUsingSkill || target == null) return;

        float dist = Vector2.Distance(transform.position, target.Center);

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

        yield return new WaitForSeconds(skill.windup); // 予兆
        yield return skill.Execute(this, target); // 発動
        yield return new WaitForSeconds(skill.recovery); // 硬直

        nextUseTime[i] = Time.time + skill.cooldown; // 次に使える時間を更新
        IsUsingSkill = false;
    }
}
