using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Helpers
{
    public class RequiredListAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IList<string> list)
            {
                // Limpiamos la lista eliminando elementos que están vacíos o solo con espacios
                list = list.Where(item => !string.IsNullOrWhiteSpace(item)).ToList();

                // Verificamos si queda algún elemento en la lista
                if (list.Count > 0)
                {
                    return ValidationResult.Success;
                }
            }

            // Retornamos el mensaje de error si la lista está vacía o contiene solo elementos vacíos
            return new ValidationResult(ErrorMessage ?? "El campo es obligatorio y debe contener al menos un valor válido.");
        }
    }
}
