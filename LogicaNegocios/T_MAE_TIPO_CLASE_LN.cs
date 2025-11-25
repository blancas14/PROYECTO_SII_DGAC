using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_CLASE_LN
    {
        public List<T_MAE_TIPO_CLASE> prd_sel_pag_tipo_clase(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_CLASE_DA().prd_sel_pag_tipo_clase(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_CLASE prd_det_tipo_clase(T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE)
        {
            return new T_MAE_TIPO_CLASE_DA().prd_det_tipo_clase(o_MAE_TIPO_CLASE);
        }
        public Dictionary<string, object> prd_inserta_tipo_clase(T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE)
        {
            return new T_MAE_TIPO_CLASE_DA().prd_inserta_tipo_clase(o_MAE_TIPO_CLASE);
        }
        public Dictionary<string, object> prd_actualiza_Tipo_clase(T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE)
        {
            return new T_MAE_TIPO_CLASE_DA().prd_actualiza_Tipo_clase(o_MAE_TIPO_CLASE);
        }
    }
}
