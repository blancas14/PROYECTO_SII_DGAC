using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_COLOR_CABELLO_LN
    {
        public List<T_MAE_COLOR_CABELLO> prd_sel_pag_color_cabello(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_COLOR_CABELLO_DA().prd_sel_pag_color_cabello(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_COLOR_CABELLO prd_det_color_cabello(T_MAE_COLOR_CABELLO o_MAE_COLOR_CABELLO)
        {
            return new T_MAE_COLOR_CABELLO_DA().prd_det_color_cabello(o_MAE_COLOR_CABELLO);
        }
        public Dictionary<string, object> prd_inserta_color_cabello(T_MAE_COLOR_CABELLO o_TMAE_COLOR_CABELLO)
        {
            return new T_MAE_COLOR_CABELLO_DA().prd_inserta_color_cabello(o_TMAE_COLOR_CABELLO);
        }
        public Dictionary<string, object> prd_actualiza_color_cabello(T_MAE_COLOR_CABELLO o_TMAE_COLOR_CABELLO)
        {
            return new T_MAE_COLOR_CABELLO_DA().prd_actualiza_color_cabello(o_TMAE_COLOR_CABELLO);
        }
    }
}
