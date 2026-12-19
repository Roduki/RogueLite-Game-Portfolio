using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// 死んだときの画面：一瞬スロー → 速さを戻す → 赤い画面 → GAME OVER → Retry
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private PlayerStatus player;
    [SerializeField] private CanvasGroup redOverlay;
    [SerializeField] private CanvasGroup gameOverText;
    [SerializeField] private CanvasGroup retryButton;
    [SerializeField] private CanvasGroup titleButton;
    [SerializeField] private float slowTimeScale = 0.3f; // 死んだ直後のスローの速さ

    void Awake()
    {
        // 最初は全部見えない・押せない
        Hide(redOverlay);
        Hide(gameOverText);
        Hide(retryButton);
        Hide(titleButton);
    }

    void OnEnable() { player.OnDied += HandleDied; }
    void OnDisable() { player.OnDied -= HandleDied; }

    void HandleDied()
    {
        StartCoroutine(GameOverSequence());
    }

    IEnumerator GameOverSequence()

    {
        // Time.timeScale = slowTimeScale; // スローにする

        // yield return new WaitForSecondsRealtime(0.6f);

        // yield return RestoreTime(0.5f); // スロー → 普通の速さへ、なめらかに戻す

        yield return Fade(redOverlay, 0.6f); // 画面が赤くなる（世界は動いたまま）

        yield return Fade(gameOverText, 0.6f);

        yield return new WaitForSecondsRealtime(0.8f); // うっかり押し防止の間

        yield return Fade(retryButton, 0.3f);

        retryButton.interactable = true;
        retryButton.blocksRaycasts = true;


        yield return Fade(titleButton, 0.3f);
        titleButton.interactable = true;
        titleButton.blocksRaycasts = true;


    }

    // timeScale をだんだん 1 に戻す
    IEnumerator RestoreTime(float duration)
    {
        float start = Time.timeScale;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(start, 1f, t / duration);

            yield return null;
        }
        Time.timeScale = 1f;
    }

    // CanvasGroup の 透明度を徐々に変更する(0 → 1)
    IEnumerator Fade(CanvasGroup group, float duration)
    {
        float t = 0f;
        while(t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        group.alpha = 1f;
    }


    // 子要素ごとに CanvasGroup を使って非表示にする
    void Hide(CanvasGroup group)
    {
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    // Retry ボタンが押されたときに
    public void Retry()
    {
        SceneLoader.Load(SceneLoader.Game); // 現在のシーンを再読み込み
    }

    // Back To Title ボタンが押されたときに
    public void BackToTitle()
    {
        SceneLoader.Load(SceneLoader.Title);
    }
}
