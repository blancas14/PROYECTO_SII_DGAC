using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_HELICOP_ROTOR_COLA_PA_LN
    {
        public List<T_GEND_HELICOP_ROTOR_COLA_PA> prd_select_heli_rot_col_pa(string XAERONAVE_PA)
        {
            return new T_GEND_HELICOP_ROTOR_COLA_PA_DA().prd_select_heli_rot_col_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_heli_rot_col_pa(T_GEND_HELICOP_ROTOR_COLA_PA o_TGEND_HELICOPROTORCOLAPA)
        {
            return new T_GEND_HELICOP_ROTOR_COLA_PA_DA().prd_inserta_heli_rot_col_pa(o_TGEND_HELICOPROTORCOLAPA);
        }
        public Dictionary<string, object> prd_actualiza_heli_rot_col_pa(T_GEND_HELICOP_ROTOR_COLA_PA o_TGEND_HELICOPROTORCOLAPA)
        {
            return new T_GEND_HELICOP_ROTOR_COLA_PA_DA().prd_actualiza_heli_rot_col_pa(o_TGEND_HELICOPROTORCOLAPA);
        }
    }
}
