using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAuto789.Models
{
    public class Type
    {
        public enum Types
        {
            None, Property, Constance, Operator
        }   

        public Types type { get; private set; } = Types.None;
        public string Index { get; private set; }
        public int Num { get; set; }

        public Type(Types type, string index, int num)
        {
            this.type = type;
            Index = index;
            Num = num;
        }

        public override string ToString()
        {

            return $"type - {type} index - {Index}";
        }
    }
}
