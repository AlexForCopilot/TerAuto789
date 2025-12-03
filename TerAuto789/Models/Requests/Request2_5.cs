// Request2_5.cs
namespace TerAuto789.Models.Requests
{
    internal class Request2_5 : Request
    {
        public bool IsRunning { get; private set; } = true;
        private readonly string prop;

        public Request2_5(string prop) => this.prop = prop;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);
            if (pos >= terminal.Length)
            {
                IsRunning = false;
                return;
            }

            string temp = prop;

            // Сначала собираем римскую цифру
            while (pos < terminal.Length && Utils.isRomeDigit(terminal.Substring(pos, 1)))
            {
                temp += terminal[pos];
                pos++;
            }

            if (string.IsNullOrEmpty(temp))
                throw new Exception("Empty Roman numeral");

            if (!Utils.isRomeDigit(temp))
                throw new Exception($"Invalid Roman numeral: {temp}");

            // Передаём собранную цифру и текущую позицию
            var req3456 = new Request3456(temp);
            req3456.Work(terminal, pos);
            IsRunning = false;
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}