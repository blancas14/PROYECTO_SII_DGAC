using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PAGO_LN
    {
        public List<T_MAE_TIPO_PAGO> prd_sel_pag_tipo_pago(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_PAGO_DA().prd_sel_pag_tipo_pago(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_PAGO prd_det_tipo_pago(string xid_tipo_pago)
        {
            return new T_MAE_TIPO_PAGO_DA().prd_det_tipo_pago(xid_tipo_pago);
        }
    }
}
