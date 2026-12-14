using UnityEngine;
using UnityEngine.SceneManagement;

// シーンを移動の窓口
public static class SceneLoader // static だとObjectにつけずともスクリプトが実行される(呼び出せる)
{
    public const string Title = "Title";
    public const string Game = "Game";

    public static void Load(string sceneName) 
    {
        Time.timeScale = 1f; // 念のため、世界の速さを元に戻してから移動する
        SceneManager.LoadScene(sceneName);

    }
}
