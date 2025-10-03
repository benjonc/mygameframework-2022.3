using System;
using MyUtility;
using UnityEngine;

namespace Module
{
    public abstract class ModuleBase<T> where T : class , IDisposable
    {
        public static T Ins => _ins;
        
        public bool IsUpdate
        {
            get => _isUpdate;
            set
            {
                if(_isUpdate == value) return;
                
                if (!_isUpdate)
                {
                    if (value)
                    {
                        MonoHelper.Ins.AddUpdate(MonoUpdateType.UPDATE, OnUpdate);
                    }
                }
                else
                {
                    if (!value)
                    {
                        MonoHelper.Ins.RemoveUpdate(MonoUpdateType.UPDATE, OnUpdate);
                    }
                }
                _isUpdate = value;
            }
        }
        
        public static T CreateInstance()
        {
            if (_ins != null) return _ins;
            
            _ins = Activator.CreateInstance<T>();
            var mIns = _ins as ModuleBase<T>; 
            mIns?.OnInit();
            if (mIns != null) mIns.IsUpdate = true;


            return _ins;
        }
        
        public abstract void Dispose();
        protected abstract void OnInit();
        protected abstract void OnUpdate();


        private static T _ins;
        
        private bool _isUpdate;
    }
}