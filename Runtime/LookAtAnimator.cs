using System.Collections.Generic;
using UnityEngine;

namespace HunterAllen.AnimationSystem
{
    public class LookAtAnimator : MonoBehaviour
    {
        [Header("Profile")]
        [SerializeField]
        LookAtProfile _profile;

        [Header("Components")]
        [SerializeField]
        List<LookAtTransform> _transforms;

        public LookAtTarget CurrentTarget;

        List<LookAtHandler> _lookAtHandlers = new();
        
        void Awake()
        {
            _lookAtHandlers.Clear();
            foreach (var t in _transforms)
            {
                _lookAtHandlers.Add(new(t, _profile));
            }
        }

        void Update()
        {
            if (CurrentTarget == null) return;

            float lookAtVariation = Random.Range(1f - (_profile.Variation * 2f), 1f);
            float lookAtFrequency = Random.Range(0.3f, 1f);

            foreach (var handler in _lookAtHandlers)
            {
                handler.HandleVariation(lookAtVariation, lookAtFrequency);
                handler.LookAtPoint(CurrentTarget);
            }
        }

        public void ProvidePoint(LookAtTarget target)
        {
            CurrentTarget = target;
            foreach (var handler in _lookAtHandlers)
            {
                handler.ProvidePoint(CurrentTarget);
            }
        }
        public void ClearPoint() => CurrentTarget = null;
    }
    class LookAtHandler
    {
        Transform _transform;
        LookAtProfile _profile;

        float _variationCooldown;
        float _lookAtAmount;

        Quaternion _initialRotation;
        Quaternion _worldInitialRotation => _transform.parent.rotation * _initialRotation;
        Quaternion _offset;

        Vector3 _lookDirection;
        Vector3 _prevLookDirection;
        Quaternion _targetRotation;
        Quaternion _finalRotation;

        public LookAtHandler(LookAtTransform transform, LookAtProfile profile)
        {
            _transform = transform.Transform;
            _profile = profile;

            _initialRotation = _transform.localRotation;
            _offset = Quaternion.Euler(transform.InitialEulerAnglesOffset);
            _lookAtAmount = _profile.LookAtStrength;
        }
        
        public void LookAtPoint(LookAtTarget target)
        {
            if (target)
            {
                // Create look rotation direction
                _lookDirection = (target.transform.position - _transform.position).normalized;
                _targetRotation = Quaternion.LookRotation(_lookDirection);

                // Final rotation
                if (_prevLookDirection != _lookDirection)
                {
                    _prevLookDirection = _lookDirection;
                    SetTargetRotation();
                }

                _variationCooldown -= Time.deltaTime;
            }
            else
                _finalRotation = _initialRotation;

            if (_profile.Smoothness == 0)
                _transform.rotation = _finalRotation;
            else
                _transform.rotation = Quaternion.Slerp(_transform.rotation, _finalRotation, 1f - Mathf.Exp(-Time.deltaTime * Mathf.Clamp01(1 - _profile.Smoothness) * 30f));
        }
        public void HandleVariation(float lookAtVariation, float lookAtFrequency)
        {
            // Look at amount/varation
            if (_profile.Variation > 0 && _variationCooldown <= 0)
            {
                _lookAtAmount = _profile.LookAtStrength * lookAtVariation;
                _variationCooldown = lookAtFrequency / _profile.VariationFrequency;
                SetTargetRotation();
            }
        }

        void SetTargetRotation()
        {
            float angle = Mathf.Abs(Quaternion.Angle(_initialRotation, _targetRotation) * _lookAtAmount);
            // float lerpAmount = 1f;
            float lerpAmount = Mathf.Clamp01(1f - ((angle - _profile.MaxLookAtAngle) / (_profile.MaxLookAtAngle * 4f)));
            _finalRotation = Quaternion.SlerpUnclamped(_worldInitialRotation, _targetRotation, _lookAtAmount * lerpAmount) * _offset;
        }

        public void ProvidePoint(LookAtTarget target)
        {
            _variationCooldown = 0f;
            LookAtPoint(target);
        }
    }
    [System.Serializable]
    struct LookAtTransform
    {
        public Transform Transform;
        public Vector3 InitialEulerAnglesOffset;
    }
}