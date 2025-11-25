using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ENTIDAD_FINANCIERA_LN
    {
        public List<T_GENM_ENTIDAD_FINANCIERA> PRD_PAGINA_ENTIDAD_FINANZA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ENTIDAD_FINANCIERA_DA().PRD_PAGINA_ENTIDAD_FINANZA(descripcion, NumPag, CantRegxPag);
        }
    }
}
