using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_INSPECCION_BASE_DETALLE_LN
    {
        public List<T_GEND_INSPECCION_BASE_DETALLE> prd_sel_pag_inspeccion_base(string txtinspeccionBase, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_INSPECCION_BASE_DETALLE_DA().prd_sel_pag_inspeccion_base_detalle(txtinspeccionBase, NumPag, CantRegxPag);
        }
    }
}
