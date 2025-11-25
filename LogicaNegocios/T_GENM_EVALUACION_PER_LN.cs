using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_EVALUACION_PER_LN
    {
        public Dictionary<string, object> prd_insert_evaluacion_pesonal(T_GENM_EVALUACION_PER o_Evaluacion, XElement xEleContenido)
        {
            return new T_GENM_EVALUACION_PER_DA().prd_insert_evaluacion_pesonal(o_Evaluacion, xEleContenido);
        }
        public T_GENM_EVALUACION_PER prd_get_datos_personal(T_GENM_EVALUACION_PER o_Datos)
        {
            return new T_GENM_EVALUACION_PER_DA().prd_get_datos_personal(o_Datos);
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_trabajador(string Id_Dependencia)
        {
            return new T_GENM_EVALUACION_PER_DA().prd_get_trabajador(Id_Dependencia);
        }
    }
}
