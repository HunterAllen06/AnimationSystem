using UnityEngine;

namespace HunterAllen.AnimationSystem
{
    public class LookAtTarget : MonoBehaviour
    {
        [ContextMenu("Add Collider")]
        void AddCollider()
        {
            var col = gameObject.AddComponent<SphereCollider>();
            col.radius = 0.01f;
        }
    }
}