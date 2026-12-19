using UnityEngine;

// 背景の1層：左へ流れ続け、絵1枚分進んだら元に戻る（つなぎ目は見えない）
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("流れる速さ（1秒に進むマス数）。奥ほど小さくする")]
    [SerializeField] private float speed = 0.5f;

    private Vector3 startPos;
    private float width; // 絵1枚分の横幅

    void Awake()
    {
        startPos = transform.position;
        width = GetComponent<SpriteRenderer>().sprite.bounds.size.x;
    }

    void Update()
    {
        float x = Mathf.Repeat(Time.time * speed, width);
        transform.position = startPos + Vector3.left * x;
    }
}
