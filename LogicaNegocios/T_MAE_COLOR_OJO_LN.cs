using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_COLOR_OJO_LN
    {
        public List<T_MAE_COLOR_OJO> prd_sel_pag_color_ojo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_COLOR_OJO_DA().prd_sel_pag_color_ojo(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_COLOR_OJO prd_det_color_ojo(T_MAE_COLOR_OJO o_MAE_COLOR_OJO)
        {
            return new T_MAE_COLOR_OJO_DA().prd_det_color_ojo(o_MAE_COLOR_OJO);
        }
        public Dictionary<string, object> prd_inserta_color_ojo(T_MAE_COLOR_OJO o_TMAE_COLOR_OJO)
        {
            return new T_MAE_COLOR_OJO_DA().prd_inserta_color_ojo(o_TMAE_COLOR_OJO);
        }
        public Dictionary<string, object> prd_actualiza_color_ojo(T_MAE_COLOR_OJO o_TMAE_COLOR_OJO)
        {
            return new T_MAE_COLOR_OJO_DA().prd_actualiza_color_ojo(o_TMAE_COLOR_OJO);
        }
    }
}
