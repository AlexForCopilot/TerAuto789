// Request3456.cs
using TerAuto789.Models.Types;

namespace TerAuto789.Models.Requests
{
    internal class Request3456 : Request
    {
        public bool IsRunning { get; private set; } = true;
        private readonly string prop;

        public Request3456(string prop) => this.prop = prop;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);

            int value = Utils.romeDigitToInt(prop);
            LexemDataBase.Instance.addType(new ConstanceType(prop, prop.Length, value));

            if (pos >= terminal.Length)
            {
                IsRunning = false;
                return;
            }

            char ch = terminal[pos];

            if (ch == ')')
            {
                LexemDataBase.Instance.addType(new OperatorType(")", 1));
                var after = new RequestAfterFactor();
                after.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            if (Utils.isOperator(ch) && ch != '(' && ch != ')')
            {
                LexemDataBase.Instance.addType(new OperatorType(ch.ToString(), 1));
                var after = new RequestAfterFactor();
                after.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            if (ch == ';')
            {
                LexemDataBase.Instance.addType(new OperatorType(";", 1));
                var end = new EndRequest();
                end.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            throw new Exception($"Expected operator, ')' or ';' after '{prop}', got '{ch}'");
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}