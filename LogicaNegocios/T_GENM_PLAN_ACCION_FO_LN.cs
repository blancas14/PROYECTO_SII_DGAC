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
    public class T_GENM_PLAN_ACCION_FO_LN
    {
        public Dictionary<string, object> prd_insertar_plan_accion_ibis(T_GENM_PLAN_ACCION_FO cabecera, XElement xEleDetalle, XElement xEleArchivo)
        {
            return new T_GENM_PLAN_ACCION_FO_DA().prd_insertar_plan_accion_ibis(cabecera, xEleDetalle, xEleArchivo);
        }
        public List<T_GENM_PLAN_ACCION_FO> prd_pag_plan_accion_fo(string Index, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_ACCION_FO_DA().prd_pag_plan_accion_fo(Index, NumPag, CantRegxPag);
        }
    }
}
