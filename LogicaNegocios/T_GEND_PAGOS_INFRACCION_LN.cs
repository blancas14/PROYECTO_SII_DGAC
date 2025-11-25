using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PAGOS_INFRACCION_LN
    {
        public List<T_GEND_PAGOS_INFRACCION> prd_sel_pag_pagos_coactivo(string xid_detalle_infrac, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_PAGOS_INFRACCION_DA().prd_sel_pag_pagos_coactivo(xid_detalle_infrac, NumPag, CantRegxPag);
        }
        public T_GEND_PAGOS_INFRACCION prd_det_pagos_coactivo(T_GEND_PAGOS_INFRACCION o_TGEND_PAGOS_INFRACCION)
        {
            return new T_GEND_PAGOS_INFRACCION_DA().prd_det_pagos_coactivo(o_TGEND_PAGOS_INFRACCION);
        }
        public Dictionary<string, object> prd_elimina_pago(T_GEND_PAGOS_INFRACCION objDetalePago)
        {
            return new T_GEND_PAGOS_INFRACCION_DA().prd_elimina_pago(objDetalePago);
        }
    }
}
