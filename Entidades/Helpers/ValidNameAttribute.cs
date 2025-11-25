using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class ValidNameAttribute : ValidationAttribute
    {
        private const string NamePattern = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑäëïöüÄËÏÖÜ'´` ]+$";
        
        public override bool IsValid(object value)
        {
            string stringValue = Convert.ToString(value);

            if(String.IsNullOrEmpty(stringValue))
            {
                return true;
            }

            return Regex.IsMatch(stringValue, NamePattern);
        }
    }
}
