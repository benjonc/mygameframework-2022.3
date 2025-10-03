using System;

namespace MyUtility.Extension
{
    public static class Number_Extension
    {

        public static bool IsEqual(this float value1, float value2)
        {
            var val = Math.Abs(value1 - value2);
            if (val <= float.MinValue) return true;

            return false;
        }
        
    }
}