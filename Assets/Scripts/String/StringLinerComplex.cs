using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 糸の表示と動きの制御のスクリプト 糸の動き複雑Ver  シンプルVerで十分なため作成しない
/// </summary>
public class StringLinerComplex : MonoBehaviour
{
    LineRenderer _lineRenderer;
    [SerializeField] GameObject player;
    PlayerAttackController _playerAttackController;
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
    /// 線の描画の細かさ
    /// </summary>
    const int Resolution = 100;

    //
    //
    Vector3 _playerPositionOld;

    const float DelayTime = 0.30f;

    Queue<Vector3> _positionBuffer = new Queue<Vector3>();

    float _length;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _playerAttackController = player.GetComponent<PlayerAttackController>();
        _lineRenderer.positionCount = Resolution + 1;
        _lineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (_playerAttackController.attackPoint.activeSelf)
        {
            _start = needleThreadPosition.position;
            _end = _playerAttackController.attackPoint.transform.position;
            _controlPoints[0] = _start;
            _controlPoints[2] = _end;

            if (!_lineRenderer.enabled)
            {
                _lineRenderer.enabled = true;

                for (int i = 0; i < DelayTime / Time.deltaTime; i++)
                {
                    _positionBuffer.Enqueue(player.transform.position);
                }
            }

            UpdateDelayedControlPoint();


            while (_length >= _playerAttackController.moveRange && _positionBuffer.Count > 0)
            {
                _controlPoints[1] = _positionBuffer.Dequeue();

                DrawString();

                _length = 0;
                for (int i = 0; i < Resolution; i++)
                {
                    Vector3 pos1 = _lineRenderer.GetPosition(i);
                    Vector3 pos2 = _lineRenderer.GetPosition(i + 1);
                    _length += Vector3.Distance(pos1, pos2);
                }
                Debug.Log(_length);
            }

            _positionBuffer.Enqueue(player.transform.position);


            //float distance = Vector3.Distance(new Vector3(_start.x, 0, _start.z), new Vector3(_end.x, 0, _end.z));
            //_pointHeights[1] = Mathf.Lerp(-_start.y + -_end.y, _start.y + (_end.y - _start.y) / 2f, distance / _playerAttackController.moveRange);
            //_controlPoints[1].Set(_controlPoints[1].x, _pointHeights[1], _controlPoints[1].z);


            DrawString();

            _length = 0;
            for (int i = 0; i < Resolution; i++)
            {
                Vector3 pos1 = _lineRenderer.GetPosition(i);
                Vector3 pos2 = _lineRenderer.GetPosition(i + 1);
                _length += Vector3.Distance(pos1, pos2);
            }
            Debug.Log(_length);
        }
        else
        {
            if (_lineRenderer.enabled)
            {
                _positionBuffer.Clear();
                _lineRenderer.enabled = false;
            }
        }

        _playerPositionOld = player.transform.position;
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

        _positionBuffer.Enqueue(player.transform.position);
    }
}
