using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ARCHIVO_EVALUACION_AUT_LN
    {
        public Dictionary<string, object> PRD_INSERTA_FILE_COLABORACION(T_GENM_ARCHIVO_EVALUACION_AUT o_GENM_ARCHIVO_EVALUACION_AUT)
        {
            return new T_GENM_ARCHIVO_EVALUACION_AUT_DA().PRD_INSERTA_ARCHIVO_COLABORACION_AUT(o_GENM_ARCHIVO_EVALUACION_AUT);
        }

        public T_GENM_ARCHIVO_EVALUACION_AUT PRD_DETALLE_DOC_EVALUACION(T_GENM_ARCHIVO_EVALUACION_AUT o_Documento)
        {
            return new T_GENM_ARCHIVO_EVALUACION_AUT_DA().PRD_DETALLE_DOC_EVALUACION(o_Documento);
        }
    }
}
