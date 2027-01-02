using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    SettingManager _settingManager;

    [SerializeField] Slider yawSensitivity;
    [SerializeField] Slider pitchSensitivity;
    [SerializeField] Toggle isInvertYaw;
    [SerializeField] Toggle isInvertPitch;
    [SerializeField] Slider bgmVolume;
    [SerializeField] Slider seVolume;

    [SerializeField] CameraController playerCamera;
    [SerializeField] SoundManager soundManager;

    void OnEnable()
    {
        yawSensitivity.onValueChanged.AddListener(_settingManager.SetYawSensitivity);
        pitchSensitivity.onValueChanged.AddListener(_settingManager.SetPitchSensitivity);
        isInvertYaw.onValueChanged.AddListener(_settingManager.SetIsInvertYaw);
        isInvertPitch.onValueChanged.AddListener(_settingManager.SetIsInvertPitch);
        bgmVolume.onValueChanged.AddListener(_settingManager.SetBGMVolume);
        seVolume.onValueChanged.AddListener(_settingManager.SetSEVolume);
    }

    void OnDisable()
    {
        yawSensitivity.onValueChanged.RemoveAllListeners();
        pitchSensitivity.onValueChanged.RemoveAllListeners();
        isInvertYaw.onValueChanged.RemoveAllListeners();
        isInvertPitch.onValueChanged.RemoveAllListeners();
        bgmVolume.onValueChanged.RemoveAllListeners();
        seVolume.onValueChanged.RemoveAllListeners();
    }

    void Awake()
    {
        _settingManager = GameObject.Find("SettingManager").GetComponent<SettingManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //マネージャーから数値を取る
        yawSensitivity.SetValueWithoutNotify(_settingManager.yawSensitivity);
        pitchSensitivity.SetValueWithoutNotify(_settingManager.pitchSensitivity);
        isInvertYaw.SetIsOnWithoutNotify(_settingManager.isInvertYaw);
        isInvertPitch.SetIsOnWithoutNotify(_settingManager.isInvertPitch);
        bgmVolume.SetValueWithoutNotify(_settingManager.bgmVolume);
        seVolume.SetValueWithoutNotify(_settingManager.seVolume);
    }

    // Update is called once per frame
    void Update()
    {
        ChangeCameraSettings();
        ChangeAudioSettings();
    }

    void ChangeCameraSettings()
    {
        if (playerCamera == null) return;
        playerCamera.yawSensitivity = _settingManager.yawSensitivity;
        playerCamera.pitchSensitivity = _settingManager.pitchSensitivity;
        playerCamera.isInvertYaw = _settingManager.isInvertYaw;
        playerCamera.isInvertPitch = _settingManager.isInvertPitch;
    }

    void ChangeAudioSettings()
    {
        if (soundManager == null) return;
        soundManager.bgmVolume = _settingManager.bgmVolume;
        soundManager.seVolume = _settingManager.seVolume;
    }
}
