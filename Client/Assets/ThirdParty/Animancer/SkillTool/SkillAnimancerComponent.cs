using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Animancer
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
    public class SkillAnimancerComponent : AnimancerComponent
    {
        public async UniTask PlayAll()
        {
            foreach (var skillClip in _skillClips)
            {
                await skillClip.Play();
            }
        }
        
        public void PlayAll(Action doneCallback)
        {
            UniTask.Void(async () =>
            {
                foreach (var skillClip in _skillClips)
                {
                    await skillClip.Play();
                }
                
                doneCallback?.Invoke();
            });
        }

        public void StopAll()
        {
            foreach (var skillClip in _skillClips)
            {
                skillClip.Stop();
            }
        }

        private void Awake()
        {
            _skillClips = transform.GetComponentsInChildren<SkillAnimationClip>();
        }


        [SerializeField, Tooltip("是否立即播放")]
        private bool _isEnablePlay;
        
        private SkillAnimationClip[] _skillClips;
    }
}