using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace UtilFactoria
{
    public static class ValidacionFile
    {
        public static string ValidarArchivo(List<HttpPostedFileBase> archivos, string[] extensionesPermitidas, long tamanoMaximo)
        {
            foreach (var archivo in archivos)
            {
                if (archivo == null || archivo.ContentLength == 0)
                {
                    return "Por favor, selecciona un archivo.";
                }

                string fileExtension = Path.GetExtension(archivo.FileName)?.ToLower();
                if (!extensionesPermitidas.Contains(fileExtension))
                {
                    return "Tipo de archivo no permitido. Por favor, selecciona archivos con extensiones permitidas.";
                }

                if (archivo.ContentLength > tamanoMaximo)
                {
                    return "El tamaño de uno o más archivos supera el límite permitido.";
                }
            }

            return string.Empty;
        }
    }
}
