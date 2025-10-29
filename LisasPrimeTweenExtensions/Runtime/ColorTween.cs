using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class ColorTween : TweenBehaviour
    {
        [SerializeField] private Graphic _target;
        [SerializeField] private Color _startColor = Color.white;
        [SerializeField] private Color _endColor = Color.white;
        [SerializeField] private float _duration = 5f;
        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private int _cycles = 1;

        public Color StartColor
        {
            get => _startColor;
            set => _startColor = value;
        }

        public Color EndColor
        {
            get => _endColor;
            set => _endColor = value;
        }

        public override Tween PlayTween()
        {
            _target.color = _startColor;

            Tween = Tween.Color(_target, _endColor, _duration, _ease);

            Tween.SetRemainingCycles(_cycles);
            
            Tween.OnComplete(() => OnCompleteCallback?.Invoke());

            return Tween;
        }
    }
}