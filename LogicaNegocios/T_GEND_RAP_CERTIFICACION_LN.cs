using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_RAP_CERTIFICACION_LN
    {
        public Dictionary<string, object> prd_inserta_gend_rap_certificacion(T_GEND_RAP_CERTIFICACION o_TGEND_RAP_CERTIFICACION)
        {
            return new T_GEND_RAP_CERTIFICACION_DA().prd_inserta_gend_rap_certificacion(o_TGEND_RAP_CERTIFICACION);
        }
        //public string prd_select_gend_datos_util(T_GEND_DATOS_UTIL_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        //{
        //    return new T_GEND_DATOS_UTIL_AERONAVE_PA_DA().prd_select_gend_datos_util(o_TGEND_AERONAVEPABANDEJA);
        //}
    }
}