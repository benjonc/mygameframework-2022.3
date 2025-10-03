using System;
using MyGameFK.Core;

namespace MyGameFK.DB
{
    /// <summary>
    /// 基础数据
    /// </summary>
    [Serializable]
    public class BaseDB
    {
        /// <summary>
        /// 获取名字
        /// </summary>
        public string Name
        {
            get { return _name; }
            protected set { _name = value; }
        }

        /// <summary>
        /// 获取版本信息
        /// </summary>
        public int Version
        {
            get { return _version; }
            protected set { _version = value; }
        }

        /// <summary>
        /// 当属性被修改时调用
        /// </summary>
        protected void OnChangeProperty()
        {
            GameCenter.DBMgr.Save(this);
        }


        protected BaseDB()
        {
        }

        protected string _name;
        protected int _version;
    }
}


