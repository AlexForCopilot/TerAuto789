// Request7.cs
using TerAuto789.Models.Types;

namespace TerAuto789.Models.Requests
{
    internal class Request7 : Request
    {
        public bool IsRunning { get; private set; } = true;
        private readonly string prop;

        public Request7(string prop) => this.prop = prop;

        public void Work(string terminal, int startPos)
        {
            int pos = SkipWhitespace(terminal, startPos);

            // Сбор идентификатора
            string temp = prop;
            while (pos < terminal.Length && Utils.isOnlyLatin(terminal[pos]))
            {
                temp += terminal[pos];
                pos++;
            }

            if (string.IsNullOrEmpty(temp))
                throw new Exception("Empty identifier");

            // После добавления PropertyType
            LexemDataBase.Instance.addType(new PropertyType(temp, temp.Length));

            if (pos >= terminal.Length)
            {
                IsRunning = false;
                return;
            }

            char ch = terminal[pos];

            // 1. Закрывающая скобка
            if (ch == ')')
            {
                LexemDataBase.Instance.addType(new OperatorType(")", 1));
                var after = new RequestAfterFactor();  // ← НОВОЕ СОСТОЯНИЕ
                after.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            // 2. Оператор
            if (Utils.isOperator(ch) && ch != '(' && ch != ')')
            {
                LexemDataBase.Instance.addType(new OperatorType(ch.ToString(), 1));
                var after = new RequestAfterFactor();  // ← НОВОЕ СОСТОЯНИЕ
                after.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            // 3. Точка с запятой
            if (ch == ';')
            {
                LexemDataBase.Instance.addType(new OperatorType(";", 1));
                var end = new EndRequest();
                end.Work(terminal, pos + 1);
                IsRunning = false;
                return;
            }

            throw new Exception($"Expected operator, ')' or ';' after '{temp}', got '{ch}'");
        }

        private int SkipWhitespace(string s, int pos)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            return pos;
        }
    }
}