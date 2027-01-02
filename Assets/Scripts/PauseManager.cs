using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    // 自分自身を覚えておく
    private static PauseManager _instance;

    // ゲーム実行後、最初のシーンが読み込まれる前に1回だけ呼ばれる
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        GameObject obj = new GameObject("PauseManager");
        _instance = obj.AddComponent<PauseManager>();
        DontDestroyOnLoad(obj);
    }

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Debug.Log("シーンを読み込みました～: " + scene.name);
    }
}
