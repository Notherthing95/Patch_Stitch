using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーの攻撃及び移動範囲制限のスクリプト<br/>
/// 攻撃点と移動範囲、攻撃状態を外部から参照できます
/// </summary>
public class PlayerAttackController : MonoBehaviour
{
    InputAction _attackAction;
    InputAction _finalAttackAction;
    PlayerAnimation _playerAnimation;
    PlayerMoveController _moveController;
    BodyInfo _bodyInfo;
    PlayerAttackTrailManager _playerAttackTrailManager;

    int _enemyLayer;

    /// <summary>
    /// 攻撃モーションが当たるまでの遅延時間
    /// </summary>
    [Header("攻撃モーションが当たるまでの遅延時間")]
    [SerializeField]
    float[] attackDelayTimes = new float[4];

    /// <summary>
    /// 攻撃コンボの回数
    /// </summary>
    int _attackComboCount;

    /// <summary>
    /// 玉留め攻撃モーションが決まるまでの遅延時間
    /// </summary>
    [Header("玉留め攻撃モーションが決まるまでの遅延時間")]
    [SerializeField] float finalAttackDelayTime;

    /// <summary>
    /// プレイヤーと敵への攻撃点をつなぐ糸を表現するためのバネ
    /// </summary>
    SpringJoint _spring;

    const float SpringValue = 1000f;
    const float DamperValue = 0.2f;
    const float ToleranceValue = 0.0001f;
    const float BreakForceValue = 1f;

    /// <summary>
    /// バネの接続先である敵への攻撃点
    /// </summary>
    public GameObject attackPoint { get; private set; }

    /// <summary>
    /// 攻撃の当たり判定検知用
    /// </summary>
    RaycastHit _hit;

    /// <summary>
    /// 攻撃範囲の半径
    /// </summary>
    [Header("攻撃の範囲")]
    [SerializeField] float attackRange = 0.5f;

    /// <summary>
    /// 攻撃の届く距離
    /// </summary>
    [Header("攻撃の届く距離")]
    [SerializeField] float attackReach = 1f;

    /// <summary>
    /// レイの原点をずらす数値
    /// </summary>
    [Header("レイの原点をずらす数値")]
    [SerializeField] float rayOriginOffset = 0.2f;

    /// <summary>
    /// 戦闘している状態
    /// </summary>
    bool _isInCombat;

    /// <summary>
    /// 攻撃している状態
    /// </summary>
    public bool isAttacking { get; private set; }

    /// <summary>
    /// 玉留め攻撃している状態
    /// </summary>
    public bool isFinalAttacking { get; private set; }

    /// <summary>
    /// 攻撃にかかる時間
    /// </summary>
    [Header("攻撃にかかる時間")]
    [SerializeField] float attckDuration = 0.22f;

    /// <summary>
    /// 玉留め攻撃にかかる時間
    /// </summary>
    [Header("玉留め攻撃にかかる時間")]
    [SerializeField] float FinalAttackDuration = 0.5f;

    /// <summary>
    /// 攻撃し始めてから現在経った時間
    /// </summary>
    float _attackTimer;

    /// <summary>
    /// 玉留め攻撃し始めてから現在経った時間
    /// </summary>
    float _finalAttackTimer;

    /// <summary>
    /// 攻撃コンボをリセットするまでの時間
    /// </summary>
    [Header("攻撃コンボをリセットするまでの時間")]
    [SerializeField] float comboResetTime = 1f;

    /// <summary>
    /// 最後に攻撃してから現在経った時間 0で開始 -1で停止
    /// </summary>
    float _comboTimer = -1f;

    /// <summary>
    /// プレイヤーの最大行動範囲(糸の最大距離) 敵の部位から取得
    /// </summary>
    float _maxMoveRange;

    /// <summary>
    /// プレイヤーの最小行動範囲
    /// </summary>
    public float minMoveRange { get; private set; } = 3f;

    /// <summary>
    /// プレイヤーの行動範囲(糸の距離)
    /// </summary>
    public float moveRange { get; private set; }

    /// <summary>
    /// 1ヒットで減るmoveRangeの値
    /// </summary>
    [Header("1ヒットで減るmoveRangeの値")]
    [SerializeField] float rangeDecreaseAmount = 0.5f;

    /// <summary>
    /// 攻撃をしている部位の名前
    /// </summary>
    string _combatEnemyName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _attackAction = InputSystem.actions.FindAction("Attack");
        _finalAttackAction = InputSystem.actions.FindAction("FinalAttack");
        attackPoint = new GameObject("AttackPoint");
        attackPoint.SetActive(false);
        _enemyLayer = LayerMask.GetMask("Enemy");
        _moveController = GetComponent<PlayerMoveController>();
        _playerAnimation = GetComponentInChildren<PlayerAnimation>(); // 追加
        _playerAttackTrailManager = GetComponent<PlayerAttackTrailManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // 静止中の攻撃を受け付けない
        if (Time.timeScale == 0f)
            return;

