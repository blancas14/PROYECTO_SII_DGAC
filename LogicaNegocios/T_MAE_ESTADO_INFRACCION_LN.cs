using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_INFRACCION_LN
    {
        public Dictionary<string, object> prd_inserta_estado_infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            return new T_MAE_ESTADO_INFRACCION_DA().prd_inserta_estado_Infraccion(o_TMAE_ESTADO_INFRACCION);
        }
        public Dictionary<string, object> prd_actualiza_estado_infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            return new T_MAE_ESTADO_INFRACCION_DA().prd_actualiza_estado_Infraccion(o_TMAE_ESTADO_INFRACCION);
        }
        public List<T_MAE_ESTADO_INFRACCION> prd_sel_pag_estado_infraccion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_INFRACCION_DA().prd_sel_pag_estado_infraccion(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_ESTADO_INFRACCION prd_det_estado_infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            return new T_MAE_ESTADO_INFRACCION_DA().prd_det_estado_infraccion(o_TMAE_ESTADO_INFRACCION);
        }

        /*public List<T_MAE_ESTADO_INFRACCION> prd_select_estado_infraccion(string id_ruta_infraccion)
        {
            return new T_MAE_RUTA_INFRACCION_DA().prd_select_estado_infraccion(id_ruta_infraccion);
        }*/

    }
}
