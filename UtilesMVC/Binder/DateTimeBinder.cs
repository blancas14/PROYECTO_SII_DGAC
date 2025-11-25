using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace UtilesMVC
{
    public class DateTimeBinder : DefaultModelBinder
    {
        private string _customFormat;

        public DateTimeBinder(string customFormat)
        {
            _customFormat = customFormat;
        }

        public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (value.AttemptedValue == "")
            {
                return string.Empty;
            }
            else if (value.AttemptedValue.Substring(0, 1) == "/")
            {
                return new DateTime(1970, 1, 1).AddTicks(long.Parse(value.AttemptedValue.Substring(6, value.AttemptedValue.Length - 8)) * 10000);
            }
            else
            {
                return DateTime.ParseExact(Convert.ToDateTime(value.AttemptedValue).ToString(), _customFormat, System.Threading.Thread.CurrentThread.CurrentCulture);
                //return DateTime.ParseExact(value.AttemptedValue, _customFormat, System.Threading.Thread.CurrentThread.CurrentCulture);
            }

            //if (value.AttemptedValue == "") return string.Empty; else return DateTime.ParseExact(value.AttemptedValue, _customFormat, CultureInfo.InvariantCulture);
            //try
            //{
            //    if (value.AttemptedValue == "") return string.Empty; else return DateTime.ParseExact(value.AttemptedValue, _customFormat, CultureInfo.InvariantCulture);
            //}
            //catch (Exception)
            //{
            //    return string.Empty;
            //}
        }

    }
}
