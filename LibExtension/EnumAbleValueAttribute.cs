using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.LibExtension
{
    public class EnumAbleValueAttribute : Attribute
    {
        private object[] values;
        public EnumAbleValueAttribute(params object[] values)
        {
            this.values = values.Concat(values.Select(v => (object)v.ToString().ToLower().Replace(" ", ""))).ToArray();
        }

        public bool Contains(params object[] values)
        {
            foreach (var value in values)
            {
                if(this.values.Contains(value.ToString().ToLower().Replace(" ", "")))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
