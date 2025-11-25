using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class RelativeUrlAttribute : ValidationAttribute
    {
        private const string pattern = @"^\/\w+\/\w+(\?[\w-]+=[\w-.]+(&[\w-]+=[\w-.]+)*)?$";

        public override bool IsValid(object value)
        {
            string url = Convert.ToString(value);

            if (String.IsNullOrEmpty(url) || url == "#")
            {
                return true;
            }

            return Regex.IsMatch(url, pattern);
        }
    }
}
