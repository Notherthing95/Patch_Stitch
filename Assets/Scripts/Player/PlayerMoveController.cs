using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤー移動の制御のスクリプト<br/>
/// 接地判定とノックバックの関数を外部から呼べます
/// </summary>
public class PlayerMoveController : MonoBehaviour
{
    InputAction _moveAction;
    InputAction _dodgeAction;
    PlayerAttackController _attackController;
    PlayerInfo _playerInfo;

    /// <summary>
    /// プレイヤーのリジッドボディ
    /// </summary>
    Rigidbody _playerRigidbody;

    /// <summary>
    /// アナログジョイスティックから読み取った値
    /// </summary>
    Vector2 _readVector;

    /// <summary>
    /// 移動する方向ベクトル yは0
    /// </summary>
    Vector3 _moveVector;

    /// <summary>
    /// 歩き状態の速さ
    /// </summary>
    [Header("歩く速度")]
    [SerializeField] float walkSpeed = 5;

    /// <summary>
    /// 走り状態の速さ
    /// </summary>
    [Header("走る速度")]
    [SerializeField] float dashSpeed = 10;

    /// <summary>
    /// 回避した瞬間の速さ
    /// </summary>
    [Header("回避速度")]
    [SerializeField] float dodgeSpeed = 30;

    /// <summary>
    /// 現在の移動する速さ
    /// </summary>
    float _moveSpeed;

    /// <summary>
    /// 回避している時間
    /// </summary>
    [Header("回避時間")]
    [SerializeField] float dodgeDuration = 0.33f;

    /// <summary>
    /// 2回の回避がこの時間内に行われたらクールタイムに入る
    /// </summary>
    [Header("2回の回避がこの時間内に行われたらクールタイムに入る")]
    [SerializeField] float doubleDodgeInterval = 0.5f;

    /// <summary>
    /// 2連続で回避した後回避できない時間
    /// </summary>
    [Header("2連続で回避した後回避できない時間")]
    [SerializeField] float dodgeCoolTime = 1.5f;

    /// <summary>
    /// 回避し始めてから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _dodgeTimer = -1f;

    /// <summary>
    /// 1回目の回避し始めてから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _dodgeIntervalTimer = -1f;

    /// <summary>
    /// 2連続で回避してから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _dodgeCoolTimeTimer = -1f;

    /// <summary>
    /// 走ると歩くを切り替える閾値
    /// </summary>
    const float RunWalkThreshold = 0.75f;

    /// <summary>
    /// リジッドボディの減衰率の初期値
    /// </summary>
    const float DampingValue = 10f;

    /// <summary>
    /// 移動の力を加える際に掛ける補正倍率
    /// </summary>
    const float ForceMultiPlier = 10f;

    /// <summary>
    /// プレイヤーの背の高さの半分
    /// </summary>
    const float PlayerHeightHalf = 0.8f;

    /// <summary>
    /// 吹っ飛ばされている時間
    /// </summary>
    const float KnockBackDuration = 2.2f;

    /// <summary>
    /// 吹っ飛ばされ始めてから現在経った時間 0で開始 -1で停止
    /// </summary>
    public float knockBackTimer { get; private set; } = -1f;

    /// <summary>
    /// 回避時の無敵である状態
    /// </summary>
    public bool isInvincible { get; private set; }

