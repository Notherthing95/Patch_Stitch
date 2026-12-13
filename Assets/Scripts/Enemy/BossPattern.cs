using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "BossPatternSet", menuName = "PatchStitch/Boss Pattern")]
public class BossPattern : ScriptableObject
{
    [System.Serializable]
    public class BossPatternClass
    {
        public string name = "デフォルト";

        [Tooltip("出す攻撃の名前を順に")]
        public string[] attackNames = { "右パンチ", "左パンチ", "右キック", "左キック", "突進" };
        [Tooltip("確率（近接）")]
        public float nearWeight = 1f;
        [Tooltip("確率（遠方）")]
        public float farWeight = 1f;
        [Tooltip("このパターンが終わった隙秒数。マイナスであればrecoverTimeを使う")]
        public float recoverTime = -1f;
        [Tooltip("一撃目に採用するかどうか")]
        public bool canUseFirstAttack = false;
    }

    [Tooltip("近接と遠方の境界。これより近いとnearWeightを使う")]
    public float nearDistance = 4f;

    public List<BossPatternClass> patterns = new List<BossPatternClass>();
}
