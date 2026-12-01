using UnityEngine;

public class BearSilhouetteController : MonoBehaviour
{
    enum BearParts { RightArmRed, RightArmBrown, LeftArmRed, LeftArmBrown, RightFootRed, RightFootBrown, LeftFootRed, LeftFootBrown }

    [SerializeField] BodyInfo rightArm;
    [SerializeField] BodyInfo leftArm;
    [SerializeField] BodyInfo rightFoot;
    [SerializeField] BodyInfo leftFoot;

    [Tooltip("0:" + nameof(BearParts.RightArmRed)
        + "\n1:" + nameof(BearParts.RightArmBrown)
        + "\n2:" + nameof(BearParts.LeftArmRed)
        + "\n3:" + nameof(BearParts.LeftArmBrown)
        + "\n4:" + nameof(BearParts.RightFootRed)
        + "\n5:" + nameof(BearParts.RightFootBrown)
        + "\n6:" + nameof(BearParts.LeftFootRed)
        + "\n7:" + nameof(BearParts.LeftFootBrown))]
    [SerializeField] GameObject[] bearSilhouettes = new GameObject[8];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i =0; i < bearSilhouettes.Length; i++)
        {
            if(i % 2 == 0)
            {
                bearSilhouettes[i].SetActive(true);
            }
            else
            {
                bearSilhouettes[i].SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (rightArm.isRepaired && bearSilhouettes[(int)BearParts.RightArmRed].activeSelf)
        {
            bearSilhouettes[(int)BearParts.RightArmRed].SetActive(false);
            bearSilhouettes[(int)BearParts.RightArmBrown].SetActive(true);
        }

        if (leftArm.isRepaired && bearSilhouettes[(int)BearParts.LeftArmRed].activeSelf)
        {
            bearSilhouettes[(int)BearParts.LeftArmRed].SetActive(false);
            bearSilhouettes[(int)BearParts.LeftArmBrown].SetActive(true);
        }

        if (rightFoot.isRepaired && bearSilhouettes[(int)BearParts.RightFootRed].activeSelf)
        {
            bearSilhouettes[(int)BearParts.RightFootRed].SetActive(false);
            bearSilhouettes[(int)BearParts.RightFootBrown].SetActive(true);
        }

        if (leftFoot.isRepaired && bearSilhouettes[(int)BearParts.LeftFootRed].activeSelf)
        {
            bearSilhouettes[(int)BearParts.LeftFootRed].SetActive(false);
            bearSilhouettes[(int)BearParts.LeftFootBrown].SetActive(true);
        }
    }
}
