using System;
using MyGameFK.Debug;

namespace MyGameFK.Network
{

    public class MyTcpBuffer
    {
        /// <summary>
        /// 实际数据量
        /// </summary>
        public int Count => _count;
        
        /// <summary>
        /// 环形缓冲区容量
        /// </summary>
        public int Capacity => _capacity;

        public MyTcpBuffer(int capacity)
        {
            _head = _tail = 0;
            _capacity = capacity;
            _buffer = new byte[capacity];
        }

        public void Write(byte[] buffer, int offset, int count)
        {
            // 先把尾的位置置零
            _tempBuffer ??= new byte[_capacity];
            if (_tail < _head)
            {
                Buffer.BlockCopy(_buffer, _tail, _tempBuffer, 0, _count);
                Buffer.BlockCopy(_tempBuffer, 0, _buffer, 0, _count);
            }
            else
            {
                var len1 = _capacity - _tail;
                var len2 = _count - len1;
                Buffer.BlockCopy(_buffer, _tail, _tempBuffer, 0, len1);
                Buffer.BlockCopy(_buffer, 0, _tempBuffer, len1, len2);
                Buffer.BlockCopy(_tempBuffer, 0, _buffer, 0, _count);
            }

            _tail = 0;
            _head = _count;
            
            var newHead = _head + count;
            if (newHead > _capacity)
            {
                // 需要扩容
                _tempBuffer = new byte[newHead];
                Buffer.BlockCopy(_buffer, 0, _tempBuffer, 0, _count);
                Buffer.BlockCopy(buffer, offset, _tempBuffer, _count, count);
                Buffer.BlockCopy(_tempBuffer, 0, _buffer, 0, newHead);
            }
            else
            {
                Buffer.BlockCopy(buffer, offset, _buffer, _head, count);
            }

            _head = newHead;
        }

        public bool Peek(byte[] buffer, int offset, int count)
        {
            if (offset + count > buffer.Length)
            {
                Log.Error($"传入缓存区长度不够，请检查！args buffer Len = {buffer.Length}, offset = {offset}, count = {count}, tail = {_tail}, head = {_head}");
                return false;
            }

            var newTail = _tail + count;
            if (newTail <= _capacity)
            {
                if (newTail > _head) return false;

                if (newTail <= _head)
                {
                    Buffer.BlockCopy(_buffer, _tail, buffer, offset, count);
                    return true;
                }
            }

            if (newTail > _capacity)
            {
                newTail %= _capacity;
                if (newTail > _head) return false;

                if (newTail <= _head)
                {
                    var len1 = _capacity - _tail;
                    var len2 = _count - len1;
                    Buffer.BlockCopy(_buffer, _tail, buffer, offset, len1);
                    Buffer.BlockCopy(_buffer, 0, buffer, offset + len1, len2);
                    return true;
                }
            }
            
            return false;
        }
        

        public bool TryRead(byte[] buffer, int count)
        {
            if (_count == 0) return false;
            if (_tail >= _head) return false;

            var newTail = _tail + count;
            if (newTail > _capacity)
            {
                if (newTail > _head)
                {
                    Log.Warning("读取的数量大于已有数量，无法读取！");
                    return false;
                }
            }

            if (newTail > _capacity)
            {
                // 拷贝尾部到数组结尾点位置
                var tempLen = _capacity - _tail;
                byte[] tempBuffer = new byte[tempLen];
                Buffer.BlockCopy(_buffer, _tail, tempBuffer, 0, tempLen);
                // 将这一部分拷贝到buffer中
                Buffer.BlockCopy(tempBuffer, 0, buffer, 0, tempLen);
                
                // 将数组结尾位置到参数长度位置拷贝出来
                Buffer.BlockCopy(_buffer, 0, buffer, tempLen, count - tempLen);
            }
            else
            {
                Buffer.BlockCopy(_buffer, _tail, buffer, 0, count);
            }
            
            // 重新设置尾部位置
            _tail = newTail % _capacity;
            return true;
        }
        

        private int _head; // 写入位置
        private int _tail; // 读取位置
        private int _count; // 实际数据量
        private int _capacity;
        private byte[] _buffer;
        private byte[] _tempBuffer;
    }
}