using UnityEngine;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class RotationTween : TweenBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _duration = 5f;
        [SerializeField] private Vector3 _startRotationEuler = new(0, 0, 0);
        [SerializeField] private Vector3 _endRotationEuler = new(0, 0, 360);
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private int _cycles = 1;

        public override Tween PlayTween()
        {
            var lastAppliedEuler = Vector3.zero;

            _target.Rotate(_startRotationEuler, Space.Self);

            Tween = Tween.Custom(0f, 1f, _duration, onValueChange: t =>
            {
                var currentEuler = _endRotationEuler * t;
                var deltaEuler = currentEuler - lastAppliedEuler;

                _target.Rotate(deltaEuler, Space.Self);

                lastAppliedEuler = currentEuler;
            }, _ease);

            Tween.SetRemainingCycles(_cycles);

            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }
    }
}