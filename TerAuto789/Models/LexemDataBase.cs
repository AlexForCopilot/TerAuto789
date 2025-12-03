using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAuto789.Models
{
    internal class LexemDataBase
    {
        public static LexemDataBase Instance { get; set; } = new LexemDataBase();

        private static int id = 0;
        public Dictionary<int, Type> Lexems { get; } = new Dictionary<int, Type>();
        public void addType(Type type) { Lexems.Add(id++, type); }
    }
}