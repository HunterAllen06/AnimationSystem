using System.Collections.Generic;
using UnityEngine;

namespace HunterAllen.AnimationSystem
{
    public class LookAtTargetProvider : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField]
        List<LookAtAnimator> _lookAtAnimators = new();

        [SerializeField]
        List<LookAtTarget> _targetsToIgnore = new();

        [Header("Profile")]
        [Range(0f, 30f)]
        [SerializeField]
        float _lookAtDuration;

        [Header("Searching")]
        [SerializeField]
        float _searchRadius;

        [Header("Searching")]
        [SerializeField]
        float _searchCooldownMin = 1f, _searchCooldownMax = 2f;

        [Header("Searching")]
        [SerializeField]
        float _memoryCooldown = 10f;

        [SerializeField]
        LayerMask _searchLayer;

        LookAtTarget _currentTarget;
        float _searchElapsed;
        float _memoryElapsed;
        float _lookingElapsed;
        
        void Update()
        {
            if (_lookAtDuration != 0 && (_lookingElapsed += Time.deltaTime) > _lookAtDuration)
            {
                if (_currentTarget != null)
                {
                    _currentTarget = null;
                    _lookAtAnimators.ForEach(x => x.ClearPoint());
                }
            }
            
            if ((_memoryElapsed -= Time.deltaTime) <= 0)
            {
                _memoryElapsed = _memoryCooldown;
                _alreadyLookedAtTargets.Clear();
            }
            
            if ((_searchElapsed -= Time.deltaTime) > 0) return;

            CheckForLookAtTargets();
        }

        Collider[] _colliders = new Collider[16];
        Stack<LookAtTarget> _alreadyLookedAtTargets = new(5);
        void CheckForLookAtTargets()
        {
            _searchElapsed = Random.Range(_searchCooldownMin, _searchCooldownMax);
            
            int count = Physics.OverlapSphereNonAlloc(transform.position, _searchRadius, _colliders, _searchLayer);
            if (count == 0) return;

            var closest = 99f;
            LookAtTarget closestTarget = null;
            bool sameResults = true;

            for (int i = 0; i < count; i++)
            {
                var collider = _colliders[i];
                if (!collider.TryGetComponent(out LookAtTarget target) || _targetsToIgnore.Contains(target)) continue;

                var distance = Vector3.Distance(transform.position, target.transform.position);
                bool alreadyLookedAtClosestTarget = _alreadyLookedAtTargets.Contains(closestTarget);
                bool alreadyLookedAt = _alreadyLookedAtTargets.Contains(target);

                sameResults = sameResults && alreadyLookedAt;
                
                if (closestTarget == null || (distance < closest && !alreadyLookedAt) || alreadyLookedAtClosestTarget)
                {
                    closest = distance;
                    closestTarget = target;
                }
            }

            if (sameResults) _alreadyLookedAtTargets.Clear();

            if (closestTarget != _currentTarget)
            {
                _currentTarget = closestTarget;
                _alreadyLookedAtTargets.Push(closestTarget);
                _alreadyLookedAtTargets.TrimExcess();
                _lookAtAnimators.ForEach(x => x.ProvidePoint(closestTarget));
                _lookingElapsed = 0f;
            }
        }
    }
}