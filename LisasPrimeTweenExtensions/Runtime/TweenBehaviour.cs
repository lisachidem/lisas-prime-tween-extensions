using UnityEngine;
using UnityEngine.Events;
using PrimeTween;

namespace LisasPrimeTweenExtensions.Runtime
{
    public class TweenBehaviour : MonoBehaviour
    {
        protected Tween Tween;
        [SerializeField] protected UnityEvent OnCompleteCallback;

        public virtual void JumpStart()
        {
            PlayTween();
        }
        
        public virtual Tween PlayTween()
        {
            return Tween;
        }

        public virtual void StopTween()
        {
            Tween.Stop();
        }
        
        public void PlayTweenCall()
        {
            PlayTween();
        }
    }
}