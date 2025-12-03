// Request1.cs
using TerAuto789.Models.Types;

namespace TerAuto789.Models.Requests
{
    internal class Request1 : Request
    {
        public bool IsRunning { get; private set; } = true;
        private readonly string prop;

        public Request1(string prop) => this.prop = prop;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);
            if (pos >= terminal.Length)
            {
                IsRunning = false;
                return;
            }

            char ch = terminal[pos];

            if (Utils.isOnlyLatin(ch))
            {
                var next = new Request1(prop + ch);
                next.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            
            if (pos + 1 < terminal.Length && ch == ':' && terminal[pos + 1] == '=')
            {
                LexemDataBase.Instance.addType(new PropertyType(prop, prop.Length));
                LexemDataBase.Instance.addType(new OperatorType(":=", 2)); 
                var req2 = new Request2();
                req2.Work(terminal, pos + 2);
                IsRunning = false;
                return;
            }

            throw new Exception($"Expected ':=' after '{prop}', got '{ch}'");
        }
        
        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}