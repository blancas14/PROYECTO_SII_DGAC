using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_HABILITACION_LIC_LN
    {
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_pag_tipo_habilitacion(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_sel_pag_tipo_habilitacion(descripcion_esp, descripcion_ing, NumPag, CantRegxPag);
        }        
        public Dictionary<string, object> prd_inserta_tipo_Habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC)
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_inserta_Tipo_Habilitacion(o_TMAE_TIPO_HABILITACION_LIC);
        }
        public T_MAE_TIPO_HABILITACION_LIC prd_det_tipo_habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC)
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_det_tipo_habilitacion(o_TMAE_TIPO_HABILITACION_LIC);
        }
        public string prd_select_gend_tip_hab_eva(string Id_habilitacion)
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_select_gend_tip_hab_eva(Id_habilitacion);
        }
        public Dictionary<string, object> prd_actual_tipo_Habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC)
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_actual_tipo_Habilitacion(o_TMAE_TIPO_HABILITACION_LIC);
        }
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_tipo_habilitacion_Licencia()
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_sel_tipo_habilitacion_Licencia();
        }
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_todos_tipo_habilitacion()
        {
            return new T_MAE_TIPO_HABILITACION_LIC_DA().prd_sel_todos_tipo_habilitacion();
        }
    }
}
