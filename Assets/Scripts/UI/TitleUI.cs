using UnityEngine;

public class TitleUI : MonoBehaviour
{
    public void StartGame()
    {
        SceneLoader.Load(SceneLoader.Game);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // エディタでの実行を止める
#else
        Application.Quit(); // ビルドしたゲームでは終了する
#endif
    }
}