        //円形の当たり判定の中心と４端の描画
        Debug.DrawRay(transform.position - transform.forward.normalized * rayOriginOffset, transform.forward * attackReach + transform.forward * attackRange, Color.red);
        Debug.DrawRay(transform.position + transform.right.normalized * attackRange - transform.forward.normalized * rayOriginOffset, transform.forward * attackReach, Color.red);
        Debug.DrawRay(transform.position + -transform.right.normalized * attackRange - transform.forward.normalized * rayOriginOffset, transform.forward * attackReach, Color.red);
        Debug.DrawRay(transform.position + transform.up.normalized * attackRange - transform.forward.normalized * rayOriginOffset, transform.forward * attackReach, Color.red);
        Debug.DrawRay(transform.position + -transform.up.normalized * attackRange - transform.forward.normalized * rayOriginOffset, transform.forward * attackReach, Color.red);

        // 追加: もし吹っ飛ばされたら、予約していた攻撃を取り消す
        if (_moveController.knockBackTimer >= 0 && isAttacking)
            CancelAttack();

        //接地判定
        if (_moveController.IsGround() && _moveController.knockBackTimer < 0
            && !PlayerAnimation.IsDodgePlaying() && !PlayerAnimation.IsDownPlaying())

        {
            if (_isInCombat && _moveController.knockBackTimer == -1f)
            {
                //絶対に切れない数値
                _spring.breakForce = 10000f;
            }
            //攻撃を入力した時
            if (_finalAttackAction.WasPressedThisFrame())
            {
                if (_isInCombat && !isFinalAttacking)
                {
                    Invoke(nameof(FinalAttack), finalAttackDelayTime);
                    PlayerAnimation.playerState = 7;
                }
            }
            else if (_attackAction.WasPressedThisFrame())
            {
                if (!isAttacking)
                {
                    isAttacking = true;
                    LogManager.WriteLog("プレイヤーの攻撃", null);
                    _playerAnimation.PlayAttack(_attackComboCount);
                    _playerAttackTrailManager.EmitTrails(_attackComboCount);
                    SoundManager.playSound.PlayAttackSE();
                    Invoke(nameof(Attack), attackDelayTimes[_attackComboCount]);
                }
            }
        }
        else
        {
            if (_isInCombat && _moveController.knockBackTimer >= 0)
            {
                _spring.breakForce = BreakForceValue;
            }
        }

        if (isAttacking)
        {
            UpdateAttackTimer();
        }
        else if (_comboTimer >= 0)
        {
            UpdateComboTimer();
        }

