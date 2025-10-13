using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyGameFK.Res;
using MyGameFK.Scene;
using MyUtility.Event;
using MyUtility.Extension;
using UnityEngine;

namespace MyGameFK.Audio
{
    public class AudioManager : BaseModule, IAudioManager
    {
        public AudioManager(IResManager resManager, IEventManager  eventManager)
        {
            _resManager = resManager;
            _eventManager = eventManager;
            Kernel.IndexValue += 1;
            Priority = Kernel.IndexValue;
        }
        
        #region module

        public override async UniTask OnCreate()
        {
            await UniTask.Yield();
            if (!CheckDependence<ResManager>()) return;
            if (!CheckDependence<EventManager>()) return;

            OnActive();
        }

        public override void OnUpdate()
        {
        }

        public override void OnEditorGUI()
        {
        }

        public override void OnExit()
        {
            OnDispose();
        }
        #endregion
        
        /// <summary>
        /// 当前场景名
        /// </summary>
        public string CurSceneName => _curSceneName;

        /// <summary>
        /// 设置BGM的音量
        /// </summary>
        /// <param name="volume"> 音量（0f~1f） </param>
        public void SetAudioBgmVolume(float volume)
        {
            _bgmSource.volume = volume;
        }

        /// <summary>
        /// 设置特效音量
        /// </summary>
        /// <param name="volume"> 音量（0f~1f） </param>
        public void SetEffectVolume(float volume)
        {
            _eftSource.volume = volume;
        }
        
        /// <summary>
        /// 播放音效
        /// </summary>
        /// <param name="eftName"></param>
        public void PlayEffect(string eftName)
        {
            var clip = GetAudioClip(eftName);
            
            if (clip == null)
            {
                Log.Error($"未取到 Name = {eftName} 的音效！");
                return;
            }
            
            _eftSource.clip = clip;
            _eftSource.PlayOneShot(clip);
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        /// <param name="bgmName"></param>
        public void PlayBgm(string bgmName)
        {
            var clip = GetAudioClip(bgmName);
            if (clip == null)
            {
                Log.Error($"未取到 Name = {bgmName} 的背景音乐！");
                return;
            }

            if (_bgmSource.clip != null)
            {
                _bgmSource.Stop();
            }

            _bgmSource.clip = clip;
            _bgmSource.Play();
        }

        /// <summary>
        /// 暂停背景音乐播放
        /// </summary>
        /// <param name="name"></param>
        public void StopBgm()
        {
            _bgmSource.Stop();
        }
        
        
        protected void OnActive()
        {
            CreateAudioRoot();
            _curSceneAllClip = new Dictionary<string, AudioClip>();
            _eventManager.AddEvent(SceneEvent.LoadScene, OnLoadSceneMsg);
            _eventManager.AddEvent(SceneEvent.ExitScene, OnExitSceneMsg);
        }

        protected void OnDispose()
        {
            _eventManager.RemoveEvent(SceneEvent.LoadScene, OnLoadSceneMsg);
            _eventManager.RemoveEvent(SceneEvent.ExitScene, OnExitSceneMsg);
        }

        /// <summary>
        /// 记录新场景
        /// </summary>
        /// <param name="msg"></param>
        private void OnLoadSceneMsg(IEventMessage msg)
        {
            var sceneMsg = msg as SceneEventMsg;
            if(sceneMsg == null) return;

            if (sceneMsg.Scene != null)
            {
                _curSceneName = sceneMsg.Scene.SceneName;
            }
        }
        
        /// <summary>
        /// 清理当前场景的音频数据
        /// </summary>
        /// <param name="msg"></param>
        private void OnExitSceneMsg(IEventMessage msg)
        {
            var sceneMsg = msg as SceneEventMsg;
            if(sceneMsg == null) return;
            
            // TODO: 检测当前场景是否是离开的场景

            ClearAllClip();
        }

        /// <summary>
        /// 清理当前场景所有的音频
        /// </summary>
        private void ClearAllClip()
        {
            _curSceneAllClip.Clear();
        }

        private void CreateAudioRoot()
        {
            if (_root == null)
            {
                _root = GameObject_Extension.FindOrCreateGobj("AudioRoot", GameCenter.FKRoot);
                _bgmRoot = GameObject_Extension.FindOrCreateGobj("BgmAudioSource", _root);
                _eftRoot = GameObject_Extension.FindOrCreateGobj("EffectAudioSource", _root);

                _bgmSource = _bgmRoot.AddComponent<AudioSource>();
                _eftSource = _eftRoot.AddComponent<AudioSource>();
            }
        }
        
        private AudioClip GetAudioClip(string name)
        {
            AudioClip clip = null;
            if (_curSceneAllClip.TryGetValue(name, out clip))
            {
                return clip;
            }

            clip = _resManager.LoadAsset<AudioClip>($"Audios_{name}");
            if (clip != null)
            {
                _curSceneAllClip.TryAdd(name, clip);
            }

            return clip;
        }

        private GameObject _root;
        private GameObject _bgmRoot;
        private GameObject _eftRoot;
        
        /// <summary>
        /// 当前场景名
        /// </summary>
        private string _curSceneName;
        /// <summary>
        /// 背景音乐的AudioSource
        /// </summary>
        /// <returns></returns>
        private AudioSource _bgmSource;
        /// <summary>
        /// 音效的AudioSource
        /// </summary>
        private AudioSource _eftSource;
        /// <summary>
        /// 当前场景中所有的音频
        /// </summary>
        private Dictionary<string, AudioClip> _curSceneAllClip;


        private IResManager _resManager;
        private IEventManager _eventManager;
    }
}