using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class BossAnimation : MonoBehaviour
{
    public Animator m_Animator;

    /// <summary>
    /// HitBox用
    /// </summary>
    [System.Serializable]
    class Body
    {
        public BodyInfo bodyInfo;
        [Tooltip("突進など、BodyInfoを使わない攻撃はここにHitBoxを入れましょう")]
        public GameObject hitBox;
    }

    /// <summary>
    /// アニメーションごとのボディの設定    
    /// 0:idle
    /// 1:右パンチ
    /// 2:左パンチ
    /// 3:右キック
    /// 4:左キック
    /// 5:突進
    /// 6:よろけ
    /// </summary>
    [SerializeField] Body[] AnimationBody;

    /// <summary>
    /// ボスのアニメーションを動かします
    /// 0:idle
    /// 1:右パンチ
    /// 2:左パンチ
    /// 3:右キック
    /// 4:左キック
    /// 5:突進
    /// 6:よろけ
    /// </summary>
    public int bossState = 0;

    [SerializeField] EnemyAI enemyAI;

    [Header("土ぼこりを出す左右の足の位置")]
    [SerializeField] Transform leftFoot;
    [SerializeField] Transform rightFoot;

    // Update is called once per frame
    void Update()
    {
        m_Animator.SetInteger("AnimationTransition", bossState);
        //Debug.Log("NowBossState: " + bossState);
    }

    public bool IsIdle()
    {
        AnimatorStateInfo animatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
        return animatorStateInfo.IsName("P_Idle") && !m_Animator.IsInTransition(0);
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
        bossState = 0;
        //Debug.Log("Idled");
    }
    
    public void SetHitBoxOn(int animationNumber)
    {
        Body body = AnimationBody[animationNumber];
        if (body.bodyInfo != null)
            body.bodyInfo.SetHitboxOn();       // パンチ・キックなど
        else if (body.hitBox != null)
            body.hitBox.SetActive(true);       // 突進(部位関係無い攻撃)

        if(EffectManager.SpawnEffect != null)
        {
            Vector3 attackPosition = transform.position;
            if (body.bodyInfo != null)
                attackPosition = body.bodyInfo.transform.position;
            else if (body.hitBox != null)
                attackPosition = body.hitBox.transform.position;

            EffectManager.SpawnEffect.SpawnAttackDirtEffect(OnGroundPosition(attackPosition));
        }

        // よろけ耐性解除
        if (enemyAI != null)
            enemyAI.OnAttackFired();
    }

    public void SetHitBoxOff(int animationNumber)
    {
        Body body = AnimationBody[animationNumber];
        if (body.bodyInfo != null)
            body.bodyInfo.SetHitboxOff();       // パンチ・キックなど
        else if (body.hitBox != null)
            body.hitBox.SetActive(false);       // 突進(部位関係無い攻撃)
    }

    /// <summary>
    /// 全ての攻撃の当たり判定を消す
    /// </summary>
    public void SetAllHitBoxOff()
    {
        foreach (Body body in AnimationBody)
        {
            if (body.bodyInfo != null)
                body.bodyInfo.SetHitboxOff();
            if (body.hitBox != null)
                body.hitBox.SetActive(false);
        }
    }

    Vector3 OnGroundPosition(Vector3 position)
    {
        if (enemyAI != null)
            position.y = enemyAI.transform.position.y;
        return position;
    }

    public void PlayPunchSE()
    {
        SoundManager.playSound.PlayBossPunchSE();
    }

    public void PlayKickSE()
    {
        SoundManager.playSound.PlayBossKickSE();
    }

    public bool IsPlaying(string stateName)
    {
        return m_Animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }

    public void PlayChargeSE()
    {
        SoundManager.playSound.PlayBossChargeSE();
    }

    public void PlayWalkSE()
    {
        SoundManager.playSound.PlayBossWalkSE();

        if (EffectManager.SpawnEffect == null || leftFoot == null || rightFoot == null)
            return;

        Transform foot = leftFoot;
        if (rightFoot.position.y < leftFoot.position.y)
            foot = rightFoot;

        EffectManager.SpawnEffect.SpawnWalkDirtEffect(OnGroundPosition(foot.position));
    }

    /// <summary>
    /// 指定した位置までアニメが進んだか。範囲は0~1
    /// </summary>
    public bool IsPlayedPast(string stateName, float normalizedTime)
    {
        AnimatorStateInfo info = m_Animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName(stateName) && info.normalizedTime >= normalizedTime && !m_Animator.IsInTransition(0);
    }

    /// <summary>
    /// 突進用。呼ばれたら次のアニメーションへ遷移する。
    /// </summary>
    public void GoNextState()
    {
        m_Animator.SetTrigger("Next");
    }
}
