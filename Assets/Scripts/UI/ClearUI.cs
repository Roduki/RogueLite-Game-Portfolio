using UnityEngine;
using System.Collections;

public class ClearUI : MonoBehaviour
{
    [SerializeField] private DungeonGenerator dungeon;
    [SerializeField] private CanvasGroup overlay;      // 画面を暗くする黒い板
    [SerializeField] private CanvasGroup messageText;  // "Thank you for playing!" など
    [SerializeField] private CanvasGroup titleButton;  // タイトルへ戻るボタン


    void Awake()
    {
        Hide(overlay);
        Hide(messageText);
        Hide(titleButton);
    }

    void OnEnable() { dungeon.OnAllFloorsCleared += HandleCleared; }
    void OnDisable() { dungeon.OnAllFloorsCleared -= HandleCleared; }


    void HandleCleared()
    {
        StartCoroutine(ClearSequence());
    }

    IEnumerator ClearSequence()

    {

        yield return Fade(overlay, 1.0f); // ゆっくり暗くなる

        Time.timeScale = 0f;                 // 世界を止める（敵も弾もプレイヤーも止まる）

        yield return Fade(messageText, 0.8f);

        yield return new WaitForSecondsRealtime(1.0f); // うっかり押し防止の間

        yield return Fade(titleButton, 0.3f);

        titleButton.interactable = true;
        titleButton.blocksRaycasts = true;


    }

    // CanvasGroup の 透明度を徐々に変更する(0 → 1)
    IEnumerator Fade(CanvasGroup group, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        group.alpha = 1f;
    }

    void Hide(CanvasGroup group)
    {
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    // title ボタンが押されたときに
    public void BackToTitle()
    {
        SceneLoader.Load(SceneLoader.Title);   // timeScale は SceneLoader が 1 に戻してくれる
    }
}
