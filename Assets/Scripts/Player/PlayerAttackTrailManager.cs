using UnityEngine;

/// <summary>
/// プレイヤーの攻撃の軌跡の表示を制御するスクリプト
/// </summary>
public class PlayerAttackTrailManager : MonoBehaviour
{
    [SerializeField] TrailRenderer[] trailRenderers = new TrailRenderer[2];

    /// <summary>
    /// 攻撃の軌跡を生成する秒数
    /// </summary>
    [Header("攻撃の軌跡を生成する秒数")]
    [SerializeField] float[] emittingTtimes = new float[4];

    /// <summary>
    /// 現在の攻撃アニメーションのナンバー
    /// </summary>
    int _combo = 0;

    /// <summary>
    /// 軌跡が生成され始めてから現在経った時間 0で開始 -1で停止 
    /// </summary>
    float _timer = -1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimer();
    }

    /// <summary>
    /// タイマーを更新し、時間になったら軌跡の生成を止める
    /// </summary>
    void UpdateTimer()
    {
        if (_timer >= 0)
        {
            _timer += Time.deltaTime;
            if (_timer >= emittingTtimes[_combo])
            {
                _timer = -1f;
                for (int i = 0; i < trailRenderers.Length; i++)
                {
                    trailRenderers[i].emitting = false;
                }
            }
        }
    }

    /// <summary>
    /// 軌跡を生成し始める
    /// </summary>
    /// <param name="combo">現在の攻撃アニメーションのナンバー</param>
    public void EmitTrails(int combo)
    {
        for (int i = 0; i < trailRenderers.Length; i++)
        {
            trailRenderers[i].emitting = true;
        }
        _timer = 0;
        _combo = combo;
    }
}
