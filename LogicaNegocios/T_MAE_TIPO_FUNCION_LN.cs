using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_FUNCION_LN
    {
        public List<T_MAE_TIPO_FUNCION> prd_sel_pag_tipo_funcion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_FUNCION_DA().prd_sel_pag_tipo_funcion(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_FUNCION prd_det_tipo_funcion(T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION)
        {
            return new T_MAE_TIPO_FUNCION_DA().prd_det_tipo_funcion(o_MAE_TIPO_FUNCION);
        }
        public Dictionary<string, object> prd_inserta_tipo_funcion(T_MAE_TIPO_FUNCION o_TMAE_TIPO_FUNCION)
        {
            return new T_MAE_TIPO_FUNCION_DA().prd_inserta_tipo_funcion(o_TMAE_TIPO_FUNCION);
        }
        public Dictionary<string, object> prd_actualiza_tipo_funcion(T_MAE_TIPO_FUNCION o_TMAE_TIPO_FUNCION)
        {
            return new T_MAE_TIPO_FUNCION_DA().prd_actualiza_tipo_funcion(o_TMAE_TIPO_FUNCION);
        }
        public List<T_MAE_TIPO_FUNCION> prd_select_tipo_funcion()
        {
            return new T_MAE_TIPO_FUNCION_DA().prd_select_tipo_funcion();
        }
        public List<T_MAE_TIPO_FUNCION> Prd_Obtener_Lista_Tipo_Tripulante_WCF()
        {
            return new T_MAE_TIPO_FUNCION_DA().Prd_Obtener_Lista_Tipo_Tripulante_WCF();
        }
    }
}
