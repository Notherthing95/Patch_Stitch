using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 糸の表示と動きの制御のスクリプト 糸の動きシンプルVer
/// </summary>
public class StringLinerSimple : MonoBehaviour
{
    LineRenderer _lineRenderer;
    [SerializeField] GameObject player;
    PlayerAttackController _playerAttackController;
    PlayerMoveController _playerMoveController;
    [SerializeField] Transform needleThreadPosition;

    /// <summary>
    /// 糸の始点
    /// </summary>
    Vector3 _start;

    /// <summary>
    /// 糸の終点
    /// </summary>
    Vector3 _end;

    /// <summary>
    /// 糸のベジェ曲線の制御点 3つ
    /// </summary>
    Vector3[] _controlPoints = new Vector3[3];

    /// <summary>
    /// 制御点のY座標 糸のたるみの表現用
    /// </summary>
    float[] _pointHeights = new float[3];

    /// <summary>
    /// 糸の始点と終点の高さの合計 初期値1.35f
    /// </summary>
    float _heightOffset = 1.35f;

    /// <summary>
    /// 1フレーム前の糸の始点と終点の高さの合計 初期値1.35f
    /// </summary>
    float _previousHeightOffset = 1.35f;

    /// <summary>
    /// 糸のたるみを下方向に戻すために足していく変数
    /// </summary>
    float _directionFactorRecovery;

    /// <summary>
    /// 糸のたるみ係数 1fから-1f マイナスでたるみが上方向になる
    /// </summary>
    float _directionFactor = 1f;

    /// <summary>
    /// 線の描画の細かさ
    /// </summary>
    const int Resolution = 100;

    /// <summary>
    /// 糸が揺れるように動かすための遅延の秒数
    /// </summary>
    const float DelayTime = 0.25f;

    /// <summary>
    /// 中心の制御点の位置のバッファ
    /// </summary>
    Queue<Vector3> _positionBuffer = new Queue<Vector3>();

    /// <summary>
    /// 中心の制御点を揺らすためのベクトルのバッファ
    /// </summary>
    Queue<Vector3> _shakeVectorBuffer = new Queue<Vector3>();

    //糸の縦揺れのためのキュー
    Queue<float> _rawSaggingQueue = new Queue<float>();

    /// <summary>
    /// 動きのノイズを減らすための移動平均
    /// </summary>
    Vector3[] _movingAverage = new Vector3[20];

    /// <summary>
    /// プレイヤーの高さの半分
    /// </summary>
    const float PlayerHeightHalf = 0.89f;

    /// <summary>
    /// 戦闘場所の地面の高さ
    /// </summary>
    float _groundHeight;

