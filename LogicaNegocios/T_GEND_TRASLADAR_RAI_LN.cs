using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TRASLADAR_RAI_LN
    {
        public Dictionary<string, object> prd_save_enviar_rai(T_GEND_TRASLADAR_RAI o_Rai)
        {
            return new T_GEND_TRASLADAR_RAI_DA().prd_save_enviar_rai(o_Rai);
        }
        public List<T_GEND_TRASLADAR_RAI> prd_get_pasos_rai(int Id_Reporte_Rai)
        {
            return new T_GEND_TRASLADAR_RAI_DA().prd_get_pasos_rai(Id_Reporte_Rai);
        }
    }
}
