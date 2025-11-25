using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TP_AERO_MOD_MODELO_PA_LN
    {
        public Dictionary<string, object> prd_inserta_tp_aero_mod_pa(T_GEND_TP_AERO_MOD_MODELO_PA o_T_GEND_TP_AERO_MOD_MODELO_PA)
        {
            return new T_GEND_TP_AERO_MOD_MODELO_PA_DA().prd_inserta_tp_aero_mod_pa(o_T_GEND_TP_AERO_MOD_MODELO_PA);
        }
        public List<T_GEND_TP_AERO_MOD_MODELO_PA> prd_sel_det_tp_aero_modelo(string Id_Tipo_Aeronave_Modelo)
        {
            return new T_GEND_TP_AERO_MOD_MODELO_PA_DA().prd_sel_det_tp_aero_modelo(Id_Tipo_Aeronave_Modelo);
        }
    }
}
