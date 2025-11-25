using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_HELICOP_ROTOR_PRI_PA_LN
    {
        public List<T_GEND_HELICOP_ROTOR_PRI_PA> prd_select_heli_rot_pri_pa(string XAERONAVE_PA)
        {
            return new T_GEND_HELICOP_ROTOR_PRI_PA_DA().prd_select_heli_rot_pri_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_heli_rot_pri_pa(T_GEND_HELICOP_ROTOR_PRI_PA o_TGEND_HELICOPROTORPRIPA)
        {
            return new T_GEND_HELICOP_ROTOR_PRI_PA_DA().prd_inserta_heli_rot_pri_pa(o_TGEND_HELICOPROTORPRIPA);
        }
        public Dictionary<string, object> prd_actualiza_heli_rot_pri_pa(T_GEND_HELICOP_ROTOR_PRI_PA o_TGEND_HELICOPROTORPRIPA)
        {
            return new T_GEND_HELICOP_ROTOR_PRI_PA_DA().prd_actualiza_heli_rot_pri_pa(o_TGEND_HELICOPROTORPRIPA);
        }
    }
}
