
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChangerScript : MonoBehaviour
{
    public CanvasGroup fadeCanvas;
    public float fadeDuration = 1.5f;
    [SerializeField] string SceneName = "Debug_Yuki";   // 追加

    public void StartStage(string stageName)
    {
        SceneName = stageName;
        LogManager.WriteLog("Select",stageName);
        StartGame();
    }

    public void StartGame()
    {
        Debug.Log("フェード開始！");
        StartCoroutine(FadeOut());
        SoundManager.playSound.PlayDecideSE();
    }

    IEnumerator FadeOut()
    {
        float time = 0f;

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = true;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            fadeCanvas.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);

            Debug.Log("Alpha: " + fadeCanvas.alpha);

            yield return null;
        }

        fadeCanvas.alpha = 1f;

        Debug.Log("シーン切り替え！");
        SceneManager.LoadScene(SceneName);  // 変更（Inspector上で飛びたいシーンを弄れるようにしました）
    }


}
