using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SEDE_LN
    {
        public List<T_GENM_SEDE> PRD_PAG_SEDE_CONTRATO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_SEDE_DA().PRD_PAG_SEDE_CONTRATO(descripcion, NumPag, CantRegxPag);
        }
    }
}
