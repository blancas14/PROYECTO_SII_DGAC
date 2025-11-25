using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class RequiredIfAttribute : RequiredAttribute
    {
        private string PropertyName { get; set; }
        private object DesiredValue { get; set; }

        public RequiredIfAttribute(string propertyName, object desiredvalue)
        {
            PropertyName = propertyName;
            DesiredValue = desiredvalue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            object instance = context.ObjectInstance;
            Type type = instance.GetType();
            object proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);

            if (DesiredValue.GetType().IsArray)
            {
                foreach (var item in (IEnumerable)DesiredValue)
                {
                    if (proprtyvalue.ToString() == item.ToString())
                    {
                        return base.IsValid(value, context);
                    }
                }
            }
            else if (proprtyvalue.ToString() == DesiredValue.ToString())
            {
                return base.IsValid(value, context);
            }

            return ValidationResult.Success;
        }
    }
}
