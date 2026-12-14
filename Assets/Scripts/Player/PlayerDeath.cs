using UnityEngine;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private PlayerStatus status;
    [SerializeField] private Transform visual;              // 倒す見た目（Visual）
    [SerializeField] private SpriteRenderer bodyRenderer;   // 体の絵（Body）
    [SerializeField] private Animator bodyAnimator;         // 体のアニメーション（Body）
    [SerializeField] private GameObject aimPivot;           // 武器と斬撃（AimPivot）
    [SerializeField] private MonoBehaviour[] disableOnDeath; // 止めるスクリプト（Player、PlayerAttack、Inventory）
    [SerializeField] private float fallTime = 0.8f;          // 倒れるのにかかる時間（実際の秒数）

    void OnEnable() { status.OnDied += HandleDied; }
    void OnDisable() { status.OnDied -= HandleDied; }

    void HandleDied()
    {
        //1. 操作を止める
        foreach (MonoBehaviour m in disableOnDeath)
        {
            m.enabled = false;
        }

        // 2. 動きと当たり判定を止める（子の Hurtbox も一緒に止まる → 弾がすり抜ける）
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;　// 物理演算の一時停止

        // 3. 武器を消して、歩きアニメを止める
        aimPivot.SetActive(false);
        bodyAnimator.enabled = false;

        // 4. 倒れる
        StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        // 向いている方向の「後ろ」に倒れる（右向きなら左へ、左向きなら右へ）
        float target = 90f * Mathf.Sign(visual.localScale.x);

        float t = 0f;
        while(t < fallTime)
        {
            t += Time.unscaledDeltaTime; // スローの影響を受けない時間

            float k = Mathf.Clamp01(t / fallTime); 

            k = k * k; // 最初ゆっくり、最後に速く(ドサッと重さが出る)

            visual.localRotation = Quaternion.Euler(0f, 0f, target * k);

            yield return null;
        }

        bodyRenderer.color = new Color(0.6f, 0.6f, 0.6f, 1f); // 少し暗くする
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
