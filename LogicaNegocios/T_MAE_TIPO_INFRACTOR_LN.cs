using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INFRACTOR_LN
    {
            public List<T_MAE_TIPO_INFRACTOR> prd_sel_pag_tipo_infractor(string descripcion, int NumPag = 1, int CantRegxPag = 10)
            {
                return new T_MAE_TIPO_INFRACTOR_DA().prd_sel_pag_tipo_infractor(descripcion, NumPag, CantRegxPag);
            }
            public T_MAE_TIPO_INFRACTOR prd_det_tipo_infractor(T_MAE_TIPO_INFRACTOR o_MAE_COLOR_OJO)
            {
                return new T_MAE_TIPO_INFRACTOR_DA().prd_det_tipo_infractor(o_MAE_COLOR_OJO);
            }
            public Dictionary<string, object> prd_inserta_tipo_infractor(T_MAE_TIPO_INFRACTOR o_TMAE_COLOR_OJO)
            {
                return new T_MAE_TIPO_INFRACTOR_DA().prd_inserta_tipo_infractor(o_TMAE_COLOR_OJO);
            }
            public Dictionary<string, object> prd_actualiza_tipo_infractor(T_MAE_TIPO_INFRACTOR o_TMAE_COLOR_OJO)
            {
                return new T_MAE_TIPO_INFRACTOR_DA().prd_actualiza_tipo_infractor(o_TMAE_COLOR_OJO);
            }

            public T_MAE_TIPO_INFRACTOR prd_buscar_personal_aeronautico()
            {
                return new T_MAE_TIPO_INFRACTOR_DA().prd_buscar_personal_aeronautico();
            }
    }
}
