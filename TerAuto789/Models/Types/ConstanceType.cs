using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAuto789.Models.Types
{
    internal class ConstanceType : Type
    {
        public int Value { get; }
        public ConstanceType(string index, int num, int value) : base(Type.Types.Constance, index, num)
        {
            Value = value;
        }

        public override string ToString()
        {
            return base.ToString() + $"\tNum - {Num}";
        }
    }
}
