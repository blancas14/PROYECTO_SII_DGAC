using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EQUIPO_AVIONICA_PA_LN
    {
        public Dictionary<string, object> prd_inserta_equip_avion_pa(T_GENM_EQUIPO_AVIONICA_PA o_TGENM_EQUIPOAVIONICAPA)
        {
            return new T_GENM_EQUIPO_AVIONICA_PA_DA().prd_inserta_equip_avion_pa(o_TGENM_EQUIPOAVIONICAPA);
        }
        public Dictionary<string, object> prd_actualiza_equip_avion_pa(T_GENM_EQUIPO_AVIONICA_PA o_TGENM_EQUIPOAVIONICAPA)
        {
            return new T_GENM_EQUIPO_AVIONICA_PA_DA().prd_actualiza_equip_avion_pa(o_TGENM_EQUIPOAVIONICAPA);
        }
    }
}
