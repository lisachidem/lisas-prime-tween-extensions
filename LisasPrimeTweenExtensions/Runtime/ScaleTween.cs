using UnityEngine;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class ScaleTween : TweenBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _scale;
        [SerializeField] private float _duration = 5f;
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private int _cycles = 1;

        public override Tween PlayTween()
        {
            PrimeTweenConfig.warnZeroDuration = false;

            Tween = Tween.Scale(_target, _scale, _duration, _ease);
            
            Tween.SetRemainingCycles(_cycles);

            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }
    }
}