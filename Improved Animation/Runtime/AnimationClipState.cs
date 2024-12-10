using System;
using ImprovedTimers;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Dev.AnimationSystem
{
    public class AnimationClipState : IDisposable
    {
        public AnimationClip Clip => _animationClipPlayable.GetAnimationClip();

        public double NormalizedTime => _animationClipPlayable.GetTime() / _length;

        public double Length => _length;
        
        private AnimationClipPlayable _animationClipPlayable;

        public Action OnEnd;

        private CountdownTimer _countdownTimer;

        private double _length;

        public AnimationClipState(AnimationClipPlayable animationClipPlayable)
        {
            _animationClipPlayable = animationClipPlayable;
            _length = Clip.length * (1f / _animationClipPlayable.GetSpeed());
            
            _countdownTimer = new CountdownTimer((float)_length);
            _countdownTimer.OnEnd += OnTimerEnd;
            _countdownTimer.Start();
        }

        public void SetTime(double normalizedStartTime)
        {
            var updateTime = (1 - normalizedStartTime) * _length;

            _animationClipPlayable.SetTime(normalizedStartTime * _length);
            _countdownTimer.Reset((float)updateTime);

            Debug.Log($"Set Time =  Clip Name : {Clip.name} \n Normalized Time : {normalizedStartTime} Start Time : {_animationClipPlayable.GetTime()} Intended Start Time : {normalizedStartTime * _length}");
        }

        private void OnTimerEnd()
        {
            OnEnd?.Invoke();
        }

        public void Dispose()
        {
            _countdownTimer.Stop();
        }
    }
}