using UnityEngine;

public class SoundManager : MonoBehaviour
{
    AudioSource audioSource_SE;
    // TODO:上から2つ目のAudioSourceを入れる。これだとわかりにくいので勝手に入れてくれるようにする
    [SerializeField] AudioSource audioSource_BGM;

    public static SoundManager playSound { get; private set; }

    [Header("ここにStitchingフォルダから自由にSEを入れて試してみよう")]
    [SerializeField] AudioClip PlayerWalkSE;
    [SerializeField] AudioClip PlayerDamageSE;
    [SerializeField] AudioClip StitchSE;
    [SerializeField] AudioClip MissStitchSE;
    [SerializeField] AudioClip TamadomeFinishSE;
    [SerializeField] AudioClip TamadomeStartSE;
    [SerializeField] AudioClip PlayerDodgeSE;


    [SerializeField] AudioClip BossPunchSE;
    [SerializeField] AudioClip BossKickSE;
    [SerializeField] AudioClip BossDamageSE;
    [SerializeField] AudioClip BossWalkSE;
    [SerializeField] AudioClip BossChargeSE;

    [SerializeField] AudioClip StageClearSound;

    [SerializeField] AudioClip SelectSE;
    [SerializeField] AudioClip DecideSE;




    [Header("シーン開始時に流すBGM")]
    [SerializeField] AudioClip startBGM;
    [SerializeField] float startFadeInTime = 1f;

    //[Header("BGMの音量")]
    //[SerializeField]  float bgmVolume = 0.5f;
    //SettingManagerの方に上書きされてしまうため、変更
    public float bgmVolume { get; set; } = 0.5f;

    float _previousBgmVolume = 0.5f; //追加

    public float seVolume { get; set; } //追加

    // フェード用
    private bool _isFading;
    private float _fadeFrom;
    private float _fadeTo;
    private float _fadeTime;
    private float _fadeTimer;
    private bool _stopAfterFade;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        playSound = this;
        audioSource_SE = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (startBGM != null)
            PlayBGM(startBGM, startFadeInTime);
    }
    // Update is called once per frame
    void Update()
    {
        if (_isFading)
        {
            _fadeTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_fadeTimer / _fadeTime);    // 値を0から1の範囲に修正する
            audioSource_BGM.volume = Mathf.Lerp(_fadeFrom, _fadeTo, t);

            if (t >= 1f)
            {
                _isFading = false;
                if (_stopAfterFade)
                    audioSource_BGM.Stop();
            }
        }
        else
        {   //追加
            if (_previousBgmVolume != bgmVolume)
            {
                audioSource_BGM.volume = bgmVolume;
            }
            _previousBgmVolume = bgmVolume;
        }
    }

    void OnDestroy()
    {
        if (playSound == this)
            playSound = null;
    }

    public void PlayBGM(AudioClip clip, float fadeInTime)
    {
        if (clip == null)
            return;

        audioSource_BGM.clip = clip; // BGMのセット
        audioSource_BGM.loop = true; // ループ再生
        audioSource_BGM.volume = 0f;
        audioSource_BGM.Play();
        StartFadeInOut(0f, bgmVolume, fadeInTime, false);
    }
    public void FadeOutBGM(float waitTime)
    {
        if (!audioSource_BGM.isPlaying)
            return;

        StartFadeInOut(audioSource_BGM.volume, 0f, waitTime, true);
    }
    public void StartFadeInOut(float from, float to, float time, bool stopAfter)
    {
        _fadeFrom = from;
        _fadeTo = to;
        _fadeTime = time;
        _fadeTimer = 0f;
        _stopAfterFade = stopAfter;
        _isFading = true;

        if (time <= 0f)
        {
            audioSource_BGM.volume = to;
            _isFading = false;
            if (stopAfter)
                audioSource_BGM.Stop();
        }
    }

    /// <summary>
    /// SEを鳴らす。nullならば何もしない
    /// </summary>
    private void Play(AudioClip clip)
    {
        if (clip == null)
            return;
        audioSource_SE.volume = seVolume;
        audioSource_SE.PlayOneShot(clip);
    }

    public void PlayAttackSE()
    {
        Play(StitchSE);
    }

    public void PlayMissStitchSE()
    {
        Play(MissStitchSE);
    }

    public void PlayBossPunchSE()
    {
        Play(BossPunchSE);
    }

    public void PlayBossKickSE()
    {
        Play(BossKickSE);
    }
    public void PlayPlayerDamageSE()
    {
        Play(PlayerDamageSE);
    }
    public void PlayTamadomeFinishSE()
    {
        Play(TamadomeFinishSE);
    }
    public void PlayBossDamageSE()
    {
        Play(BossDamageSE);
    }
    public void PlayPlayerWalkSE()
    {
        Play(PlayerWalkSE);
    }
    public void PlayBossWalkSE()
    {
        Play(BossWalkSE);
    }
    public void PlayBossChargeSE()
    {
        Play(BossChargeSE);
    }
    public void PlayTamadomeStartSE()
    {
        Play(TamadomeStartSE);
    }

    public void PlayStageClearSound()
    {
        Play(StageClearSound);
    }
    public void PlaySelectSE()
    {
        Play(SelectSE);
    }
    public void PlayDecideSE()
    {
        Play(DecideSE);
    }

    public void PlayDodgeSE()
    {
        Play(PlayerDodgeSE);
    }


}
