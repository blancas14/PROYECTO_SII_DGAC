using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class ContainsAttribute : ValidationAttribute
    {
        private readonly IEnumerable<string> _strValues;

        public ContainsAttribute(string[] values)
        {
            _strValues = values;
        }

        public ContainsAttribute(int[] values)
        {
            _strValues = values.Select(i => i.ToString());
        }

        public override bool IsValid(object value)
        {
            return _strValues.Contains(Convert.ToString(value));
        }
    }
}
