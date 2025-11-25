using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_GEND_ACCION_CONTROL_DGAC_LN
    {
        public List<T_GEND_ACCION_CONTROL_DGAC> prd_sel_pag_DetAccionControl(string xid_accion_control, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_ACCION_CONTROL_DGAC_DA().prd_sel_pag_DetAccionControl(xid_accion_control, NumPag, CantRegxPag);
        }
    }
}