    /// <summary>
    /// startとendの中点
    /// </summary>
    Vector3 _midPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _playerAttackController = player.GetComponent<PlayerAttackController>();
        _playerMoveController = player.GetComponent<PlayerMoveController>();
        _lineRenderer.positionCount = Resolution + 1;
        _lineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (_playerAttackController.attackPoint.activeSelf)
        {
            if (_playerMoveController.IsGround())
            {
                _groundHeight = player.transform.position.y - PlayerHeightHalf;
            }
            _start = needleThreadPosition.position;
            _end = _playerAttackController.attackPoint.transform.position;
            _controlPoints[0] = _start;
            _controlPoints[2] = _end;

            _midPoint = _start + (_end - _start) / 2f;


            if (!_lineRenderer.enabled)
            {
                _lineRenderer.enabled = true;

                for (int i = 0; i < DelayTime / Time.deltaTime; i++)
                {
                    _positionBuffer.Enqueue(_midPoint);
                }

                for (int i = 0; i < _movingAverage.Length; i++)
                {
                    _movingAverage[i] = _midPoint;
                }
            }

            //糸を遅れて動かす
            UpdateDelayedControlPoint();
            //糸を揺らす
            UpdateShakeControlPoint();
            //糸のたるみを動かす
            UpdatePointHeights();
            _controlPoints[1].Set(_controlPoints[1].x, _pointHeights[1], _controlPoints[1].z);
            //動きのノイズを減らす
            UpdateMovingAverage();

            DrawString();
        }
        else
        {
            //変数のリセット
            if (_lineRenderer.enabled)
            {
                _positionBuffer.Clear();
                _shakeVectorBuffer.Clear();
                _rawSaggingQueue.Clear();
                _heightOffset = 1.35f;
                _previousHeightOffset = 1.35f;
                _directionFactorRecovery = 0;
                _directionFactor = 1f;
                _lineRenderer.enabled = false;
            }
        }
    }

    /// <summary>
    /// 糸を表す線の描画
    /// </summary>
    void DrawString()
    {
        for (int i = 0; i <= Resolution; i++)
        {
            float t = (float)i / Resolution;
            float u = 1 - t;


            Vector3 p = u * u * u * u * _start +
                u * u * u * t * _controlPoints[0] * 4f +
                u * u * t * t * _controlPoints[1] * 6f +
                u * t * t * t * _controlPoints[2] * 4f +
                t * t * t * t * _end;

            _lineRenderer.SetPosition(i, p);
        }
    }

    /// <summary>
    /// 中心の制御点の位置を決め、バッファに記録 DelayTime遅れて反映
    /// </summary>
    void UpdateDelayedControlPoint()
    {
        if (_positionBuffer.Count >= DelayTime / Time.deltaTime)
        {
            _controlPoints[1] = _positionBuffer.Dequeue();
        }

        _positionBuffer.Enqueue(_midPoint);
    }

    /// <summary>
    /// 中心の制御点を揺らすベクトルを計算し、バッファに記録 DelayTimeの2倍遅れて反映
    /// </summary>
    void UpdateShakeControlPoint()
    {
        if (_shakeVectorBuffer.Count >= (DelayTime / Time.deltaTime) * 2)
        {
            _controlPoints[1] -= _shakeVectorBuffer.Dequeue();
        }

        _shakeVectorBuffer.Enqueue((_controlPoints[1] - (_midPoint)) * 0.52f);
    }

    /// <summary>
    /// 移動平均を更新し、制御点に反映
    /// </summary>
    void UpdateMovingAverage()
    {
        for (int i = _movingAverage.Length - 1; i > 0; i--)
        {
            _movingAverage[i] = _movingAverage[i - 1];
        }
        _movingAverage[0] = _controlPoints[1];

        Vector3 point = new Vector3();
        for (int i = 0; i < _movingAverage.Length; i++)
        {
            point += _movingAverage[i];
        }
        point /= _movingAverage.Length;
        _controlPoints[1] = point;
    }

    /// <summary>
    /// 糸のたるみ,縦揺れを計算し、制御点の高さ部分を更新
    /// </summary>
    void UpdatePointHeights()
    {
        //地面との高さからたるみを計算
        float rawSagging = (_start.y - _groundHeight) + (_end.y - _groundHeight);

        //縦揺れは遅延を少なめに
        if (_rawSaggingQueue.Count >= (DelayTime / 4) / Time.deltaTime)
        {
            _heightOffset = _rawSaggingQueue.Dequeue();
        }
        _rawSaggingQueue.Enqueue(rawSagging);

        //フレーム当たりのたるみの変化値
        float deltaHeightOffset = _heightOffset - _previousHeightOffset;
        _previousHeightOffset = _heightOffset;

        //offsetが増加したときにたるみを上方向へ
        //実際のたるみが上方向になったら、糸が徐々に下がり始める
        if (deltaHeightOffset > 1.8f * Time.deltaTime)
        {
            _directionFactor -= deltaHeightOffset;
            if(_directionFactor > 0)
            {
                _directionFactorRecovery = 0;
            }
        }
        else
        {
            if (_directionFactor < 1f)
            {
                _directionFactorRecovery += 0.049f * Time.deltaTime;
                _directionFactor += _directionFactorRecovery;
            }
            else
            {
                _directionFactorRecovery = 0;
            }
        }

        //directionFactorの絶対値が1より大きくにならないように
        if (_directionFactor <= -1f)
        {
            _directionFactor = -1f;
        }
        if(_directionFactor >= 1f)
        {
            _directionFactor = 1f;
        }

        //くまとの距離に応じてたるみを少なくする
        float distance = Vector3.Distance(new Vector3(_start.x, 0, _start.z), new Vector3(_end.x, 0, _end.z));
        float sagging = Mathf.Lerp(rawSagging, 0, distance / _playerAttackController.moveRange);

        //directionFactorの絶対値が1でその距離の最大たるみ マイナスなら上方向にたるむ
        _pointHeights[1] = _midPoint.y - sagging * _directionFactor;
    }
}
