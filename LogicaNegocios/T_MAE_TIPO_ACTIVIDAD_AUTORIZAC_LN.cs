using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN
    {
        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_sel_pag_tipo_actividad(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_sel_pag_tipo_actividad(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_TMAE_TIPO_ACTIVIDAD)
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_inserta_tipo_actividad(o_TMAE_TIPO_ACTIVIDAD);
        }
        public T_MAE_TIPO_ACTIVIDAD_AUTORIZAC prd_det_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_MAE_TIPO_ACTIVIDAD)
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_det_tipo_actividad(o_MAE_TIPO_ACTIVIDAD);
        }
        public Dictionary<string, object> prd_act_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_TMAE_TIPO_ACTIVIDAD)
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_act_tipo_actividad(o_TMAE_TIPO_ACTIVIDAD);
        }
        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_select_tipo_actividad()
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_select_tipo_actividad();
        }
        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_select_Tipo_Actividad_Auto(string Tipo_Autorizacion)
        {
            return new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA().prd_select_Tipo_Actividad_Auto(Tipo_Autorizacion);
        }
    }
}
