using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_OPERADOR_AERODROMO_LN
    {
        public Dictionary<string, object> PRD_INSERT_SERVICIOS_AYUDA(T_GENM_OPERADOR_AERODROMO o_TGENM_OPERADOR_AERODROMO)
        {
            return new T_GENM_OPERADOR_AERODROMO_DA().PRD_INSERT_SERVICIOS_AYUDA(o_TGENM_OPERADOR_AERODROMO);
        }
        public Dictionary<string, object> prd_update_archivo_rd(T_GENM_OPERADOR_AERODROMO o_TGENM_OPERADOR_AERODROMO)
        {
            return new T_GENM_OPERADOR_AERODROMO_DA().prd_update_archivo_rd(o_TGENM_OPERADOR_AERODROMO);
        }
    }
}
