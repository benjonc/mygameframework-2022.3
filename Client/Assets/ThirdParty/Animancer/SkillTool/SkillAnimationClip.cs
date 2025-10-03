using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Animancer
{
    public class SkillAnimationClip : MonoBehaviour
    {
        public bool IsLoop => _isLoop;
        public float Duration => _durationTime;
        public AnimationClip SkillClip => _skillClip;

        /// <summary>
        /// 播放动画
        /// </summary>
        public async UniTask Play()
        {
            if (_animancer == null) return;
            if (_skillClip == null) return;

            _state = _animancer?.Play(_skillClip);
            if (_state == null) return;
            _state.Weight = 1;
            
            if (_isLoop)
            {
                if (_durationTime <= 0) return;
                
                var time = 0f;
                while (true)
                {
                    time += Time.deltaTime;
                    if (time >= _durationTime) break;
                    await UniTask.Yield();
                }
                Stop();
                return;
            }
            
            var isPlayEnd = false;
            _state.Events.OnEnd = () =>
            {
                isPlayEnd = true;
            };
            
            while (!isPlayEnd)
            {
                await UniTask.Yield();
            }

            Stop();
        }

        public void Stop()
        {
            _state?.Stop();
            _state = null;
        }

        private void Awake()
        {
            var parent = transform.parent;
            if (parent == null) return;

            _animancer = parent.GetComponent<SkillAnimancerComponent>();
        }


        [SerializeField, Tooltip("是否循环")]
        private bool _isLoop;
        [SerializeField, Tooltip("持续时间")]
        private float _durationTime;
        [SerializeField, Tooltip("当前技能播放的动画")]
        private AnimationClip _skillClip;
        
        private SkillAnimancerComponent _animancer;

        private AnimancerState _state;
    }
}