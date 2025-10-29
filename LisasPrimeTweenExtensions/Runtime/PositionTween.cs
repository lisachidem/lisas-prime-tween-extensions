using UnityEngine;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class PositionTween : TweenBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Transform _destination;
        [SerializeField] private float _duration = 5f;
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private int _cycles = 1;

        private Vector3 _destinationVector;

        public Vector3 PointA
        {
            get => _destinationVector;
            set => _destinationVector = value;
        }

        public override Tween PlayTween()
        {
            PrimeTweenConfig.warnZeroDuration = false;
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;

            var pointA = _destination == null ? PointA : _destination.position;

            Tween = Tween.Position(_target, pointA, _duration, _ease);

            Tween.SetRemainingCycles(_cycles);

            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }
    }
}