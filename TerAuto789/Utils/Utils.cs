using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TerAuto789
{
    public static class Utils
    {
        private static readonly Dictionary<char, int> RomanMap = new Dictionary<char, int>
        {
            {'I', 1}, {'V', 5}, {'X', 10}, {'L', 50}, {'C', 100}, {'D', 500}, {'M', 1000}
        };
        static List<char> operators = new List<char> { '*', '/', '+', '-' , '(', ')' };
        public static bool isLatin(char ch) { return ch >= 'A' && ch <= 'z'; }
        public static bool isOnlyLatin(char ch) { return isLatin(ch) && !isRomeDigit(ch.ToString()); }
        public static bool isRomeDigit(string term)
        {
            if (string.IsNullOrEmpty(term)) return false;
            term = term.ToUpper();

            
            for (int i = 0; i < term.Length - 3; i++)
            {
                if (term[i] == term[i + 1] && term[i] == term[i + 2] && term[i] == term[i + 3])
                    return false;
            }

           
            string invalidPatterns = "IL|IC|ID|IM|VX|XD|XM|LC|LD|LM|DM";
            if (Regex.IsMatch(term, invalidPatterns))
                return false;

            return term.All(c => RomanMap.ContainsKey(c));
        }
        public static int romeDigitToInt(string term)
        {
            if (string.IsNullOrEmpty(term)) throw new ArgumentException("Empty term");
            term = term.ToUpper();
            if (!isRomeDigit(term)) throw new ArgumentException("Not a valid Roman numeral");

            int total = 0;
            int prevValue = 0;

            for (int i = term.Length - 1; i >= 0; i--)
            {
                char c = term[i];
                int currentValue = RomanMap[c];

                // Правило: если текущая цифра меньше предыдущей — вычитаем
                if (currentValue < prevValue)
                {
                    total -= currentValue;
                }
                else
                {
                    total += currentValue;
                }

                prevValue = currentValue;
            }

            return total;
        }
        public static bool isOperator(char ch)
        {
            return operators.Contains(ch);
        }
        public static bool SkipWhiteSpaceAndCheck(string s, ref int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos]))
                pos++;
            return pos < s.Length;
        }
    }
}
