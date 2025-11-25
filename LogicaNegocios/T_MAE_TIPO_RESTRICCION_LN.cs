using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_RESTRICCION_LN
    {
        public List<T_MAE_TIPO_RESTRICCION> prd_sel_pag_tipo_restriccion(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_sel_pag_tipo_restriccion(descripcion_esp,descripcion_ing, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tipo_restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_inserta_Tipo_Restriccion(o_TMAE_TIPO_RESTRICCION);
        }
        public T_MAE_TIPO_RESTRICCION prd_det_tipo_restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_det_tipo_restriccion(o_TMAE_TIPO_RESTRICCION);
        }
        public Dictionary<string, object> prd_actual_tipo_restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_actual_tipo_restriccion(o_TMAE_TIPO_RESTRICCION);
        }
        public List<T_MAE_TIPO_RESTRICCION> prd_select_Tipo_Restriccion()
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_select_Tipo_Restriccion();
        }
        public List<T_MAE_TIPO_RESTRICCION> prd_select_Tipo_Restriccion_x_tipo_Licecnia(string Id_tipo_Licencia)
        {
            return new T_MAE_TIPO_RESTRICCION_DA().prd_select_Tipo_Restriccion_x_tipo_Licecnia(Id_tipo_Licencia);
        }
    }
}