    [Header("回避時の無敵時間")]
    [SerializeField] float invincibleDuration = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _dodgeAction = InputSystem.actions.FindAction("Dodge");
        _playerRigidbody = GetComponent<Rigidbody>();
        _attackController = GetComponent<PlayerAttackController>();
        _playerInfo = GetComponent<PlayerInfo>();
    }

    // Update is called once per frame
    void Update()
    {
        //回避状態ならば
        if (_dodgeTimer >= 0 || _dodgeIntervalTimer >= 0 || _dodgeCoolTimeTimer >= 0)
        {
            UpdateDodgeTimer();
        }
        //吹っ飛ばされ状態ならば
        if (knockBackTimer >= 0)
        {
            UpdateKnockBackTimer();
        }
        //回避が入力されたら
        if (_dodgeAction.WasPressedThisFrame() && _dodgeTimer == -1f && !_attackController.isAttacking && PlayerAnimation.playerState != 7 && knockBackTimer == -1f && !PlayerAnimation.IsDownPlaying())
        {
            if (_dodgeCoolTimeTimer == -1f)
            {
                _dodgeTimer = 0;
                PlayerAnimation.PlayDodge(); // 追加
                isInvincible = true;
                if (_dodgeIntervalTimer == -1f)
                {
                    _dodgeIntervalTimer = 0;
                }
                else
                {
                    _dodgeCoolTimeTimer = 0;
                }
            }
        }
    }

    void FixedUpdate()
    {
        _readVector = _moveAction.ReadValue<Vector2>();

        //接地しているか
        if (IsGround())
        {
            //プレイヤーが停止するのを早める
            _playerRigidbody.linearDamping = DampingValue;

            //移動する方向ベクトルの計算
            CalculationMoveVector();

            //攻撃中と吹っ飛ばされ中、ライフゼロは移動不可 + 追加で
            if (!_attackController.isAttacking && !_attackController.isFinalAttacking && knockBackTimer == -1f && !(_playerInfo.PlayerLife == 0)
            && ((!PlayerAnimation.IsActionPlaying() && !PlayerAnimation.IsDownPlaying() && !PlayerAnimation.IsDodgePlaying())
            || _dodgeTimer >= 0))
            {
                //移動速度の設定
                SetMoveSpeed();

                //入力があればプレイヤーを移動させる
                if (_readVector.magnitude > 0.1f)
                {
                    MovePlayer();
                }
                else if (_dodgeTimer >= 0)
                {
                    MovePlayer();
                }
            }

            if (knockBackTimer >= 0)
            {
                UpdateKnockBackTimer();
            }
        }
        else
        {
            _playerRigidbody.linearDamping = 0;
            _playerRigidbody.AddForce(-Vector3.up * 9.8f);
        }
    }

    /// <summary>
    /// 入力に応じてプレイヤーの移動速度を設定
    /// </summary>
    void SetMoveSpeed()
    {
        // 追加 玉留め, ノックバック中は無視
        if (PlayerAnimation.playerState == 7)
            return;

        if (_dodgeTimer >= 0)
        {
            _moveSpeed = Mathf.Lerp(dodgeSpeed, dashSpeed, _dodgeTimer / dodgeDuration);
            PlayerAnimation.playerState = 12;
            Debug.Log("State: 12");
        }
        else if (_readVector.magnitude >= RunWalkThreshold)
        {
            _moveSpeed = dashSpeed;
            PlayerAnimation.playerState = 2;
        }
        else if (_readVector.magnitude >= 0.1f)
        {
            _moveSpeed = walkSpeed;
            PlayerAnimation.playerState = 1;
        }
        else if (PlayerAnimation.playerState == 1 || PlayerAnimation.playerState == 2)
        {
            PlayerAnimation.playerState = 0;
        }
    }

    /// <summary>
    /// 移動する方向ベクトルの計算 y方向は0  回避中は方向転換不可
    /// </summary>
    void CalculationMoveVector()
    {
        if (_dodgeTimer == -1f)
        {
            Vector3 cForward = new Vector3(Camera.main.transform.forward.x, 0, Camera.main.transform.forward.z).normalized;
            Vector3 cRight = new Vector3(Camera.main.transform.right.x, 0, Camera.main.transform.right.z).normalized;
            _moveVector = (_readVector.y * cForward + _readVector.x * cRight).normalized;
        }
        else if (_moveVector == Vector3.zero)
        {
            _moveVector = transform.forward.normalized;
        }
    }

    /// <summary>
    /// プレイヤーオブジェクトに移動方向の力を加え、その方向を向く
    /// </summary>
    void MovePlayer()
    {
        if (_playerRigidbody.linearVelocity.magnitude <= _moveSpeed)
        {
            _playerRigidbody.AddForce(_moveVector * _moveSpeed * ForceMultiPlier);
        }
        transform.forward = _moveVector;
    }

    /// <summary>
    /// プレイヤーが接地していればtrueを返す
    /// </summary>
    public bool IsGround()
    {
        Debug.DrawRay(transform.position, -Vector3.up * (PlayerHeightHalf + 0.05f), Color.brown);
        if (Physics.Raycast(transform.position, -Vector3.up, PlayerHeightHalf + 0.05f))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// プレイヤーを吹っ飛ばす
    /// </summary>
    /// <param name="transform">吹っ飛ばす側の座標</param>
    /// <param name="power">吹っ飛ばす威力</param>
    public void OnKnockBack(Transform transform, float power)
    {
        Vector3 direction = (this.transform.position - transform.position).normalized;
        direction.y = 0.5f;

        _playerRigidbody.AddForce(direction * power, ForceMode.Impulse);

        PlayerAnimation.playerState = 9;
        knockBackTimer = 0;
    }

    /// <summary>
    /// 回避関連のタイマーを更新して、一定時間以上なら停止する
    /// </summary>
    void UpdateDodgeTimer()
    {
        if (_dodgeTimer >= 0)
            _dodgeTimer += Time.deltaTime;
        if (_dodgeTimer >= invincibleDuration)
        {
            isInvincible = false;
        }
        if (_dodgeTimer >= dodgeDuration)
        {
            _dodgeTimer = -1f;
        }

        if (_dodgeIntervalTimer >= 0)
            _dodgeIntervalTimer += Time.deltaTime;
        if (_dodgeIntervalTimer >= doubleDodgeInterval)
        {
            _dodgeIntervalTimer = -1f;
        }

        if (_dodgeCoolTimeTimer >= 0)
            _dodgeCoolTimeTimer += Time.deltaTime;
        if (_dodgeCoolTimeTimer >= dodgeCoolTime)
        {
            _dodgeCoolTimeTimer = -1f;
        }
    }

    /// <summary>
    /// 吹っ飛ばされてからの時間を更新して、Duration以上なら停止する
    /// </summary>
    void UpdateKnockBackTimer()
    {
        knockBackTimer += Time.deltaTime;

        if (knockBackTimer >= KnockBackDuration)
        {
            knockBackTimer = -1f;
        }
    }
}
