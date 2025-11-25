using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_UNIDAD_ACCION_LN
    {
        public List<T_MAE_UNIDAD_ACCION> prd_sel_pag_Acciones(string xid_unidad, string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_UNIDAD_ACCION_DA().prd_sel_pag_Acciones(xid_unidad,descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_UNIDAD_ACCION prd_det_unidad_accion(T_MAE_UNIDAD_ACCION o_MAE_UNIDAD_ACCION)
        {
            return new T_MAE_UNIDAD_ACCION_DA().prd_det_unidad_accion(o_MAE_UNIDAD_ACCION);
        }
    }
}
