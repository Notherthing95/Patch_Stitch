using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager SpawnEffect {  get; private set; }

    [SerializeField] GameObject stitchEffect;


    void Awake()
    {
        SpawnEffect = this;
    }

    public  void SpawnStitchEffect(Transform transform)
    {
        const float PlayTime = 0.5f;

        GameObject effect = Instantiate(stitchEffect);
        Destroy(effect, PlayTime);

        effect.transform.position = transform.position;
        effect.transform.rotation = transform.rotation;

        //0‚©1‚ð•Ô‚·
        int flip = Random.Range(0, 2);
        Debug.Log(flip);
        if (flip == 1)
        {
            effect.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}
