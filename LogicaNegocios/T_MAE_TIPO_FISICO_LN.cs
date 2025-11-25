using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_FISICO_LN
    {
        public List<T_MAE_TIPO_FISICO> prd_sel_pag_tipo_fisico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_FISICO_DA().prd_sel_pag_tipo_fisico(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_FISICO prd_det_Tipo_Fisico(T_MAE_TIPO_FISICO o_MAE_TIPO_FISICO)
        {
            return new T_MAE_TIPO_FISICO_DA().prd_det_Tipo_Fisico(o_MAE_TIPO_FISICO);
        }
        public Dictionary<string, object> prd_inserta_Tipo_Fisico(T_MAE_TIPO_FISICO o_TMAE_TIPO_FISICO)
        {
            return new T_MAE_TIPO_FISICO_DA().prd_inserta_Tipo_Fisico(o_TMAE_TIPO_FISICO);
        }
        public Dictionary<string, object> prd_actualiza_color_cabello(T_MAE_TIPO_FISICO o_TMAE_TIPO_FISICO)
        {
            return new T_MAE_TIPO_FISICO_DA().prd_actualiza_tipo_Fisico(o_TMAE_TIPO_FISICO);
        }
    }
}
