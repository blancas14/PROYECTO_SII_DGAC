using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace UtilesMVC.Componentes
{
    /// <summary>
    /// Clase que permite validar los modelos de MVC
    /// </summary>
    public static class ValidacionHelper
    {
        /// <summary>
        /// Metodo que devuelve un diccionario de datos con los resultados
        /// de la validacion de una entidad
        /// </summary>
        /// <param name="modelStateDictionary">Modelo a Validar</param>
        /// <returns></returns>

        public static Dictionary<string, object> GetErrorsFromModelState(ModelStateDictionary modelStateDictionary)
        {
            var errors = new Dictionary<string, object>();
            foreach (var key in modelStateDictionary.Keys)
            {
                // Only send the errors to the client.
                if (modelStateDictionary[key].Errors.Count > 0)
                {
                    errors[key] = modelStateDictionary[key].Errors;
                }
            }

            return errors;
        }

    }
}
