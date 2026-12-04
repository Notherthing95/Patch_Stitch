using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WoundVisualController : MonoBehaviour
{
    [SerializeField] DecalProjector[] woundDecals;
    [SerializeField] GameObject[] cottonObjects;
    BodyInfo _bodyInfo;

    /// <summary>
    /// 部位の最大ライフ
    /// </summary>
    float _maxLife;

    /// <summary>
    /// 最大ライフと現在のライフの差
    /// </summary>
    float _lostLife;

    /// <summary>
    /// 1フレーム前の部位の攻撃回数
    /// </summary>
    float _previousAttackCount;

    /// <summary>
    /// 傷のテクスチャの最大高さ
    /// </summary>
    float[] _maxHeight;

    /// <summary>
    /// 傷が縮まる前の傷のテクスチャの高さ
    /// </summary>
    float[] _previousHeight;

    /// <summary>
    /// 現在の傷のテクスチャの高さ
    /// </summary>
    float[] _Height;

    /// <summary>
    /// わたの最大サイズ
    /// </summary>
    Vector3[] _maxScale;

    /// <summary>
    /// わたが小さくなる前のわたのサイズ
    /// </summary>
    Vector3[] _previousScale;

    /// <summary>
    /// 現在のわたのサイズ
    /// </summary>
    Vector3[] _scale;

    /// <summary>
    /// 1つの傷あたりのライフ量
    /// </summary>
    float _lifePerWound;

    /// <summary>
    /// 1つのわたあたりのライフ量
    /// </summary>
    float _lifePerCotton;

    /// <summary>
    /// 1フレーム前の糸が繋がっているか
    /// </summary>
    bool _isJointPrevious;

    /// <summary>
    /// 傷のテクスチャの最小高さ
    /// </summary>
    const float MinHeight = 0.04f;

    /// <summary>
    /// 傷が縮まるのにかかる時間
    /// </summary>
    const float Duration = 0.17f;

    /// <summary>
    /// 傷が縮まり始めてから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _woundTimer = -1f;

    /// <summary>
    /// わたが小さくなり始めてから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _cottonTimer = -1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bodyInfo = GetComponent<BodyInfo>();
        _maxLife = _bodyInfo.Life;
        _maxHeight = new float[woundDecals.Length];
        _previousHeight = new float[woundDecals.Length];
        for (int i = 0; i < woundDecals.Length; i++)
        {
            _maxHeight[i] = woundDecals[i].size.y;
            _previousHeight[i] = _maxHeight[i];
        }
        _Height = new float[woundDecals.Length];

        _maxScale = new Vector3[cottonObjects.Length];
        _previousScale = new Vector3[cottonObjects.Length];
        for (int i = 0; i < cottonObjects.Length; i++)
        {
            _maxScale[i] = cottonObjects[i].transform.localScale;
            _previousScale[i] = _maxScale[i];
        }
        _scale = new Vector3[cottonObjects.Length];
        _lifePerWound = _maxLife / woundDecals.Length;
        _lifePerCotton = _maxLife / cottonObjects.Length;
    }

    // Update is called once per frame
    void Update()
    {
        _lostLife = _maxLife - _bodyInfo.Life;
        if (_bodyInfo.isJoint)
        {
            if (!_isJointPrevious)
            {
                _isJointPrevious = true;
            }

            //攻撃回数が増えたら
            if (_previousAttackCount != _bodyInfo.attackCount)
            {
                for (int i = 0; i < woundDecals.Length; i++)
                {
                    _Height[i] = Mathf.Lerp(_maxHeight[i], MinHeight, 1 - (_lifePerWound - ((_bodyInfo.attackCount + _lostLife) - _lifePerWound * (woundDecals.Length - 1 - i))) / _lifePerWound);
                }

                for (int i = 0; i < cottonObjects.Length; i++)
                {
                    float x = Mathf.Lerp(_maxScale[i].x, 0, 1 - (_lifePerCotton - ((_bodyInfo.attackCount + _lostLife) - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                    float y = Mathf.Lerp(_maxScale[i].y, 0, 1 - (_lifePerCotton - ((_bodyInfo.attackCount + _lostLife) - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                    float z = Mathf.Lerp(_maxScale[i].z, 0, 1 - (_lifePerCotton - ((_bodyInfo.attackCount + _lostLife) - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                    _scale[i] = new Vector3(x, y, z);
                }
                _woundTimer = 0;
                _cottonTimer = 0;
            }
        }
        else if (_isJointPrevious)
        {
            //実際に減ったライフに傷のテクスチャの高さを合わせる
            for (int i = 0; i < woundDecals.Length; i++)
            {
                _Height[i] = Mathf.Lerp(_maxHeight[i], MinHeight, 1 - (_lifePerWound - (_lostLife - _lifePerWound * (woundDecals.Length - 1 - i))) / _lifePerWound);

                //傷のテクスチャの高さが最小になったら傷を消す
                if (_Height[i] == MinHeight)
                {
                    woundDecals[i].gameObject.SetActive(false);
                }
            }

            //実際に減ったライフにわたのサイズを合わせる
            for (int i = 0; i < cottonObjects.Length; i++)
            {
                float x = Mathf.Lerp(_maxScale[i].x, 0, 1 - (_lifePerCotton - (_lostLife - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                float y = Mathf.Lerp(_maxScale[i].y, 0, 1 - (_lifePerCotton - (_lostLife - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                float z = Mathf.Lerp(_maxScale[i].z, 0, 1 - (_lifePerCotton - (_lostLife - _lifePerCotton * (cottonObjects.Length - 1 - i))) / _lifePerCotton);
                _scale[i] = new Vector3(x, y, z);

                //わたのサイズが最小になったらわたを消す
                if (_scale[i] == Vector3.zero)
                {
                    cottonObjects[i].SetActive(false);
                }
            }
            _woundTimer = 0;
            _cottonTimer = 0;
            _isJointPrevious = false;
            _previousAttackCount = 0;
        }
        _previousAttackCount = _bodyInfo.attackCount;

        //傷のテクスチャの高さを変更する
        UpdateWoundHeights();
        //わたのサイズを変更する
        UpdateCottonScale();
    }

    /// <summary>
    /// 傷のテクスチャの高さが変更されたときに、線形補完をかける
    /// </summary>
    void UpdateWoundHeights()
    {
        if (_woundTimer >= 0)
        {
            _woundTimer += Time.deltaTime;

            for (int i = 0; i < woundDecals.Length; i++)
            {
                woundDecals[i].size = new Vector3(woundDecals[i].size.x, Mathf.Lerp(_previousHeight[i], _Height[i], _woundTimer / Duration), woundDecals[i].size.z);
            }

            if (_woundTimer >= Duration)
            {
                _woundTimer = -1f;
                for (int i = 0; i < woundDecals.Length; i++)
                {
                    _previousHeight[i] = _Height[i];
                }
            }
        }
    }

    void UpdateCottonScale()
    {
        if (_cottonTimer >= 0)
        {
            _cottonTimer += Time.deltaTime;

            for (int i = 0; i < cottonObjects.Length; i++)
            {
                float x = Mathf.Lerp(_previousScale[i].x, _scale[i].x, _cottonTimer / Duration);
                float y = Mathf.Lerp(_previousScale[i].y, _scale[i].y, _cottonTimer / Duration);
                float z = Mathf.Lerp(_previousScale[i].z, _scale[i].z, _cottonTimer / Duration);
                cottonObjects[i].transform.localScale = new Vector3(x,y,z);
            }

            if (_cottonTimer >= Duration)
            {
                _cottonTimer = -1f;
                for (int i = 0; i < cottonObjects.Length; i++)
                {
                    _previousScale[i] = _scale[i];
                }
            }
        }
    }
}
