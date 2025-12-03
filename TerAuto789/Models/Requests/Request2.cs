// Request2.cs
using TerAuto789.Models.Types;

namespace TerAuto789.Models.Requests
{
    internal class Request2 : Request
    {
        public bool IsRunning { get; private set; } = true;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);
            if (pos >= terminal.Length)
            {
                IsRunning = false;
                return;
            }

            char ch = terminal[pos];

            // 1. Открывающая скобка — вложенное выражение
            if (ch == '(')
            {
                LexemDataBase.Instance.addType(new OperatorType("(", 1));
                var req2 = new Request2();
                req2.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            // 2. Идентификатор
            if (Utils.isOnlyLatin(ch))
            {
                var req7 = new Request7(ch.ToString());
                req7.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            // 3. Римская цифра
            if (Utils.isRomeDigit(ch.ToString()))
            {
                var req25 = new Request2_5("");
                req25.Work(terminal, pos);
                IsRunning = false;
                return;
            }


            if (ch == ';')
            {
                throw new Exception("Unexpected ';' at start of expression");
            }
            // 4. Точка с запятой — конец выражения
            //if (ch == ';')
            //{
            //    LexemDataBase.Instance.addType(new OperatorType(";", 1)); // ДОБАВИЛИ!
            //    var end = new EndRequest();
            //    end.Work(terminal, pos + 1);
            //    IsRunning = false;
            //    return;
            //}

            throw new Exception($"Expected identifier, '(', Roman numeral or ';', got '{ch}'");
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}