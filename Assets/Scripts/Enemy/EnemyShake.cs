using UnityEngine;


/// <summary>
/// ƒvƒŒƒCƒ„[‚ÌUŒ‚‚ª“–‚½‚Á‚½‚É—h‚ê‚é‰‰o
/// </summary>
public class EnemyShake : MonoBehaviour
{
    [Header("—h‚ê‚é‘å‚«‚³")]
    [SerializeField] float shakePower = 0.05f;
    [Header("—h‚ê‚é•b”")]
    [SerializeField] float shakeDuration = 0.1f;

    Vector3 _basePosition;  // —h‚ê‚é’¼‘O‚ÌˆÊ’u
    float _timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _basePosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        // “®‚¢‚Ä‚È‚©‚Á‚½‚çreturn;
        if (_timer <= 0f)
            return;

        _timer -= Time.unscaledDeltaTime;
        if (_timer > 0f)
            transform.localPosition = _basePosition + Random.insideUnitSphere * shakePower;
        else
            transform.localPosition = _basePosition;    // I‚í‚èŸ‘æAŒ³‚ÌˆÊ’u‚É
    }

    /// <summary>
    /// “G‚ğ—h‚ç‚·
    /// </summary>
    public void Shake()
    {
        _timer = shakeDuration;
    }
}
