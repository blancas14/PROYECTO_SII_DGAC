using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REGISTRADOR_VUELO_LN
    {
        public List<T_GENM_REGISTRADOR_VUELO> prd_select_registrador_vuelo(string XAERONAVE_PA)
        {
            return new T_GENM_REGISTRADOR_VUELO_DA().prd_select_registrador_vuelo(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_registrador_vuelo(T_GENM_REGISTRADOR_VUELO o_TGENM_REGISTRADOR_VUELO)
        {
            return new T_GENM_REGISTRADOR_VUELO_DA().prd_inserta_registrador_vuelo(o_TGENM_REGISTRADOR_VUELO);
        }
        public Dictionary<string, object> prd_actualiza_registra_vuelo(T_GENM_REGISTRADOR_VUELO o_TGENM_REGISTRADOR_VUELO)
        {
            return new T_GENM_REGISTRADOR_VUELO_DA().prd_actualiza_registra_vuelo(o_TGENM_REGISTRADOR_VUELO);
        }
    }
}
