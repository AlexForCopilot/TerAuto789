using TerAuto789.Models.Types;

namespace TerAuto789.Models.Requests
{
    internal class RequestAfterFactor : Request
    {
        public bool IsRunning { get; set; } = true;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);
            if (pos >= terminal.Length) return;

            char ch = terminal[pos];

            if (ch == '+' || ch == '-' || ch == '*' || ch == '/')
            {
                LexemDataBase.Instance.addType(new OperatorType(ch.ToString(), 1));
                new Request2().Work(terminal, pos + 1);
                return;
            }

            if (ch == ')')
            {
                LexemDataBase.Instance.addType(new OperatorType(")", 1));
                new RequestAfterFactor().Work(terminal, pos + 1);
                return;
            }

            if (ch == ';')
            {
                LexemDataBase.Instance.addType(new OperatorType(";", 1));
                new EndRequest().Work(terminal, pos + 1);
                return;
            }

            // Если ничего из выше — значит, это новый фактор (идентификатор или число)
            // Передаём управление в Request2
            new Request2().Work(terminal, pos);
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}