using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class TweenSequence : MonoBehaviour
    {
        [SerializeField] private bool _playOnEnabled;
        [SerializeField] private int _cycles = 1;
        [SerializeField] private List<TweenSequenceElement> _sequenceElements;
        [SerializeField] private UnityEvent OnCompleteCallback;

        private Sequence _sequence;

        private void OnEnable()
        {
            if (_playOnEnabled)
            {
                PlaySequence();
            }
        }

        private void OnDisable()
        {
            StopSequence();
        }

        public void PlaySequenceCallback()
        {
            PlaySequence();
        }

        public Sequence PlaySequence()
        {
            _sequence = Sequence.Create();

            foreach (var sequenceElement in _sequenceElements)
            {
                if (sequenceElement.IsParallel)
                {
                    _sequence.Group(sequenceElement.TweenBehaviour.PlayTween());
                }
                else
                {
                    _sequence.Chain(sequenceElement.TweenBehaviour.PlayTween());
                }
            }

            _sequence.SetRemainingCycles(_cycles);

            _sequence.OnComplete(() => OnCompleteCallback?.Invoke());

            return _sequence;
        }

        public Sequence StopSequence()
        {
            _sequence.Stop();

            return _sequence;
        }

        public bool IsPlaying()
        {
            return _sequence.isAlive;
        }
    }
}