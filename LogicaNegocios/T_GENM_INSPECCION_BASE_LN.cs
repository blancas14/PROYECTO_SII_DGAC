using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INSPECCION_BASE_LN
    {
        public List<T_GENM_INSPECCION_BASE> prd_sel_pag_inspeccion_base(string txtMes, string txtAno, string txtPersonaJuridica, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_INSPECCION_BASE_DA().prd_sel_pag_inspeccion_base(txtMes, txtAno, txtPersonaJuridica, NumPag, CantRegxPag);
        }
    }
}
