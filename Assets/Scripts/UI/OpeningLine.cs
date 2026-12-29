using UnityEngine;
using UnityEngine.UI;

public class OpeningLine : MonoBehaviour
{
    [SerializeField] Image fukidashi;

    [Header("順番に表示するセリフの画像")]
    [SerializeField] Image[] lines;

    [Header("フェードインにかかる秒数")]
    [SerializeField] float fadeInTime = 0.5f;

    [Header("表示する秒数")]
    [SerializeField] float showTime = 2f;

    [Header("フェードアウトにかかる秒数")]
    [SerializeField] float fadeOutTime = 0.5f;

    private static bool _isPlayed = false;


    /// <summary>
    /// オープニングの遷移状態管理
    /// </summary>
    private enum _Phase { FadeIn, Show, FadeOut, FukidashiOut, End }

    private _Phase _phase = _Phase.FadeIn;

    /// <summary>
    /// 表示中のセリフ番号
    /// </summary>
    private int _index = 0;

    /// <summary>
    /// _phaseが変わってからの経過時間
    /// </summary>
    private float _timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 二回目以降の処理
        if (_isPlayed)
        {
            FadeInCanvas.fadeIn.FadeIn();
            gameObject.SetActive(false);    // キャンバスごと消す
            return;
        }
        _isPlayed = true;

        foreach(Image line in lines)
        {
            line.gameObject.SetActive(true);
            SetAlpha(line, 0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.unscaledDeltaTime;

        switch (_phase)
        {
            case _Phase.FadeIn:
                SetAlpha(lines[_index], Mathf.Clamp01(_timer / fadeInTime));
                if (_timer >= fadeInTime)
                    ChangePhase(_Phase.Show);
                break;

            case _Phase.Show:
                if (_timer >= showTime)
                    ChangePhase(_Phase.FadeOut);
                break;

            case _Phase.FadeOut:
                SetAlpha(lines[_index], 1f - Mathf.Clamp01(_timer / fadeOutTime));

                // 最初のセリフと一緒にフキダシも消す
                if (_index == 0)
                    SetAlpha(fukidashi, 1f - Mathf.Clamp01(_timer / fadeOutTime));

                if (_timer >= fadeOutTime)
                {
                    _index++;
                    if (_index < lines.Length)
                        ChangePhase(_Phase.FadeIn); // 次のセリフ
                    else
                    {
                        // 全部出し切った
                        ChangePhase(_Phase.End);
                        FadeInCanvas.fadeIn.FadeIn();
                        gameObject.SetActive(false);
                    }
                }
                break;
            
            case _Phase.FukidashiOut: // いらないから消しても良い
                SetAlpha(fukidashi, 1f - Mathf.Clamp01(_timer / fadeOutTime));
                if (_timer >= fadeOutTime)
                {
                    ChangePhase(_Phase.End);
                    FadeInCanvas.fadeIn.FadeIn();
                    gameObject.SetActive(false);
                }
                break;
            
            case _Phase.End:
                break;
        }
    }

    /// <summary>
    /// 画像の透明度を変える（0 = 透明、1 = 不透明）
    /// </summary>
    void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    void ChangePhase(_Phase nextPhase)
    {
        _phase = nextPhase;
        _timer = 0f;
    }
}
