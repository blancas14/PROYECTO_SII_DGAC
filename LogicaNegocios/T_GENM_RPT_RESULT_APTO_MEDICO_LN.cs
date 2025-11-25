using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RPT_RESULT_APTO_MEDICO_LN
    {
        public List<T_GENM_RPT_RESULT_APTO_MEDICO> prd_search_apto_medico(string APELLIDOS, string NOMBRES, string IN_FECHA_INICIO, string IN_FECHA_FIN, int NumPag, int CantRegxPag)
        {
            return new T_GENM_RPT_RESULT_APTO_MEDICO_DA().prd_search_apto_medico(
                APELLIDOS,
                NOMBRES,
                IN_FECHA_INICIO,
                IN_FECHA_FIN,
                NumPag,
                CantRegxPag);
        }   
    }
}
