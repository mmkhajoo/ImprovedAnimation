using System;
using UnityEngine;

namespace Dev.AnimationSystem.Models
{
    [Serializable]
    public class AnimationTimeInterval
    {
#if UNITY_EDITOR
        [Range(0f, 1f)]
#endif
        public float normalizedStartTime;

#if UNITY_EDITOR
        [Range(0f, 1f)]
#endif
        public float normalizedEndTime;

#if UNITY_EDITOR
        [Range(0f, 1f)]
#endif
        public float clipIntendedTime;
    }
}