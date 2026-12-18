using System.Collections;
using UnityEngine;

// プレイヤーがダメージを受けたら、無敵の間だけ点滅する
public class PlayerHitsFlash : MonoBehaviour
{
    [Header("点滅")]
    [Tooltip("点滅の速さ（秒）。小さいほど速く点滅する")]
    [SerializeField] private float blinkInterval = 0.1f;

    private PlayerStatus status;
    private SpriteRenderer[] renderers;   // 体・鎧・兜など、全部の絵

    void Awake()
    {
        status = GetComponent<PlayerStatus>();
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    void OnEnable() { status.OnDamaged += HandleDamaged; }
    void OnDisable() { status.OnDamaged -= HandleDamaged; }

    void HandleDamaged()
    {
        StopAllCoroutines(); // 点滅中にまた当たったら、最初からやり直す
        StartCoroutine(Blink(status.InvincibleTime));
    }

    IEnumerator Blink(float time)
    {
        float t = 0f;
        bool visible = true;
        while (t < time)
        {
            visible = !visible;
            SetVisible(visible);
            yield return new WaitForSeconds(blinkInterval);
            t += blinkInterval;
        }
        SetVisible(true);
    }


    void SetVisible(bool visible)
    {
        foreach (SpriteRenderer r in renderers) r.enabled = visible;
    }
}
