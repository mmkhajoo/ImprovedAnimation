using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Dev.AnimationSystem
{
    [RequireComponent(typeof(Animator))]
    public class ImprovedAnimation : MonoBehaviour
    {
        public AnimationClipState CurrentState => _currentAnimationClipState;

        private Animator _animator;

        private PlayableGraph _playableGraph;
        private AnimationPlayableOutput _playableOutput;

        private AnimationClipState _currentAnimationClipState;

        private bool _initialized;

        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            _playableGraph.Play();
        }


        public AnimationClipState Play(AnimationClip clip)
        {
            if (!_initialized)
                Initialize();
            
            ProcessPreviousAnimationClipState();
            
            AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(_playableGraph, clip);

            ProcessAnimationClip(animationClipPlayable, clip);

            _playableOutput.SetSourcePlayable(animationClipPlayable);

            AnimationClipState animationClipState = new AnimationClipState(animationClipPlayable);
            _currentAnimationClipState = animationClipState;

            return animationClipState;
        }

        public AnimationClipState Play(AnimationClipData animationClipData , bool startFromNormalizedTime = false)
        {
            if (!_initialized)
                Initialize();

            double normalizedStartTime = 0;

            //TODO : Make Better Properties Setup for Playable Animation;
            if (_currentAnimationClipState != null && startFromNormalizedTime)
            {
                if (_currentAnimationClipState.NormalizedTime < 1f)
                {
                    normalizedStartTime = 1 - _currentAnimationClipState.NormalizedTime;
                    Debug.Log($"Clip Name : {_currentAnimationClipState.Clip.name} \n Previous Animation Normalized Time : {_currentAnimationClipState.NormalizedTime} \n Total Duration : {_currentAnimationClipState.Length}");
                }
            }
            
            ProcessPreviousAnimationClipState();

            AnimationClipPlayable animationClipPlayable =
                AnimationClipPlayable.Create(_playableGraph, animationClipData.clip);

            ProcessAnimationClip(animationClipPlayable, animationClipData.clip);

            ProcessAnimationClipData(animationClipPlayable, animationClipData);
            
            _playableOutput.SetSourcePlayable(animationClipPlayable);

            AnimationClipState animationClipState = new AnimationClipState(animationClipPlayable);
            animationClipState.OnEnd += animationClipData.OnEnd;
            _currentAnimationClipState = animationClipState;
            
            //TODO : Make Better Properties Setup for Playable Animation;

            animationClipState.SetTime(normalizedStartTime);

            return animationClipState;
        }

        private void Initialize()
        {
            TryGetComponent<Animator>(out _animator);

            _playableGraph = PlayableGraph.Create($"{gameObject.name} - Graph");
            _playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            _playableOutput = AnimationPlayableOutput.Create(_playableGraph, "Animation Output", _animator);

            _initialized = true;
        }

        private void ProcessAnimationClip(AnimationClipPlayable animationClipPlayable, AnimationClip clip)
        {
            if (clip.isLooping)
                animationClipPlayable.SetDuration(Double.MaxValue);
        }

        private void ProcessAnimationClipData(AnimationClipPlayable animationClipPlayable,
            AnimationClipData animationClipData)
        {
            animationClipPlayable.SetSpeed(animationClipData.speed);
        }

        private void ProcessPreviousAnimationClipState()
        {
            if(_currentAnimationClipState == null)
                return;
            
            _currentAnimationClipState.Dispose();
        }

        private void OnDestroy()
        {
           if(_playableGraph.IsValid())
               _playableGraph.Destroy();
        }
    }
}