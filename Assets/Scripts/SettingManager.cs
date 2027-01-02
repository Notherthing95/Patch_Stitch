using UnityEngine;

public class SettingManager : MonoBehaviour
{
    public static SettingManager Instance { get; private set; }

    public float yawSensitivity { get; private set; } = 2f;
    public float pitchSensitivity { get; private set; } = 2f;
    public bool isInvertYaw { get; private set; }
    public bool isInvertPitch { get; private set; }

    public float bgmVolume { get; private set; } = 0.5f;
    public float seVolume { get; private set; } = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetYawSensitivity(float yawSensitivity)
    {
        this.yawSensitivity = yawSensitivity;
    }

    public void SetPitchSensitivity(float pitchSensitivity)
    {
        this.pitchSensitivity = pitchSensitivity;
    }

    public void SetIsInvertYaw(bool isInvertYaw)
    {
        this.isInvertYaw = isInvertYaw;
    }

    public void SetIsInvertPitch(bool isInvertPitch)
    {
        this.isInvertPitch = isInvertPitch;
    }

    public void SetBGMVolume(float bgmVolume)
    {
        this.bgmVolume = bgmVolume;
    }

    public void SetSEVolume(float seVolume)
    {
        this.seVolume = seVolume;
    }
}
