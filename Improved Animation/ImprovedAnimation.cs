using System;
using Dev.AnimationSystem.Models;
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
            AnimationClipState animationClipState =
                PrepareAnimationClipState(clip, out AnimationClipPlayable animationClipPlayable);

            animationClipState.Update();
            animationClipState.Start();

            return animationClipState;
        }

        public AnimationClipState Play(AnimationClipData animationClipData)
        {
            AnimationClipState animationClipState =
                PrepareAnimationClipState(animationClipData.clip, out AnimationClipPlayable animationClipPlayable);

            ProcessAnimationClipData(animationClipPlayable, animationClipData);

            animationClipState.OnEnd += animationClipData.OnEnd;

            animationClipState.Update();
            animationClipState.Start();

            return animationClipState;
        }

        public AnimationClipState Play(TransitionableAnimationClipData transitionableAnimationClipData)
        {
            AnimationClipState previousAnimationClipState = null;

            if (_currentAnimationClipState != null)
                previousAnimationClipState = _currentAnimationClipState;


            AnimationClipState animationClipState = PrepareAnimationClipState(transitionableAnimationClipData.clip,
                out AnimationClipPlayable animationClipPlayable);

            ProcessAnimationClipData(animationClipPlayable, transitionableAnimationClipData);
            animationClipState.OnEnd += transitionableAnimationClipData.OnEnd;

            animationClipState.Update();

            //Check Transitions Dictionary if find something Update animation Start time for Next Animation.
            if (previousAnimationClipState != null)
                if (transitionableAnimationClipData.animationTransitionsDictionary.ContainsKey(
                        previousAnimationClipState.Clip))
                {
                    float normalizedTime = previousAnimationClipState.GetNormalizedTime();

                    AnimationTransitionData animationTransitionData =
                        transitionableAnimationClipData.animationTransitionsDictionary[previousAnimationClipState.Clip];

                    foreach (var animationTimeInterval in animationTransitionData.animationTimeIntervals)
                    {
                        if (animationTimeInterval.normalizedStartTime <= normalizedTime &&
                            normalizedTime < animationTimeInterval.normalizedEndTime)
                        {
                            animationClipState.SetTime(animationTimeInterval.clipIntendedTime);
                            break;
                        }
                    }
                }
            
            animationClipState.Start();

            return animationClipState;
        }

        private AnimationClipState PrepareAnimationClipState(AnimationClip clip,
            out AnimationClipPlayable animationClipPlayable)
        {
            if (!_initialized)
                Initialize();

            ProcessPreviousAnimationClipState();

            animationClipPlayable = AnimationClipPlayable.Create(_playableGraph, clip);

            ProcessAnimationClip(animationClipPlayable, clip);

            _playableOutput.SetSourcePlayable(animationClipPlayable);

            AnimationClipState animationClipState = new AnimationClipState(animationClipPlayable);

            _currentAnimationClipState = animationClipState;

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
            if (_currentAnimationClipState == null)
                return;

            _currentAnimationClipState.Dispose();
        }

        private void OnDestroy()
        {
            if (_playableGraph.IsValid())
                _playableGraph.Destroy();
        }
    }
}