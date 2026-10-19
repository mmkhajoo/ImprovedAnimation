using System;
using Data;
using UnityEngine;

namespace Dev.AnimationSystem.Models
{
    [Serializable]
    public class TransitionableAnimationClipData : AnimationClipData
    {
        public AnimationTransitionsDictionary animationTransitionsDictionary;
    }

    [Serializable]
    public class AnimationTransitionsDictionary : UnitySerializedDictionary<AnimationClip, AnimationTransitionData> {}
}