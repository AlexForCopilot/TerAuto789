using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerAuto789.Models.Types
{
    internal class PropertyType : Type
    {
        public bool isIdent = false;
        public int value_ = -1;
        public PropertyType(string index, int num) : base( Type.Types.Property, index, num)
        {
        }
    }
}
