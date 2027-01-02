using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    /// <summary>
    /// ボスの攻撃1つ分の設定
    /// </summary>
    [System.Serializable]
    public class BossAttack
    {
        public string name = "右パンチ";
        [Tooltip("BossAnimation.bossStateに渡す番号 1:右パンチ 2: 左パンチ")]
        public int animationState = 1;
        [Tooltip("AnimatorのState名（終了判定用）")]
        public string stateName = "Punch_Right";
        [Tooltip("ボス側から見て、この攻撃がプレイヤーに届くサイド")]
        public AttackSide side = AttackSide.Any;
        [Tooltip("この攻撃に使う部位。全部治ると使わなくなる")]
        public BodyInfo[] parts;
        [Tooltip("この距離以内なら使う")]
        public float range = 5f;
        [Tooltip("突進など前に進む攻撃だけ 0 より大きくする")]
        public float dashSpeed = 0f;
        [Tooltip("前に進むStateの名前。もし空なら、攻撃中はずっと進む（ほぼ突進専用？）")]
        public string dashStateName = "";
        [Tooltip("クールダウン秒数")]
        public float cooldown = 0f;
        [Tooltip("コンボの際、アニメーションのどこで次のモーションへ移行するか。0~1")]
        [Range(0f, 1f)] public float comboExitTime = 1f;
        [Tooltip("攻撃が始まってから、プレイヤーを向き続ける秒数")]
        public float trackPlayerTime = 0f;

        /// <summary>
        /// 次に使えるようになる時刻
        /// </summary>
        [System.NonSerialized] public float readyTime = 0f;
    }

    enum State { Idle, Chase, Windup, Attack, Recover, Stagger }

    /// <summary>
    /// ボスから見て、プレイヤーに攻撃が届くサイド
    /// </summary>
    public enum AttackSide { Any, Left, Right }

    [SerializeField] GameObject Player;
    [SerializeField] BossAnimation bossAnimation;
    [SerializeField] List<BossAttack> attacks = new List<BossAttack>();
    public float enemySpeed = 20.0f;
    private bool _isAttacking;

    [Tooltip("使う攻撃パターン もし空なら1発ずつ選ぶ")]
    [SerializeField] BossPattern patternSet;

    /// <summary>
    /// 今出しているパターンと、その何発目か（0 = 1発目）
    /// </summary>
    private BossPattern.BossPatternClass _currentPattern;
    private int _patternStep;

    /// <summary>
    /// 初撃を既に出しているか
    /// </summary>
    private bool _isFirstAttackDone = false;

    /// <summary>
    /// よろけ耐性
    /// </summary>
    private bool _isStaggerGuard = false;

    /// <summary>
    /// 突進で前に進み始めたか
    /// </summary>
    private bool _isDashStarted = false;

    /// <summary>
    /// 予備動作秒数
    /// </summary>
    [Tooltip("予備動作秒数")][SerializeField] float windUpTime = 0.5f;
    [Tooltip("コンボ中(2つ目の攻撃以降)の予備動作にかかる秒数")]
    [SerializeField] float comboWindUpTime = 0.3f;

    /// <summary>
    /// 攻撃後の隙
    /// </summary>
    [Tooltip("攻撃後の隙")][SerializeField] float recoverTime = 1.0f;

    /// <summary>
    /// 攻撃にかかる最大の秒数(保険)
    /// </summary>
    public const float MaxAttackTime = 10.0f;

    /// <summary>
    /// プレイヤーとボスの距離
    /// </summary>
    public float distance = 0;

    /// <summary>
    /// ボスが攻撃を始めるプレイヤーとの距離
    /// </summary>
    [Header("ボスが攻撃を始めるプレイヤーとの距離")] public float attackRange = 10;

    /// <summary>
    /// ボスがプレイヤーへ移動を始める距離
    /// </summary>
    [Header("ボスがプレイヤーへ移動を始める距離")] public float trackPlayerRange = 50;

    [Tooltip("プレイヤーに攻撃を始めるまでの角度")]
    [SerializeField] float faceAngle = 15f;

    [Tooltip("向き切れなかったらこの秒数で攻撃へ移行する")] public const float MaxWindUpTime = 1.5f;

    /// <summary>
    /// 二乗したPlayerのx,z座標の意
    /// </summary>
    float distanceX, distanceZ;

    [Tooltip("よろけるアニメーションの名前")]
    [SerializeField] string staggerStateName = "Stagger";

    /// <summary>
    /// BossAnimation.bossStateに渡すよろけの番号
    /// </summary>
    const int StaggerAnimationState = 6;

    /// <summary>
    /// よろける最大秒数(保険ですね)
    /// </summary>
    const float MaxStaggerTime = 3f;

    private NavMeshAgent navMeshAgent;
    private State _state = State.Idle;
    private float _timer = 0f;
    private BossAttack _current;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = this.gameObject.GetComponent<NavMeshAgent>();
        if (Player == null)
            Player = GameObject.FindWithTag("Player");

        // 名前の打ち間違いチェック
        if (patternSet != null)
        {
            foreach (BossPattern.BossPatternClass pattern in patternSet.patterns)
                foreach (string attackName in pattern.attackNames)
                    if (FindAttack(attackName) == null)
                        Debug.LogWarning($"パターン「{pattern.name}」の攻撃「{attackName}」が Attacks にありません");
        }
    }

    // Update is called once per frame
    void Update()
    {


        // 距離の更新
        distanceX = Mathf.Abs(Player.transform.position.x - gameObject.transform.position.x);
        distanceZ = Mathf.Abs(Player.transform.position.z - gameObject.transform.position.z);
        distance = Mathf.Sqrt(Mathf.Pow(distanceX, 2) + Mathf.Pow(distanceZ, 2));

        // 現時点の状態からどれくらい経過したかの計算
        _timer += Time.deltaTime;



        switch (_state)
        {
            case State.Idle: // 通常
                if (distance < trackPlayerRange)
                {
                    ChangeState(State.Chase);
                }
                break;

            case State.Chase: // 追跡
                if (distance >= trackPlayerRange)
                {
                    bossAnimation.SetIdle();
                    ChangeState(State.Idle);
                }
                else
                {
                    // パターンを選ぶ（難易度ファイルが無ければ、今まで通り1発選ぶ）
                    if (patternSet != null)
                    {
                        _currentPattern = ChoosePattern(distance);
                        // if (_currentPattern != null) Debug.Log("パターン：" + _currentPattern.name);   // 選んだパターンの確認用
                        _patternStep = 0;
                        _current = (_currentPattern != null) ? FindAttack(_currentPattern.attackNames[0]) : null;
                    }
                    else
                    {
                        _current = ChooseAttack(distance);
                    }

                    if (_current != null)
                    {
                        bossAnimation.SetIdle();
                        ChangeState(State.Windup);
                    }
                    else
                    {
                        bossAnimation.bossState = 8;
                        navMeshAgent.isStopped = false;
                        navMeshAgent.SetDestination(Player.transform.position);
                    }
                }
                break;

            case State.Windup: // 予備動作

                FacePlayer();

                // コンボの2発目以降の予備動作を短くする
                float wait = 0;
                if (_patternStep > 0)
                    wait = comboWindUpTime;
                else 
                    wait = windUpTime;



                if ((_timer >= wait && IsFacingPlayer()) || _timer >= MaxWindUpTime)
                {
                    bossAnimation.bossState = _current.animationState;
                    _current.readyTime = Time.time + _current.cooldown;
                    _isFirstAttackDone = true;  // 予備動作中にtrueにシマショー
                    LogManager.WriteLog("boss_attack", _current.name);
                    ChangeState(State.Attack);
                }
                break;

            case State.Attack: // 攻撃

                // コンボ中は攻撃と攻撃の間でプレイヤーの方へ向き直す
                if (_patternStep > 0 && _timer < comboWindUpTime)
                    FacePlayer();

                // 攻撃が始まってからtrackPlayerTimeの時間分プレイヤーを向く
                if (_timer < _current.trackPlayerTime)
                    FacePlayer();

                // 突進攻撃の移動
                if (_current.dashSpeed > 0)
                {
                    // 進むStateの指定が無いか、指定したStateを再生中のときだけ進む
                    if (string.IsNullOrEmpty(_current.dashStateName) || bossAnimation.IsPlaying(_current.dashStateName))
                    {
                        _isDashStarted = true;
                        navMeshAgent.Move(transform.forward * _current.dashSpeed * Time.deltaTime);
                    }
                    else if(!_isDashStarted)
                        FacePlayer(); // 突進直前までプレイヤーを向く
                }

                // 次のアニメーションがあるか確認し、あれば早めに切り上げる
                BossAttack next = PeekNextAttack();
                float endTime;
                if (next != null)
                    endTime = _current.comboExitTime;   // 途中で切り上げる
                else
                    endTime = 1f;                       // 最後まで

                if (bossAnimation.IsPlayedPast(_current.stateName, endTime) || _timer >= MaxAttackTime)
                {
                    bossAnimation.SetHitBoxOff(_current.animationState);

                    if (next != null)
                    {
                        _patternStep++;
                        _current = next;
                        _current.readyTime = Time.time + _current.cooldown;
                        bossAnimation.bossState = _current.animationState;
                        LogManager.WriteLog("boss_attack", _current.name);
                        ChangeState(State.Attack);
                    }
                    else
                    {
                        bossAnimation.SetIdle();
                        ChangeState(State.Recover);
                    }
                }

                break;

            case State.Recover: // 隙
                // パターンに個別の隙があればそれを使う。無ければrecoverTime
                float recover = recoverTime;
                if (_currentPattern != null && _currentPattern.recoverTime >= 0f)
                    recover = _currentPattern.recoverTime;

                if (_timer >= recover)
                {
                    ChangeState(State.Idle);
                }
                break;

            case State.Stagger: // よろけ
                bossAnimation.SetAllHitBoxOff();
                if (bossAnimation.CheckNormalizedAnimation(staggerStateName) || _timer >= MaxStaggerTime)
                {
                    bossAnimation.SetIdle();
                    ChangeState(State.Recover);
                }
                break;
        }

    }

    /// <summary>
    /// 状態を切り替える
    /// </summary>
    void ChangeState(State next)
    {
        _state = next;
        _timer = 0f;
        _isDashStarted = false;
        navMeshAgent.isStopped = true; // これが無いと攻撃中に止まらない
    }

    bool IsAllRepaired(BossAttack attack)
    {
        if (attack.parts == null || attack.parts.Length == 0)
        {
            return false;
        }

        foreach (BodyInfo part in attack.parts)
        {
            if (part.isRepaired == false)
            {
                return false;
            }
        }

        return true;
    }

    BossAttack ChooseAttack(float distance)
    {
        Vector3 local = transform.InverseTransformPoint(Player.transform.position);
        AttackSide playerSide = AttackSide.Any;
        if (local.x >= 0)
            playerSide = AttackSide.Right;
        else
            playerSide = AttackSide.Left;

        List<BossAttack> usable = new List<BossAttack>();       // 使える攻撃
        List<BossAttack> preferred = new List<BossAttack>();    // プレイヤーのいる側の攻撃

        foreach (BossAttack attack in attacks)
        {
            if (distance > attack.range)
                continue;
            if (IsAllRepaired(attack))
                continue;

            usable.Add(attack);
            if (attack.side == playerSide || attack.side == AttackSide.Any)
            {
                preferred.Add(attack);
            }
        }

        List<BossAttack> pool;
        if (preferred.Count > 0)
            pool = preferred;
        else
            pool = usable;

        if (pool.Count == 0)
        {
            return null;
        }

        int index = Random.Range(0, pool.Count);
        return pool[index];
    }

    /// <summary>
    /// 名前から攻撃を探す（見つからなければ null）
    /// </summary>
    BossAttack FindAttack(string attackName)
    {
        foreach (BossAttack attack in attacks)
            if (attack.name == attackName)
                return attack;
        return null;
    }

    /// <summary>
    /// その攻撃パターンの次の攻撃を見る
    /// </summary>
    BossAttack PeekNextAttack()
    {
        if (_currentPattern == null)
            return null;

        int nextStep = _patternStep + 1;
        if (nextStep >= _currentPattern.attackNames.Length)   // もう続きが無い
            return null;

        BossAttack next = FindAttack(_currentPattern.attackNames[nextStep]);
        if (next == null || IsAllRepaired(next))               // 名前違い・部位が直った
            return null;

        return next;
    }


    /// <summary>
    /// そのパターンを今使えるかどうか
    /// </summary>
    bool CanUsePattern(BossPattern.BossPatternClass pattern, float distance)
    {
        if (pattern.attackNames == null || pattern.attackNames.Length == 0)
            return false;

        BossAttack first = FindAttack(pattern.attackNames[0]);
        if (first == null || distance > first.range)   // 1発目が届かない場合
            return false;

        foreach (string attackName in pattern.attackNames)
        {
            BossAttack attack = FindAttack(attackName);
            if (attack == null) return false;               // 名前の打ち間違いッス
            if (IsAllRepaired(attack)) return false;        // 部位が直っている
            if (Time.time < attack.readyTime) return false; // クールダウン中
        }
        return true;
    }

    /// <summary>
    /// 使えるパターンの中から、距離に応じた重みで1つ選ぶ
    /// </summary>
    BossPattern.BossPatternClass ChoosePattern(float distance)
    {
        // プレイヤーがボスの右にいるか左にいるか
        Vector3 local = transform.InverseTransformPoint(Player.transform.position);
        AttackSide playerSide = (local.x >= 0) ? AttackSide.Right : AttackSide.Left;

        List<BossPattern.BossPatternClass> usable = new List<BossPattern.BossPatternClass>();
        List<BossPattern.BossPatternClass> preferred = new List<BossPattern.BossPatternClass>();

        foreach (BossPattern.BossPatternClass pattern in patternSet.patterns)
        {
            if (!CanUsePattern(pattern, distance))
                continue;
            // 初撃で使えないパターンは外す
            if (!_isFirstAttackDone && !pattern.canUseFirstAttack)
                continue;
            usable.Add(pattern);

            AttackSide side = FindAttack(pattern.attackNames[0]).side;   // 1発目の向きで判断
            if (side == playerSide || side == AttackSide.Any)
                preferred.Add(pattern);
        }

        List<BossPattern.BossPatternClass> pool = (preferred.Count > 0) ? preferred : usable;
        if (pool.Count == 0)
            return null;

        // 重み付きのくじ引き
        bool isNear = distance <= patternSet.nearDistance;
        float total = 0f;
        foreach (BossPattern.BossPatternClass pattern in pool)
            total += isNear ? pattern.nearWeight : pattern.farWeight;

        if (total <= 0f)
            return pool[Random.Range(0, pool.Count)];

        float r = Random.Range(0f, total);
        foreach (BossPattern.BossPatternClass pattern in pool)
        {
            r -= isNear ? pattern.nearWeight : pattern.farWeight;
            if (r < 0f)
                return pattern;
        }

        return pool[pool.Count - 1];
    }

    /// <summary>
    /// 少しずつプレイヤーの方角を向く
    /// </summary>
    void FacePlayer()
    {
        Vector3 direction = Player.transform.position - transform.position;
        direction.y = 0;
        if (direction.magnitude < 0.1f) // 大体同じ位置で向きが決まってなかったら何もしない
            return;

        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, 10f * Time.deltaTime);
    }

    bool IsFacingPlayer()
    {
        Vector3 dir = Player.transform.position - transform.position;
        dir.y = 0;
        return Vector3.Angle(transform.forward, dir) <= faceAngle;
    }

    /// <summary>
    /// よろけさせる
    /// </summary>
    public void Stagger()
    {
        // よろけてからまだ攻撃をしていなければよろけない
        if (_isStaggerGuard)
            return;
        _isStaggerGuard = true;

        _currentPattern = null;

        if (_current != null)
            bossAnimation.SetAllHitBoxOff();  // 攻撃の途中なら当たり判定を消す
        bossAnimation.bossState = StaggerAnimationState;
        ChangeState(State.Stagger);
    }

    public void OnAttackFired()
    {
        // よろけ中なら無視
        if (_state == State.Stagger)
            return;

        _isStaggerGuard = false;
    }

}
