using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager SpawnEffect {  get; private set; }

    [SerializeField] GameObject stitchEffect;
    [SerializeField] GameObject sparkleEffect;
    [SerializeField] GameObject finishSparkleEffect;

    [Tooltip("縫ったエフェクトが消えるまでにかかる秒数")]
    [SerializeField] float sparkleTime = 1f;
    [Tooltip("玉留めのSparcleを消すまでの秒数")]
    [SerializeField] float finishSparkleTime = 1f;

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

        //0か1を返す
        int flip = Random.Range(0, 2);
        Debug.Log(flip);
        if (flip == 1)
        {
            effect.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    /// <summary>
    /// 玉留めした場所にSparcleを出す
    /// </summary>
    public void SpawnFinish(Vector3 position)
    {
        Spawn(finishSparkleEffect, position, finishSparkleTime);
    }

    /// <summary>
    /// 治し切った部位にキラキラを出す
    /// </summary>
    public void SpawnSparkle(Vector3 position)
    {
        Spawn(sparkleEffect, position, sparkleTime);
    }

    /// <summary>
    /// エフェクトを出して、指定した時間経ったら消す
    /// </summary>
    void Spawn(GameObject prefab, Vector3 position, float time)
    {
        if (prefab == null)
            return;

        GameObject effect = Instantiate(prefab, position, Quaternion.identity);
        Destroy(effect, time);
    }
}
