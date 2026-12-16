using UnityEngine;

namespace HunterAllen.AnimationSystem
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "LookAtProfile", menuName = "Animation System/Look At Profile")]
    public class LookAtProfile : ScriptableObject
    {
        [Range(-1f, 1f)]
        [Tooltip("How much to look at the target.")]
        public float LookAtStrength = 1f;

        [Range(0f, 180f)]
        [Tooltip("Max angle allowed to look at target.")]
        public float MaxLookAtAngle = 70f;

        [Range(0f, 1f)]
        [Tooltip("How much to look in the opposite direction.")]
        public float Variation = 0.1f;

        [Range(0f, 1f)]
        [Tooltip("How often to look in the opposite direction.")]
        public float VariationFrequency = 0.1f;

        [Range(0f, 0.99f)]
        [Tooltip("How smooth rotation should be.")]
        public float Smoothness = 0.05f;
    }
}