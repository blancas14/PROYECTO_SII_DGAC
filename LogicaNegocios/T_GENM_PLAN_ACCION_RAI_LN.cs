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
    public class T_GENM_PLAN_ACCION_RAI_LN
    {
        public Dictionary<string, object> prd_insertar_plan_accion_rai(T_GENM_PLAN_ACCION_RAI cabecera, XElement xEleDetalle, XElement xEleArchivo)
        {
            return new T_GENM_PLAN_ACCION_RAI_DA().prd_insertar_plan_accion_rai(cabecera, xEleDetalle, xEleArchivo);
        }
        public List<T_GENM_PLAN_ACCION_RAI> prd_pag_plan_accion_rai(string Index, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_ACCION_RAI_DA().prd_pag_plan_accion_rai(Index, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_generar_plan_accion_rai(T_GEND_ENVIOS_RAI o_Plan_Accion)
        {
            return new T_GENM_PLAN_ACCION_RAI_DA().prd_generar_plan_accion_rai(o_Plan_Accion);
        }
        public T_GENM_PLAN_ACCION_RAI prd_get_plan_accion_rai(string In_Id_Notificacion)
        {
            return new T_GENM_PLAN_ACCION_RAI_DA().prd_get_plan_accion_rai(In_Id_Notificacion);
        }
    }
}
