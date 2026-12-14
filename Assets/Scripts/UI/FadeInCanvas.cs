using UnityEngine;

public class FadeInCanvas : MonoBehaviour
{
    public static FadeInCanvas fadeIn { get; private set; }

    private bool _startFadeIn = false;
    [SerializeField] CanvasGroup fadeOutCanvas;

    [Tooltip("フェードインにかかる時間")][SerializeField] float FadeOutTime = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        fadeIn = this;
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_startFadeIn)
            return;

        fadeOutCanvas.alpha -= Time.unscaledDeltaTime / FadeOutTime;

        if (fadeOutCanvas.alpha <= 0)
        {
            fadeOutCanvas.alpha = 0f;   // 調整
            Time.timeScale = 1.0f;
            _startFadeIn = false;
        }
        
    }

    public void FadeIn()
    {
        _startFadeIn = true;
    }
}
