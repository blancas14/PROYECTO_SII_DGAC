using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MENSAJE_ERROR_RAI_LN
    {
        public Dictionary<string, object> prd_inserta_mensaje_error_rai(T_GEND_MENSAJE_ERROR_RAI o_Data)
        {
            return new T_GEND_MENSAJE_ERROR_RAI_DA().prd_inserta_mensaje_error_rai(o_Data);
        }
        public List<T_GEND_MENSAJE_ERROR_RAI> prd_get_mensaje_error_rai(int Id_Reporte_Rai)
        {
            return new T_GEND_MENSAJE_ERROR_RAI_DA().prd_get_mensaje_error_rai(Id_Reporte_Rai);
        }
    }
}
