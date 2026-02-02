using UnityEngine;

namespace Steambound.Level
{
    [CreateAssetMenu(fileName = "NewLeg", menuName = "Steambound/Leg Data")]
    public class LegData : ScriptableObject
    {
        [Header("Basic Info")]
        public string legName = "New Leg";
        [TextArea(2, 4)]
        public string description;

        [Header("Timing")]
        [Tooltip("Target time in seconds for 3-star rating")]
        public float TargetTime = 120f;

        [Header("Narrative")]
        [TextArea(2, 4)]
        public string openingFlavor;
        [TextArea(2, 4)]
        public string completionFlavor;
    }
}
