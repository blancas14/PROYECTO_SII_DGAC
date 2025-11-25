using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_OCURRENCIA_RAI_LN
    {
        public List<T_MAE_TIPO_OCURRENCIA_RAI> prd_sel_pag_TipoOcurrecia(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_OCURRENCIA_RAI_DA().prd_sel_pag_TipoOcurrecia(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_OCURRENCIA_RAI prd_det_TipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI o_MAE_TIPO_OCURRENCIA_RAI)
        {
            return new T_MAE_TIPO_OCURRENCIA_RAI_DA().prd_det_TipoOcurrencia(o_MAE_TIPO_OCURRENCIA_RAI);
        }
        public Dictionary<string, object> prd_inserta_TipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI o_MAE_TIPO_OCURRENCIA_RAI)
        {
            return new T_MAE_TIPO_OCURRENCIA_RAI_DA().prd_inserta_TipoOcurrencia(o_MAE_TIPO_OCURRENCIA_RAI);
        }
        public Dictionary<string, object> prd_actualiza_TipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI o_MAE_TIPO_OCURRENCIA_RAI)
        {
            return new T_MAE_TIPO_OCURRENCIA_RAI_DA().prd_actualiza_TipoOcurrencia(o_MAE_TIPO_OCURRENCIA_RAI);
        }
    }
}
