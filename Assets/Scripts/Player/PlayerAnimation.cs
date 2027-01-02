using JetBrains.Annotations;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator m_Animator;

    private PlayerMoveController _playerMoveController;

    /// <summary>
    /// アニメーションを動かします 
    /// <para>0:idle</para>
    /// <para>1:歩く</para>
    /// <para>2:ダッシュ</para>
    /// <para>3:攻撃01</para>
    /// <para>4:攻撃02</para>
    /// <para>5:攻撃03</para>
    /// <para>6:攻撃04</para>
    /// <para>7:玉留めフィニッシュ</para>
    /// <para>8:転ぶ</para>
    /// <para>9:吹っ飛ばされる</para>
    /// <para>10:引っ張られる</para>
    /// <para>11:のけぞり</para>
    /// <para>12:前回避</para>
    /// <para>13:後ろ回避</para>
    /// 
    /// </summary>
    static public int playerState = 0;

    ///// <summary>
    ///// プレイヤーのアニメーション総数
    ///// </summary>
    //[SerializeField] int amountAnimation;

    /// <summary>
    /// 一回だけ再生して待機に戻すアニメーションステート
    /// </summary>
    struct OneShotState
    {
        public string name;
        public int number;

        public OneShotState(string name,int number)
        {
            this.name = name;
            this.number = number;
        }
    }


    static readonly OneShotState[] OneShotStates =
    {
    new OneShotState("P_Attack01",3),           // 3 攻撃01
    new OneShotState("P_Attack02",4),           // 4 攻撃02
    new OneShotState("P_Attack03",5),           // 5 攻撃03
    new OneShotState("P_Attack04",6),           // 6 攻撃04
    new OneShotState("P_TamadomeFINISH",7),     // 7 玉留め
    new OneShotState("P_Knockdown01",8),        // 8 転ぶ
    new OneShotState("P_Knockdown02",9),        // 9 吹っ飛び
    new OneShotState("P_Pulled",10),            // 10 引っ張られ
    new OneShotState("P_HitReact",11),          // 11 のけぞり
    new OneShotState("P_Dodge_Forward",12),     // 12 前回避
    new OneShotState("P_Dodge_Backward",13),    // 13 後ろ回避
    };

    static readonly string[] AttackStates =
    {
    "P_Attack01",        // 1 攻撃01
    "P_Attack02",        // 2 攻撃02
    "P_Attack03",        // 3 攻撃03
    "P_Attack04",        // 4 攻撃04
    };

    [Header("玉留めのスロー演出の長さ")]
    [SerializeField] float slowThrowScale = 0.7f;

    [Tooltip("EndSlowの保険")]
    [SerializeField] float maxSlowTime = 2f;

    private float _defaultFixedDeltaTime;
    private bool _isSlow = false;
    private float _slowTimer = 0f;

    /// <summary>
    /// 再生中の回避モーションを再生し直すか
    /// </summary>
    private static bool _isDodgeRestart = false;

    [Header("ここにPlayerのRigidbodyを入れる")]
    [SerializeField]Rigidbody playerRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = GetComponent<Animator>();
        _playerMoveController = GetComponentInParent<PlayerMoveController>();
        _defaultFixedDeltaTime = Time.fixedDeltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        // 回避モーションを再生し直す
        if (_isDodgeRestart)
        {
            _isDodgeRestart = false;
            m_Animator.Play("P_Dodge_Forward", 0, 0f);
        }

        m_Animator.SetInteger("AnimationTransition", playerState);
        foreach (OneShotState state in OneShotStates)
        {
            if (playerState == state.number && CheckNormalizedAnimation(state.name))
            {
                SetIdle();
            }
        }
        if (_isSlow)
        {
            _slowTimer += Time.unscaledDeltaTime;   // スローの影響を受けない、本当の経過時間
            if (_slowTimer >= maxSlowTime)
                EndSlow();
        }
    }

    public bool CheckNormalizedAnimation(string animationName)
    {
        AnimatorStateInfo animatorState = m_Animator.GetCurrentAnimatorStateInfo(0);
        if (animatorState.IsName(animationName) && animatorState.normalizedTime >= 1.0f && !m_Animator.IsInTransition(0))
        {
            return true;

        }

        return false;
    }

    public void SetIdle()
    {
        playerState = 0;
        
    }

    /// <summary>
    /// 攻撃アニメーションを最初から再生する。回数で連続攻撃になる
    /// </summary>
    public void PlayAttack(int index)
    {
        // 8~11のアニメーション中なら再生しない
        if (playerState >= 8 && playerState <= 11)
            return;

        index = index % AttackStates.Length;
        playerState = 3 + index;
        m_Animator.Play(AttackStates[index], 0, 0f);
    }

    public void StartSlow()
    {
        Time.timeScale = slowThrowScale;
        Time.fixedDeltaTime = _defaultFixedDeltaTime * slowThrowScale;
        m_Animator.updateMode = AnimatorUpdateMode.UnscaledTime; // プレイヤーのアニメーションは通常の速さになる
        _isSlow = true;
        _slowTimer = 0f;

        SoundManager.playSound.PlayTamadomeStartSE();
    }

    public void EndSlow()
    {
        if (!_isSlow)   // スローが終わってたらreturn
            return;

        Time.timeScale = 1f;
        Time.fixedDeltaTime = _defaultFixedDeltaTime;
        m_Animator.updateMode = AnimatorUpdateMode.Normal;
        _isSlow = false;

        if (SoundManager.playSound != null)
            SoundManager.playSound.PlayTamadomeFinishSE();
    }

    public void StartDodgeMove()
    {
        //if (_playerMoveController != null)
        //    _playerMoveController.StartDodgeMove();
    }

    public void PlayWalkSE()
    {
        SoundManager.playSound.PlayPlayerWalkSE();
    }

    public void PlayDodgeSE()
    {
        SoundManager.playSound.PlayDodgeSE();
    }

    void OnDestroy()
    {
        if (_isSlow)
            EndSlow();
    }

    /// <summary>
    /// もしかしたら、攻撃の際にこれを呼んでプレイヤーをアニメーションっぽく動かすかも
    /// </summary>
    public void AddForceAnimation()
    {

        Vector3 force = new Vector3(1.0f, 1.0f, 1.0f);
        playerRb.AddForce(force);

    }

    // アニメーション確認ゾーン

    /// <summary>
    /// 攻撃・玉留めのアニメーション中か（3〜7）
    /// </summary>
    public static bool IsActionPlaying()
    {
        return playerState >= 3 && playerState <= 7;
    }

    /// <summary>
    /// 回避中か(12~13)
    /// </summary>
    public static bool IsDodgePlaying()
    {
        return playerState == 12 || playerState == 13;
    }

    /// <summary>
    /// 転ぶ、吹っ飛ぶ、引っ張られる、のけぞり中か
    /// </summary>
    public static bool IsDownPlaying()
    {
        return playerState >= 8 && playerState <= 11;
    }

    /// <summary>
    /// 回避モーションを最初から再生する
    /// </summary>
    public static void PlayDodge()
    {
        playerState = 12;
        _isDodgeRestart = true;
    }


}
