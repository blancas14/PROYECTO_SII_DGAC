using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PDGAC_IntegradoWCF.Utils
{
    public static class ValidatorHelper
    {
        public static List<ValidationResult> Validate(object obj)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(obj, serviceProvider: null, items: null);
            Validator.TryValidateObject(obj, context, results, validateAllProperties: true);
            return results;
        }
    }
}
