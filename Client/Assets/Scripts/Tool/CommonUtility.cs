namespace Tool
{
    public static class CommonUtility
    {
        public static string NumToSpriteText(int num, int offset = 0)
        {
            string result = "";
            if (num == 0)
            {
                result = $"<sprite=1><sprite=1>";
                return result;
            }
            
            var numStr = num.ToString();
            foreach (var ns in numStr)
            {
                var newVal = int.Parse(ns.ToString());
                newVal += offset;
                result += $"<sprite={newVal}>";
            }
            return result;
        }

        public static int SpriteTextToNum(string spriteText)
        {
            var numStr = "";
            var strList = spriteText.Split("<sprite=");
            foreach (var str in strList)
            {
                if (str.Length < 2) continue;
                var newStr = str.Substring(0, 1);
                numStr += newStr;
            }
            
            return int.Parse(numStr);
        }
    }
}