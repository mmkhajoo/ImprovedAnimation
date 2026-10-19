using System;
using UnityEngine;

namespace Dev.AnimationSystem.Models
{
    [Serializable]
    public class AnimationClipData
    {
        public AnimationClip clip;
        
        public float speed =1f;
        
        public Action OnEnd;
    }
}