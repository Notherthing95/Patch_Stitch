using UnityEngine;
using UnityEngine.UI;

public class PlayerLifeBar : MonoBehaviour
{
    Image _playerLifeBar;
    [SerializeField] PlayerInfo playerInfo;

    /// <summary>
    /// 最大ライフ
    /// </summary>
    float _maxLife;

    /// <summary>
    /// ライフが減った時の減る前の幅
    /// </summary>
    float _previousFillAmount;

    /// <summary>
    /// 現在の幅
    /// </summary>
    float _fillAmount;

    /// <summary>
    /// 幅が縮まるのにかかる時間
    /// </summary>
    const float Duration = 0.17f;

    /// <summary>
    /// ライフが減ってから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _timer = -1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerLifeBar = GetComponent<Image>();
        _maxLife = playerInfo.PlayerLife;
        _previousFillAmount = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        //ライフが減った時
        if (_previousFillAmount != playerInfo.PlayerLife && _timer == -1f)
        {
            _fillAmount = Mathf.Lerp(0, 1f, playerInfo.PlayerLife / _maxLife);
            _timer = 0;
        }

        //実際の幅変更
        UpdateFillAmount();
    }

    void UpdateFillAmount()
    {
        if (_timer >= 0)
        {
            _timer += Time.deltaTime;
            _playerLifeBar.fillAmount = Mathf.Lerp(_previousFillAmount, _fillAmount, _timer / Duration);
            if (_timer >= Duration)
            {
                _timer = -1f;
                _previousFillAmount = _fillAmount;
                _playerLifeBar.fillAmount = _fillAmount;
            }
        }
    }
}
