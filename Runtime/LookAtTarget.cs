using UnityEngine;

namespace HunterAllen.AnimationSystem
{
    public class LookAtTarget : MonoBehaviour
    {
        // TO DO: Add importance/priority (a 'look at me!' value, good for loud sounds or big objects)
        
        [ContextMenu("Add Collider")]
        void AddCollider()
        {
            var col = gameObject.AddComponent<SphereCollider>();
            col.radius = 0.01f;
        }
    }
}