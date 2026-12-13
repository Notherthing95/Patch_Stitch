using UnityEngine;

public class StitchEffectManager : MonoBehaviour
{
    [SerializeField] GameObject stitchEffect;

    /// <summary>
    /// çƒê∂éûä‘ åoÇ¡ÇΩÇÁè¡Ç¶ÇÈ
    /// </summary>
    const float PlayTime = 0.5f;

    public void SpawnEffect(Vector3 position)
    {
        GameObject effect = Instantiate(stitchEffect);
        Destroy(effect, PlayTime);

        effect.transform.position = position;

        //0Ç©1Çï‘Ç∑
        int flip = Random.Range(0, 2);
        if(flip == 1)
        {
            effect.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}