        if (_isInCombat)
        {
            _spring.connectedAnchor = attackPoint.transform.position;
        }


    }

    /// <summary>
    /// isInCombatをtureにして、敵への攻撃点を設定し、糸の代わりのバネを生成する
    /// </summary>
    void StartCombat()
    {
        _isInCombat = true;

        _bodyInfo = _hit.collider.GetComponent<BodyInfo>();
        _bodyInfo.Hit();
        _combatEnemyName = _hit.collider.name;

        attackPoint.SetActive(true);
        attackPoint.transform.parent = _hit.collider.transform;
        attackPoint.transform.position = _hit.point;
        attackPoint.transform.localPosition = new(attackPoint.transform.localPosition.x / 2, attackPoint.transform.localPosition.y, attackPoint.transform.localPosition.z / 2);

        _maxMoveRange = _bodyInfo.stringRadius;
        moveRange = _maxMoveRange;

        _spring = gameObject.AddComponent<SpringJoint>();
        _spring.spring = SpringValue;
        _spring.damper = DamperValue;
        _spring.maxDistance = moveRange;
        _spring.tolerance = ToleranceValue;
        _spring.autoConfigureConnectedAnchor = false;

        _spring.connectedAnchor = attackPoint.transform.position;

        PlayStitchFeedback(); // 追加

    }

    /// <summary>
    /// moveRangeをデクリメントして、BodyInfoのHitを呼ぶ
    /// </summary>
    void OnHit()
    {
        if (moveRange >= minMoveRange)
        {
            moveRange -= rangeDecreaseAmount;
            _spring.maxDistance = moveRange;
            _bodyInfo.Hit();
            PlayStitchFeedback(); // 追加
        }
        else
            SoundManager.playSound.PlayMissStitchSE();  // 追加(縫い切れないのでミス)
    }


    /// <summary>
    /// 縫った時の手応え等々の処理
    /// </summary>
    void PlayStitchFeedback()
    {
        SoundManager.playSound.PlayBossDamageSE();

        EffectManager.SpawnEffect.SpawnStitchEffect(transform);

        Animator bearAnimator = _bodyInfo.GetComponentInParent<Animator>();
        if (HitStop.instance != null)
            HitStop.instance.PlayHitStop(HitStop.instance.normalHitStopTime, _playerAnimation.m_Animator, bearAnimator);

        EnemyShake shake = _bodyInfo.GetComponentInParent<EnemyShake>();
        if (shake != null)
            shake.Shake();
    }

    /// <summary>
    /// isAttackingをtrueにして、攻撃の当たり判定を行う
    /// </summary>
    void Attack()
    {
        Physics.SphereCast(transform.position - transform.forward.normalized * rayOriginOffset, attackRange, transform.forward, out _hit, attackReach, _enemyLayer);
        if (_hit.collider != null)
        {
            LogManager.WriteLog("当たった", null);

            if (!_isInCombat)
            {
                StartCombat();
            }
            else if (_combatEnemyName == _hit.collider.name)
            {
                OnHit();
            }
            else // 追加
            {
                SoundManager.playSound.PlayMissStitchSE();
            }
        }

        CancelInvoke(nameof(Attack));
    }

    /// <summary>
    /// BodyInfoのFinishを呼び、いくつかの変数を初期化して、isInCombatをfalseにする
    /// </summary>
    void FinalAttack()
    {
        if (!_isInCombat) return;   // 玉留め中に吹っ飛ばされて糸が切れたらエラーになるので追加しました
        _bodyInfo.Finish();


        LogManager.WriteLog("玉留め", null);

        if (EffectManager.SpawnEffect != null)
        {
            Vector3 finishPosition = attackPoint.transform.position;

            // 玉留めしたらSparcleを出す
            EffectManager.SpawnEffect.SpawnFinish(finishPosition);

            // 部位を治し切ったらSparcleを重ねる
            if (_bodyInfo.Life <= 0)
                EffectManager.SpawnEffect.SpawnSparkle(finishPosition);
        }

        // (追加)ヒットストップ(玉留めなので少し長め)
        if (HitStop.instance != null)
        {
            Animator bearAnimator = _bodyInfo.GetComponentInParent<Animator>();
            HitStop.instance.PlayHitStop(HitStop.instance.finishHitStopTime, _playerAnimation.m_Animator, bearAnimator);
        }

        EnemyAI enemyAI = _bodyInfo.GetComponentInParent<EnemyAI>();
        if (enemyAI != null)
            enemyAI.Stagger();

        _bodyInfo = null;
        _combatEnemyName = null;
        attackPoint.SetActive(false);
        attackPoint.transform.parent = null;
        Destroy(_spring);
        _isInCombat = false;
        //PlayerAnimation.playerState = 7;

        CancelInvoke(nameof(FinalAttack));
    }

    /// <summary>
    /// 攻撃してからの時間を更新して、Duration以上なら状態をfalseにする
    /// </summary>
    void UpdateAttackTimer()
    {
        _attackTimer += Time.deltaTime;

        if (_attackTimer >= attckDuration + attackDelayTimes[_attackComboCount])
        {
            isAttacking = false;
            _attackTimer = 0;
            _attackComboCount++;
            _attackComboCount %= 4;
            _comboTimer = 0;
        }
    }

    /// <summary>
    /// 玉留め攻撃してからの時間を更新して、Duration以上なら状態をfalseにする
    /// </summary>
    void UpdateFinalAttackTimer()
    {
        _finalAttackTimer += Time.deltaTime;

        if (_finalAttackTimer >= FinalAttackDuration)
        {
            isFinalAttacking = false;
            _finalAttackTimer = 0;
        }
    }

    /// <summary>
    /// 最後に攻撃してからの時間を更新して。Time以上ならコンボをリセットする
    /// </summary>
    void UpdateComboTimer()
    {
        _comboTimer += Time.deltaTime;

        if (_comboTimer >= comboResetTime)
        {
            _comboTimer = -1f;
            _attackComboCount = 0;
        }
    }

    /// <summary>
    /// 糸が切れた際に戦闘状態を解除する
    /// </summary>
    void OnJointBreak(float breakForce)
    {
        _bodyInfo.ThreadBreak();
        _bodyInfo = null;
        _combatEnemyName = null;
        attackPoint.SetActive(false);
        attackPoint.transform.parent = null;
        _isInCombat = false;

        CancelAttack();
    }

    /// <summary>
    /// 吹っ飛ばされたときに予約していた攻撃を取り消す
    /// </summary>
    public void CancelAttack()
    {
        CancelInvoke(nameof(Attack));
        CancelInvoke(nameof(FinalAttack));
        isAttacking = false;
        _attackTimer = 0;
    }
}
