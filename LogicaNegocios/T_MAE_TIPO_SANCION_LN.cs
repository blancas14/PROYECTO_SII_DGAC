using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_SANCION_LN
    {
        public List<T_MAE_TIPO_SANCION> prd_sel_pag_tipo_sancion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_SANCION_DA().prd_sel_pag_tipo_sancion(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_SANCION prd_det_tipo_sancion(T_MAE_TIPO_SANCION o_MAE_TIPO_SANCION)
        {
            return new T_MAE_TIPO_SANCION_DA().prd_det_tipo_sancion(o_MAE_TIPO_SANCION);
        }

        public Dictionary<string, object> prd_inserta_tipo_sancion(T_MAE_TIPO_SANCION oTipoSancion)
        {
            return new T_MAE_TIPO_SANCION_DA().prd_inserta_tipo_sancion(oTipoSancion);
        }
        public Dictionary<string, object> prd_actualiza_tipo_sancion(T_MAE_TIPO_SANCION oTipoSancion)
        {
            return new T_MAE_TIPO_SANCION_DA().prd_actualiza_tipo_sancion(oTipoSancion);
        }
    }
}
