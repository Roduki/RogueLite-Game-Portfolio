using UnityEngine;
using UnityEngine.EventSystems;

// マウスを乗せると、なめらかに少し大きくなる
public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("マウスを乗せたときの大きさ（1 = 元の大きさ）")]
    [SerializeField] private float hoverScale = 1.1f;

    [Tooltip("大きさが変わる速さ")]
    [SerializeField] private float speed = 12f;

    private float target = 1f;

    public void OnPointerEnter(PointerEventData e) => target = hoverScale;
    public void OnPointerExit(PointerEventData e) => target = 1f;

    void OnDisable()
    {
        target = 1f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        // timeScale が 0 の画面（クリア画面など）でも動くように unscaled を使う
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, speed * Time.unscaledDeltaTime);
    }
}
