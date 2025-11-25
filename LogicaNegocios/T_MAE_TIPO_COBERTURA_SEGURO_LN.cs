using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_COBERTURA_SEGURO_LN
    {
        public List<T_MAE_TIPO_COBERTURA_SEGURO> prd_select_cobertura_seguro()
        {
            return new T_MAE_TIPO_COBERTURA_SEGURO_DA().prd_select_cobertura_seguro();
        }

        public List<T_MAE_TIPO_COBERTURA_SEGURO> prd_sel_pag_TipoCobertura(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_COBERTURA_SEGURO_DA().prd_sel_pag_TipoCobertura(descripcion,NumPag,CantRegxPag);
        }

        public T_MAE_TIPO_COBERTURA_SEGURO prd_det_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_MAE_TIPO_COBERTURA_SEGURO)
        {
            return new T_MAE_TIPO_COBERTURA_SEGURO_DA().prd_det_TipoCobertura(o_MAE_TIPO_COBERTURA_SEGURO);
        }

        public Dictionary<string, object> prd_inserta_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_TMAE_TIPO_COBERTURA_SEGURO)
        {
            return new T_MAE_TIPO_COBERTURA_SEGURO_DA().prd_inserta_TipoCobertura(o_TMAE_TIPO_COBERTURA_SEGURO);
        }

        public Dictionary<string, object> prd_actualiza_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_TMAE_TIPO_COBERTURA_SEGURO)
        {
            return new T_MAE_TIPO_COBERTURA_SEGURO_DA().prd_actualiza_TipoCobertura(o_TMAE_TIPO_COBERTURA_SEGURO);
        }


    }
}
