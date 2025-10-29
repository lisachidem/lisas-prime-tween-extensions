using UnityEngine;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class PositionCurveTween : TweenBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Transform _pointATransform;
        [SerializeField] private Transform _pointBTransform;
        [SerializeField] private Transform _controlPointTransform;

        [Header("Tween Settings")]
        [SerializeField] private float _duration = 5f;

        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private int _cycles = 1;
        [SerializeField] private AnimationCurve _animationCurve;

        [Header("Random Control Point")]
        [SerializeField] private bool _randomControlPoint;

        [SerializeField] private float _controlPointOffset = 3f;

        private Vector3 _pointA;
        private Vector3 _pointB;
        private Vector3 _controlPoint;

        public float RandomControlPointOffset
        {
            get => _controlPointOffset;
            set => _controlPointOffset = value;
        }

        public bool RandomControlPoint
        {
            get => _randomControlPoint;
            set => _randomControlPoint = value;
        }

        public Vector3 PointA
        {
            get => _pointA;
            set => _pointA = value;
        }

        public Vector3 PointB
        {
            get => _pointB;
            set => _pointB = value;
        }

        public Vector3 ControlPoint
        {
            get => _controlPoint;
            set => _controlPoint = value;
        }

        public override Tween PlayTween()
        {
            PrimeTweenConfig.warnZeroDuration = false;
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;

            var pointA = _pointATransform ? _pointATransform.position : PointA;
            var pointB = _pointBTransform ? _pointBTransform.position : PointB;
            var controlPoint = _controlPointTransform ? _controlPointTransform.position : ControlPoint;

            if (_randomControlPoint)
            {
                controlPoint = GetRandomControlPoint2D(pointA, pointB, _controlPointOffset);
            }

            Tween = Tween.Custom(0f, 1f, _duration, onValueChange: t =>
            {
                var curvedPos = CalculateQuadraticBezier(pointA, controlPoint, pointB, t);
                _target.position = curvedPos;
            }, _ease == Ease.Custom ? _animationCurve : _ease);

            Tween.SetRemainingCycles(_cycles);
            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }

        private Vector3 GetRandomControlPoint2D(Vector3 pointA, Vector3 pointB, float maxOffset = 3f)
        {
            var midPoint = (pointA + pointB) * 0.5f;
            var direction = pointB - pointA;
            var perpendicular = new Vector2(-direction.y, direction.x).normalized;
            var offsetAmount = Random.Range(-maxOffset, maxOffset);
            var offset = perpendicular * offsetAmount;
            return midPoint + (Vector3)offset;
        }

        private Vector3 CalculateQuadraticBezier(Vector3 a, Vector3 c, Vector3 b, float t)
        {
            var u = 1 - t;
            return u * u * a + 2 * u * t * c + t * t * b;
        }
    }
}