using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class DateAttribute : ValidationAttribute
    {
        private readonly string _format;

        public DateAttribute(string format = "")
        {
            _format = format;
        }

        public override bool IsValid(object value)
        {
            var dateString = Convert.ToString(value);

            if (String.IsNullOrEmpty(dateString))
            {
                return true;
            }

            DateTime parsedDate;
            
            if (String.IsNullOrEmpty(_format)) 
            {
                return DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate); 
            }

            return DateTime.TryParseExact(dateString, _format, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);
        }
    }
}
