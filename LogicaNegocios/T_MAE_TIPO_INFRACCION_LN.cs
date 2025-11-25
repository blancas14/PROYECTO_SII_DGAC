using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INFRACCION_LN
    {
        public List<T_MAE_TIPO_INFRACCION> prd_sel_pag_tipo_infraccion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_INFRACCION_DA().prd_sel_pag_tipo_infraccion(descripcion, NumPag, CantRegxPag);
        }

        public T_MAE_TIPO_INFRACCION prd_det_tipo_infraccion(T_MAE_TIPO_INFRACCION o_MAE_TIPO_INFRACCION)
        {
            return new T_MAE_TIPO_INFRACCION_DA().prd_det_tipo_infraccion(o_MAE_TIPO_INFRACCION);
        }

        public Dictionary<string, object> prd_inserta_tipo_infrac(T_MAE_TIPO_INFRACCION oTipoInfraccion)
        {
            return new T_MAE_TIPO_INFRACCION_DA().prd_inserta_tipo_infrac(oTipoInfraccion);
        }
        public Dictionary<string, object> prd_actualiza_tipo_infrac(T_MAE_TIPO_INFRACCION oTipoInfraccion)
        {
            return new T_MAE_TIPO_INFRACCION_DA().prd_actualiza_tipo_infrac(oTipoInfraccion);
        }

        public List<T_MAE_TIPO_INFRACCION> prd_select_infraccion_categoria(string Id_Tipo_Infractor, string flg_aprobado, string id_Infractor)
        {
            return new T_MAE_TIPO_INFRACCION_DA().prd_select_infraccion_categoria(Id_Tipo_Infractor, flg_aprobado, id_Infractor);
        }

    }
}
