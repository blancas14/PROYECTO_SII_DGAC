using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_NAVE_LIC_HAB_LN
    {
        public List<T_MAE_TIPO_LICENCIA> prd_sel_tip_fun_tip_lic(string Id_Tipo_Funcion)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_sel_tip_fun_tip_lic(Id_Tipo_Funcion);
        }
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_tip_lic_tip_hab(string Id_Tipo_Licencia)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_sel_tip_lic_tip_hab(Id_Tipo_Licencia);
        }
        public Dictionary<string, object> prd_inserta_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_inserta_nave_lic_hab(o_T_GEND_NAVE_LIC_HAB);
        }
        public Dictionary<string, object> prd_actualiza_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_actualiza_nave_lic_hab(o_T_GEND_NAVE_LIC_HAB);
        }
        public List<T_GEND_NAVE_LIC_HAB> prd_sel_pag_nave_lic_hab(string Id_Tipo_Aeronave_Modelo, int NumPag = 1, int CantRegxPag = 5)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_sel_pag_nave_lic_hab(Id_Tipo_Aeronave_Modelo, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_actual_flg_nave_lic_hab(T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB)
        {
            return new T_GEND_NAVE_LIC_HAB_DA().prd_actual_flg_nave_lic_hab(o_T_GEND_NAVE_LIC_HAB);
        }
    }
}
