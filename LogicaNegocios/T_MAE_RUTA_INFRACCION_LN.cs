using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_RUTA_INFRACCION_LN
    {
        public List<T_MAE_RUTA_INFRACCION> prd_sel_pag_Item_Infraccion (string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_RUTA_INFRACCION_DA().prd_sel_pag_ruta_Infraccion(descripcion, NumPag, CantRegxPag);
        }

        public T_MAE_RUTA_INFRACCION prd_det_ItemInfraccion (T_MAE_RUTA_INFRACCION o_MAE_RUTA_INFRACCION)
        {
            return new T_MAE_RUTA_INFRACCION_DA().prd_det_ruta_Infraccion(o_MAE_RUTA_INFRACCION);
        }
        public Dictionary<string, object> prd_Inserta_ItemInfraccion(T_MAE_RUTA_INFRACCION o_TMAE_RUTA_INFRACCION)
        {
            return new T_MAE_RUTA_INFRACCION_DA().prd_inserta_ruta_infraccion(o_TMAE_RUTA_INFRACCION);
        }
        public Dictionary<string, object> prd_Actualiza_ItemInfraccion(T_MAE_RUTA_INFRACCION o_TMAE_RUTA_INFRACCION)
        {
            return new T_MAE_RUTA_INFRACCION_DA().prd_actualiza_ruta_infraccion(o_TMAE_RUTA_INFRACCION);
        }
    }
}
