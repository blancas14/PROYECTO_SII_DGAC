using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_TIPO_VENCIMIENTO_POLIZA_LN
    {
        public List<T_MAE_TIPO_VENCIMIENTO_POLIZA> prd_select_tipo_vencimiento()
        {
            return new T_MAE_TIPO_VENCIMIENTO_POLIZA_DA().prd_select_tipo_vencimiento();
        }

        public List<T_MAE_TIPO_VENCIMIENTO_POLIZA> prd_sel_pag_TipoVencPoliza(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_VENCIMIENTO_POLIZA_DA().prd_sel_pag_TipoVencPoliza(descripcion, NumPag, CantRegxPag);
        }

        public T_MAE_TIPO_VENCIMIENTO_POLIZA prd_det_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_MAE_TIPO_VENCIMIENTO_POLIZA)
        {
            return new T_MAE_TIPO_VENCIMIENTO_POLIZA_DA().prd_det_TipoVencPoliza(o_MAE_TIPO_VENCIMIENTO_POLIZA);
        }

        public Dictionary<string, object> prd_inserta_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_TMAE_TIPO_VENCIMIENTO_POLIZA)
        {
            return new T_MAE_TIPO_VENCIMIENTO_POLIZA_DA().prd_inserta_TipoVencPoliza(o_TMAE_TIPO_VENCIMIENTO_POLIZA);
        }

        public Dictionary<string, object> prd_actualiza_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_TGENM_COMPANIA_SEGUROS)
        {
            return new T_MAE_TIPO_VENCIMIENTO_POLIZA_DA().prd_actualiza_TipoVencPoliza(o_TGENM_COMPANIA_SEGUROS);
        }

    }
}
