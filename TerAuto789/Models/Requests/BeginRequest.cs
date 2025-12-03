// BeginRequest.cs
using TerAuto789.Models.Requests;

namespace TerAuto789.Models.Requests
{
    internal class BeginRequest : Request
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

            if (!Utils.isLatin(terminal[pos]))
                throw new Exception($"Expected identifier, got '{terminal[pos]}'");

            string prop = terminal[pos].ToString();
            var req1 = new Request1(prop);
            req1.Work(terminal, pos + 1);
            IsRunning = false;
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}