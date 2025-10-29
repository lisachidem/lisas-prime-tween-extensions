using UnityEngine;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class TimerTween : TweenBehaviour
    {
        [SerializeField] private float _duration = 5f;
        [SerializeField] private int _cycles = 1;

        public override Tween PlayTween()
        {
            PrimeTweenConfig.warnZeroDuration = false;
            PrimeTweenConfig.warnEndValueEqualsCurrent = false;

            Tween = Tween.Delay(_duration);
            Tween.SetRemainingCycles(_cycles);
            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }
    }
}