using System.Collections;
using UnityEngine;

// 敵がダメージを受けたら、一瞬だけ半透明になる
public class EnemyHitFlash : MonoBehaviour
{
    [Header("被弾の反応")]
    [Tooltip("Body の SpriteRenderer")]
    [SerializeField] private SpriteRenderer body;

    [Tooltip("当たった瞬間の色（a が小さいほど透ける）")]
    [SerializeField] private Color hitColor = new Color(1f, 1f, 1f, 0.3f);

    [Tooltip("色が変わっている時間（秒）")]
    [SerializeField] private float flashTime = 0.1f;

    private EnemyStatus status;
    private Color baseColor; // 体の元の色（ボスごとに違うので覚えておく）

    void Awake()
    {
        status = GetComponent<EnemyStatus>();
        baseColor = body.color;
    }
    void OnEnable() { status.OnDamaged += HandleDamaged; }
    void OnDisable() { status.OnDamaged -= HandleDamaged; }

    void HandleDamaged()
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        body.color = hitColor;
        yield return new WaitForSeconds(flashTime);
        body.color = baseColor;
    }
}
