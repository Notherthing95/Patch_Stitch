using UnityEngine;

public class BGMTrigger : MonoBehaviour
{
    [SerializeField] AudioClip BGM;
    [SerializeField] float fadeInTime = 1.5f;

    bool _isPlayed;

    void OnTriggerEnter(Collider other)
    {
        if (_isPlayed || !other.CompareTag("Player"))
            return;

        _isPlayed = true;
        SoundManager.playSound.PlayBGM(BGM, fadeInTime);
        LogManager.WriteLog("ボス戦スタート",null);
    }
}
